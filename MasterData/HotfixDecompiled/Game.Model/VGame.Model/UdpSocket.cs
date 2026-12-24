namespace VGame.Model
{
	public class UdpSocket
	{
		public const string IP_BROADCAST = "255.255.255.255";

		public static IPEndPoint IPEP_Any = new IPEndPoint(IPAddress.Any, 0);

		public static IPEndPoint IPEP_IPv6Any = new IPEndPoint(IPAddress.IPv6Any, 0);

		private bool m_IsActive;

		private Socket m_SystemSocket;

		private AddressFamily m_AddrFamily;

		private IPEndPoint m_remoteEndPoint;

		private bool m_IsBroadcast;

		private bool m_enableBlockRecv;

		private string m_ip;

		private int m_port;

		private FSPComponent m_pvpClient;

		public string ip => m_ip;

		public int port => m_port;

		public static IPEndPoint GetIPEndPointAny(AddressFamily family, int port)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return new IPEndPoint(IPAddress.IPv6Any, port);
				case 1:
					return new IPEndPoint(IPAddress.Any, port);
				case 3:
					if (family == (AddressFamily)23)
					{
						if (port != 0)
						{
							num = 2;
							continue;
						}
						return IPEP_IPv6Any;
					}
					return null;
				}
				if (family != (AddressFamily)2)
				{
					num = 3;
					continue;
				}
				if (port == 0)
				{
					return IPEP_Any;
				}
				num = 1;
			}
		}

		public UdpSocket(AddressFamily family = AddressFamily.InterNetwork, bool enableBlockRecv = false, FSPComponent client = null)
		{
			m_enableBlockRecv = enableBlockRecv;
			m_AddrFamily = family;
			m_SystemSocket = new Socket(m_AddrFamily, (SocketType)2, (ProtocolType)17);
			m_pvpClient = client;
			NetworkHelper.SetSioUdpConnReset((Socket)(m_SystemSocket));
		}

		public void Dispose()
		{
			((VGame.Model.UdpSocket)(this)).Close();
		}

		public void Close()
		{
			int num;
			switch (0)
			{
			default:
				{
					if (m_SystemSocket != null)
					{
						try
						{
							switch (0)
							{
							default:
								((Socket)(m_SystemSocket)).Shutdown((SocketShutdown)(2));
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								Log.Warning((string)(ZString.Concat((string)("[PVP][UpdSocket.Close]"), (string)(ex2.Message))));
								break;
							}
							}
						}
						num = 0;
						goto IL_009c;
					}
					goto IL_00d8;
				}
				IL_00d8:
				num = 1;
				goto IL_009c;
				IL_009c:
				switch (num)
				{
				case 1:
					m_IsActive = (byte)(0) != 0;
					GC.SuppressFinalize(this);
					return;
				}
				((Socket)(m_SystemSocket)).Close();
				m_SystemSocket = null;
				m_AddrFamily = (AddressFamily)-1;
				goto IL_00d8;
			}
		}

		public unsafe IPEndPoint Connect(string ipv4, string ipv6, int port)
		{
			int num;
			if (NetworkSettings.UseIPv6)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_032f;
			IL_032f:
			num = 15;
			goto IL_000b;
			IL_000b:
			IPAddress address = default;
			IPAddress address2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!m_IsBroadcast)
					{
						num = 10;
						continue;
					}
					goto IL_0225;
				case 14:
					m_ip = ipv4;
					m_port = port;
					m_IsActive = (byte)(1) != 0;
					m_AddrFamily = (AddressFamily)2;
					m_remoteEndPoint = new IPEndPoint(address, port);
					return m_remoteEndPoint;
				case 18:
					address2 = null;
					if (IPAddress.TryParse((string)(ipv6), out *(IPAddress*)((UIntPtr)(&address2))))
					{
						num = 7;
						continue;
					}
					goto IL_0369;
				case 9:
					((Socket)(m_SystemSocket)).Close();
					m_SystemSocket = new Socket((AddressFamily)2, (SocketType)2, (ProtocolType)17);
					goto IL_0307;
				case 10:
					if (ipv4 == "255.255.255.255")
					{
						num = 4;
						continue;
					}
					goto IL_0225;
				case 13:
					m_SystemSocket = new Socket((AddressFamily)2, (SocketType)2, (ProtocolType)17);
					goto IL_0307;
				default:
					if (Socket.OSSupportsIPv6)
					{
						num = 8;
						continue;
					}
					break;
				case 5:
					m_SystemSocket = new Socket((AddressFamily)23, (SocketType)2, (ProtocolType)17);
					goto IL_0072;
				case 17:
					m_ip = ipv6;
					m_port = port;
					m_IsActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					m_AddrFamily = (AddressFamily)23;
					m_remoteEndPoint = new IPEndPoint(address2, port);
					return m_remoteEndPoint;
				case 2:
					if (Socket.SupportsIPv4)
					{
						num = 1;
						continue;
					}
					goto IL_0369;
				case 15:
					if (!string.IsNullOrEmpty(ipv4))
					{
						num = 2;
						continue;
					}
					goto IL_0369;
				case 7:
					num = ((m_SystemSocket != null) ? 3 : 5);
					continue;
				case 4:
					m_IsBroadcast = (byte)(1) != 0;
					((Socket)(m_SystemSocket)).SetSocketOption((SocketOptionLevel)(65535), (SocketOptionName)(32), (1));
					goto IL_0225;
				case 8:
					if (!string.IsNullOrEmpty(ipv6))
					{
						num = 18;
						continue;
					}
					break;
				case 3:
					if (m_AddrFamily != (AddressFamily)23)
					{
						num = 12;
						continue;
					}
					goto IL_0072;
				case 16:
					num = ((m_SystemSocket != null) ? 11 : 13);
					continue;
				case 1:
					address = null;
					if (IPAddress.TryParse((string)(ipv4), out *(IPAddress*)((UIntPtr)(&address))))
					{
						num = 16;
						continue;
					}
					goto IL_0369;
				case 11:
					if (m_AddrFamily != (AddressFamily)2)
					{
						num = 9;
						continue;
					}
					goto IL_0307;
				case 12:
					{
						((Socket)(m_SystemSocket)).Close();
						m_SystemSocket = new Socket((AddressFamily)23, (SocketType)2, (ProtocolType)17);
						goto IL_0072;
					}
					IL_0307:
					num = 0;
					continue;
					IL_0225:
					num = 14;
					continue;
					IL_0369:
					return null;
					IL_0072:
					num = 17;
					continue;
				}
				break;
			}
			goto IL_032f;
		}

		public int Bind(int port)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				default:
					num = ((m_SystemSocket != null) ? 0 : 2);
					break;
				case 0:
				{
					IPEndPoint iPEndPoint = VGame.Model.UdpSocket.GetIPEndPointAny((AddressFamily)((int)m_AddrFamily), (port));
					((Socket)(m_SystemSocket)).Bind((EndPoint)(iPEndPoint));
					m_IsActive = (byte)(1) != 0;
					iPEndPoint = ((Socket)(m_SystemSocket)).LocalEndPoint as IPEndPoint;
					return ((IPEndPoint)(iPEndPoint)).Port;
				}
				}
			}
		}

		public unsafe int ReceiveFrom(byte[] buffer, int maxsize)
		{
			int num = 7;
			int num2 = default;
			EndPoint endPoint = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					throw new System.ArgumentNullException("buffer");
				case 13:
					throw new System.ArgumentNullException("m_SystemSocket");
				case 12:
				{
					EndPoint remoteEndPoint = m_remoteEndPoint;
					num2 = ((Socket)(m_SystemSocket)).ReceiveFrom((buffer), (maxsize), (SocketFlags)(ExprUtility.Multiply((-1691519837), (0))), ref *(EndPoint*)((UIntPtr)(&remoteEndPoint)));
					break;
				}
				case 9:
					if (m_remoteEndPoint != null)
					{
						num = 15;
						continue;
					}
					break;
				case 10:
					return 0;
				case 1:
					if (m_pvpClient != null)
					{
						num = 14;
						continue;
					}
					goto IL_00b7;
				case 0:
					if (maxsize <= 0)
					{
						goto IL_0180;
					}
					num = 5;
					continue;
				case 14:
					((FSPComponent)(m_pvpClient)).AddLog((string)(ZString.Format((string)("[PVP][UdpSocket.ReceiveFrom]过滤未授信数据包, ip:{0}, size:{1}"), (EndPoint)(endPoint), (num2))));
					goto IL_00b7;
				case 5:
					if (!m_enableBlockRecv)
					{
						num = 2;
						continue;
					}
					goto IL_018b;
				case 15:
					if (!m_remoteEndPoint.Equals(endPoint))
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (((Socket)(m_SystemSocket)).Available <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						continue;
					}
					goto IL_018b;
				case 11:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num = ((m_AddrFamily != (AddressFamily)2) ? 12 : 4);
					continue;
				case 8:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					endPoint = VGame.Model.UdpSocket.GetIPEndPointAny((AddressFamily)((int)m_AddrFamily), (ExprUtility.Multiply((-1691519837), (0))));
					num2 = ((Socket)(m_SystemSocket)).ReceiveFrom((buffer), (maxsize), (SocketFlags)(ExprUtility.Multiply((-1691519837), (0))), ref *(EndPoint*)((UIntPtr)(&endPoint)));
					if (NetworkSettings.CheckUDPRemoteIP)
					{
						num = 6;
						continue;
					}
					break;
				default:
					if (m_SystemSocket != null)
					{
						if (buffer != null)
						{
							num = 0;
							continue;
						}
						goto IL_0180;
					}
					num = 13;
					continue;
				case 6:
					{
						if (num2 > 0)
						{
							num = 9;
							continue;
						}
						break;
					}
					IL_0180:
					num = 3;
					continue;
					IL_00b7:
					num = 10;
					continue;
					IL_018b:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		public int SendTo(byte[] buffer, int size)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					throw new System.ArgumentNullException("buffer");
				case 7:
					throw new InvalidOperationException("NotConnected!");
				case 1:
					throw new System.ArgumentNullException("remoteEP");
				case 0:
					num = ((m_remoteEndPoint == null) ? 1 : 5);
					continue;
				case 5:
					num = ((!m_IsActive) ? 7 : 2);
					continue;
				case 6:
					throw new System.ArgumentNullException("m_SystemSocket");
				case 2:
					return ((Socket)(m_SystemSocket)).SendTo((buffer), (0), (size), (SocketFlags)(0), (EndPoint)(m_remoteEndPoint));
				}
				if (m_SystemSocket == null)
				{
					num = 6;
				}
				else
				{
					num = ((buffer != null) ? 0 : 3);
				}
			}
		}
	}
}
