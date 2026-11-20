using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WebSocket4Net
{
    public class MessageReceivedEventArgs : EventArgs
    {
        public string Message { get; private set; }

        public MessageReceivedEventArgs(string message)
        {
            Message = message;
        }
    }

    public class WebSocket : IDisposable
    {
        private readonly string _uri;
        private ClientWebSocket _client;
        private Thread _receiveThread;
        private volatile bool _disposed;

        public event EventHandler<MessageReceivedEventArgs> MessageReceived;
        public event EventHandler Opened;
        public event EventHandler Closed;
        public event EventHandler<EventArgs> Error;

        public WebSocket(string uri)
        {
            _uri = uri;
            _client = new ClientWebSocket();
        }

        public void Open()
        {
            try
            {
                _client.ConnectAsync(new Uri(_uri), CancellationToken.None).Wait();
                Opened?.Invoke(this, EventArgs.Empty);
                _receiveThread = new Thread(ReceiveLoop) { IsBackground = true };
                _receiveThread.Start();
            }
            catch (Exception)
            {
                Error?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Send(string message)
        {
            if (_client == null || _client.State != WebSocketState.Open) return;
            var bytes = Encoding.UTF8.GetBytes(message);
            var segment = new ArraySegment<byte>(bytes);
            _client.SendAsync(segment, WebSocketMessageType.Text, true, CancellationToken.None).Wait();
        }

        public void Close()
        {
            if (_client != null && _client.State == WebSocketState.Open)
            {
                try
                {
                    _client.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None).Wait();
                }
                catch { }
            }
            Closed?.Invoke(this, EventArgs.Empty);
        }

        private void ReceiveLoop()
        {
            var buffer = new byte[65536];
            var sb = new StringBuilder();
            try
            {
                while (!_disposed && _client.State == WebSocketState.Open)
                {
                    sb.Clear();
                    WebSocketReceiveResult result;
                    do
                    {
                        var segment = new ArraySegment<byte>(buffer);
                        result = _client.ReceiveAsync(segment, CancellationToken.None).Result;
                        if (result.MessageType == WebSocketMessageType.Close)
                        {
                            Closed?.Invoke(this, EventArgs.Empty);
                            return;
                        }
                        sb.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
                    } while (!result.EndOfMessage);

                    MessageReceived?.Invoke(this, new MessageReceivedEventArgs(sb.ToString()));
                }
            }
            catch (Exception)
            {
                if (!_disposed)
                    Error?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Dispose()
        {
            _disposed = true;
            if (_client != null)
            {
                try { _client.Dispose(); } catch { }
                _client = null;
            }
        }
    }
}
