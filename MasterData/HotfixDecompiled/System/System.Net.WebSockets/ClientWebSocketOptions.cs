namespace System.Net.WebSockets
{
	public sealed class ClientWebSocketOptions
	{
		private bool _isReadOnly;

		private readonly List<string> _requestedSubProtocols;

		private readonly WebHeaderCollection _requestHeaders;

		private TimeSpan _keepAliveInterval = WebSocket.DefaultKeepAliveInterval;

		private bool _useDefaultCredentials;

		private ICredentials _credentials;

		private IWebProxy _proxy;

		private System.Security.Cryptography.X509Certificates.X509CertificateCollection _clientCertificates;

		private CookieContainer _cookies;

		private int _receiveBufferSize = 4096;

		private int _sendBufferSize = 4096;

		private ArraySegment<byte>? _buffer;

		private RemoteCertificateValidationCallback _remoteCertificateValidationCallback;

		internal WebHeaderCollection RequestHeaders => _requestHeaders;

		internal List<string> RequestedSubProtocols => _requestedSubProtocols;

		public IWebProxy Proxy
		{
			set
			{
				ThrowIfReadOnly();
				_proxy = value;
			}
		}

		public System.Security.Cryptography.X509Certificates.X509CertificateCollection ClientCertificates
		{
			get
			{
				if (_clientCertificates == null)
				{
					_clientCertificates = new System.Security.Cryptography.X509Certificates.X509CertificateCollection();
				}
				return _clientCertificates;
			}
		}

		public CookieContainer Cookies => _cookies;

		public TimeSpan KeepAliveInterval => _keepAliveInterval;

		internal int ReceiveBufferSize => _receiveBufferSize;

		internal int SendBufferSize => _sendBufferSize;

		internal ArraySegment<byte>? Buffer => _buffer;

		internal ClientWebSocketOptions()
		{
			_requestedSubProtocols = new List<string>();
			_requestHeaders = new WebHeaderCollection();
		}

		public void SetRequestHeader(string headerName, string headerValue)
		{
			ThrowIfReadOnly();
			_requestHeaders.Set(headerName, headerValue);
		}

		public void AddSubProtocol(string subProtocol)
		{
			ThrowIfReadOnly();
			WebSocketValidate.ValidateSubprotocol(subProtocol);
			foreach (string requestedSubProtocol in _requestedSubProtocols)
			{
				if (string.Equals(requestedSubProtocol, subProtocol, StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException(SR.Format("Duplicate protocols are not allowed: '{0}'.", subProtocol), "subProtocol");
				}
			}
			_requestedSubProtocols.Add(subProtocol);
		}

		internal void SetToReadOnly()
		{
			_isReadOnly = true;
		}

		private void ThrowIfReadOnly()
		{
			if (_isReadOnly)
			{
				throw new InvalidOperationException("The WebSocket has already been started.");
			}
		}
	}
}
