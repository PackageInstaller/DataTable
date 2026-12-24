namespace RemoteFileExplorer
{
	public class Server : Socket
	{
		public Listener m_Server;

		private TcpClient m_CurrentClient;

		public override TcpClient CurrentClient => m_CurrentClient;

		public void Start(string host, int port)
		{
			if (m_Server == null)
			{
				m_Server = new Listener(IPAddress.Parse(host), port);
				m_Server.ExclusiveAddressUse = true;
				StartListen();
			}
		}

		public void StartListen()
		{
			if (!m_Server.IsListening)
			{
				m_Server.Start(1);
			}
			Status = ConnectStatus.Connecting;
			m_Server.BeginAcceptTcpClient((IAsyncResult asyncResult) =>
			{
				m_CurrentClient = m_Server.EndAcceptTcpClient(asyncResult);
				m_CurrentClient.SendBufferSize = 4194304;
				m_CurrentClient.ReceiveBufferSize = 4194304;
				StartTransferThreads();
				m_Server.Stop();
			}, this);
		}

		public override void Close()
		{
			base.Close();
			if (m_CurrentClient != null)
			{
				m_CurrentClient.Close();
			}
			m_CurrentClient = null;
			if (m_Server != null)
			{
				StartListen();
			}
		}

		public void Stop()
		{
			if (m_Server != null)
			{
				m_Server.Stop();
			}
			m_Server = null;
			Close();
		}
	}
}
