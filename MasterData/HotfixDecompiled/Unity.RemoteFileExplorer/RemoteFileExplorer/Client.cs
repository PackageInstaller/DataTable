namespace RemoteFileExplorer
{
	public class Client : Socket
	{
		private TcpClient m_Client;

		public override TcpClient CurrentClient => m_Client;

		public void StartConnect(string host, int prot)
		{
			Status = ConnectStatus.Connecting;
			m_Client = new TcpClient(AddressFamily.InterNetwork);
			m_Client.SendBufferSize = 4194304;
			m_Client.ReceiveBufferSize = 4194304;
			m_Client.BeginConnect(host, prot, (IAsyncResult asyncResult) =>
			{
				if (m_Client.Connected)
				{
					StartTransferThreads();
				}
				else
				{
					Status = ConnectStatus.Disconnect;
				}
				m_Client.EndConnect(asyncResult);
			}, this);
		}

		public override void Close()
		{
			base.Close();
			if (m_Client != null)
			{
				m_Client.Close();
			}
			m_Client = null;
		}
	}
}
