namespace FrameSync.Network.Core
{
	public class UdpSocket
	{
		public static string LOG_TAG = "UdpSocket";

		private bool m_IsActive;

		private Socket m_SystemSocket;

		private AddressFamily m_AddrFamily;

		private bool m_IsBroadcast;

		private bool m_EnableBlockOnRecv = false;

		public AddressFamily AddressFamily => m_AddrFamily;

		public string SelfIP => IPUtils.SelfIP;

		public int SelfPort
		{
			get
			{
				IPEndPoint iPEndPoint = m_SystemSocket.LocalEndPoint as IPEndPoint;
				return iPEndPoint.Port;
			}
		}

		public Socket SystemSocket => m_SystemSocket;

		public int Available => m_SystemSocket.Available;

		public UdpSocket(AddressFamily family, bool enableBlockOnRecv = false)
		{
			m_EnableBlockOnRecv = enableBlockOnRecv;
			m_AddrFamily = family;
			m_SystemSocket = new Socket(m_AddrFamily, SocketType.Dgram, ProtocolType.Udp);
		}

		public void Dispose()
		{
			Close();
		}

		public void Close()
		{
			if (m_SystemSocket != null)
			{
				try
				{
					m_SystemSocket.Shutdown(SocketShutdown.Both);
				}
				catch (Exception ex)
				{
					Debuger.LogWarning(LOG_TAG, "Close() " + ex.Message + ex.StackTrace);
				}
				m_SystemSocket.Close();
				m_SystemSocket = null;
			}
			m_IsActive = false;
			GC.SuppressFinalize(this);
		}

		public int Bind(int port = 0)
		{
			Debuger.Log(LOG_TAG, "Bind() port = " + port);
			if (m_SystemSocket == null)
			{
				return 0;
			}
			IPEndPoint iPEndPointAny = IPUtils.GetIPEndPointAny(m_AddrFamily, port);
			m_SystemSocket.Bind(iPEndPointAny);
			m_IsActive = true;
			return SelfPort;
		}

		public int ReceiveFrom(byte[] buffer, int maxsize, ref IPEndPoint remoteEP)
		{
			int num = 0;
			EndPoint endPoint = null;
			if (!m_EnableBlockOnRecv && m_SystemSocket.Available <= 0)
			{
				return 0;
			}
			if (m_AddrFamily == AddressFamily.InterNetwork)
			{
				endPoint = IPUtils.GetIPEndPointAny(AddressFamily.InterNetwork, 0);
				num = m_SystemSocket.ReceiveFrom(buffer, maxsize, SocketFlags.None, ref endPoint);
				if (num > 0 && remoteEP != null && !remoteEP.Equals(endPoint))
				{
					Debuger.LogWarning(LOG_TAG, "ReceiveFrom() 收到一个自来陌生IP:Port(" + endPoint?.ToString() + ")的数据包！");
					return 0;
				}
			}
			else
			{
				endPoint = remoteEP;
				num = m_SystemSocket.ReceiveFrom(buffer, maxsize, SocketFlags.None, ref endPoint);
			}
			remoteEP = endPoint as IPEndPoint;
			return num;
		}

		public int SendTo(byte[] buffer, int size, IPEndPoint remoteEP)
		{
			int num = 0;
			if (num == 0)
			{
				num = m_SystemSocket.SendTo(buffer, 0, size, SocketFlags.None, remoteEP);
			}
			return num;
		}
	}
}
