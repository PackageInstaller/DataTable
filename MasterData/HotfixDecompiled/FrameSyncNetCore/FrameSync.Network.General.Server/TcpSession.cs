namespace FrameSync.Network.General.Server
{
	public class TcpSession : TcpConnectionBase, ISession
	{
		private ISessionListener m_listener;

		public Signal<ISession> onDisconnected { get; private set; }

		public Signal<ISession, int> onSendError { get; private set; }

		public Signal<ISession> onSendSuccess { get; private set; }

		public Signal<ISession, int> onReceiveError { get; private set; }

		public uint AuthToken { get; set; }

		public TcpSession(uint sid, SocketAsyncEventArgsPool pool, ISessionListener listener)
			: base(pool)
		{
			LOG_TAG = "TcpSession[" + sid + "]";
			this.Log();
			onDisconnected = new Signal<ISession>();
			onSendSuccess = new Signal<ISession>();
			onSendError = new Signal<ISession, int>();
			onReceiveError = new Signal<ISession, int>();
			Id = sid;
			m_listener = listener;
		}

		public override string ToString()
		{
			return "TcpSession[" + Id + "," + RemoteEndPoint.Port + "]";
		}

		protected override void OnDisconnected()
		{
			base.OnDisconnected();
			m_listener.OnDisconnected(this);
			onDisconnected.Invoke(this);
		}

		protected override void OnSendError(int errcode, string info)
		{
			this.LogWarning("{0}:{1}", errcode, info);
			onSendError.Invoke(this, errcode);
		}

		protected override void OnSendSuccess()
		{
			onSendSuccess.Invoke(this);
		}

		protected override void OnReceiveError(int errcode, string info)
		{
			this.LogWarning("{0}:{1}", errcode, info);
			onReceiveError.Invoke(this, errcode);
		}

		public void Tick(int currentMS)
		{
			for (NetMessage netMessage = Receive(); netMessage != null; netMessage = Receive())
			{
				m_listener.OnReceive(this, netMessage);
			}
		}
	}
}
