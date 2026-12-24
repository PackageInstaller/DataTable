namespace Game.Base.Utils.Network
{
	public static class NetworkHelper
	{
		public static string[] GetAddressIPs()
		{
			int num = 0;
			NetworkInterface networkInterface = default;
			NetworkInterface[] array = default;
			int num2 = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					networkInterface = array[num2];
					if (((NetworkInterface)(networkInterface)).NetworkInterfaceType == (NetworkInterfaceType)6)
					{
						num = 1;
						break;
					}
					goto IL_0119;
				default:
					list = new List<string>();
					array = NetworkInterface.GetAllNetworkInterfaces();
					num2 = 0;
					goto IL_0122;
				case 1:
					{
						using (IEnumerator<UnicastIPAddressInformation> enumerator = ((IPInterfaceProperties)(((NetworkInterface)(networkInterface)).GetIPProperties())).UnicastAddresses.GetEnumerator())
						{
							while (true)
							{
								IL_00c0:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0099;
										}
										num = 0;
										continue;
									}
									UnicastIPAddressInformation current = enumerator.Current;
									list.Add(((IPAddressInformation)(current)).Address.ToString());
									goto IL_00c0;
									continue;
									end_IL_0099:
									break;
								}
								break;
							}
						}
						goto IL_0119;
					}
					IL_0122:
					num = 1;
					goto IL_0104;
					IL_0119:
					num = 2;
					goto IL_0104;
					IL_0104:
					while (true)
					{
						switch (num)
						{
						case 1:
							goto IL_014d;
						case 0:
							return list.ToArray();
						}
						break;
						IL_014d:
						if (num2 >= array.Length)
						{
							num = 0;
							continue;
						}
						goto IL_0062;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0122;
					IL_0062:
					num = 2;
					break;
				}
			}
		}

		public static IPAddress GetHostAddress(string hostName)
		{
			int num2 = default;
			IPAddress result = default;
			IPAddress[] array = default;
						goto __obf_state_1_default;
			__obf_state_1_3:
				num2 += 1;
				goto IL_007a;
			__obf_state_1_default:
				{
					IPAddress[] array2 = Dns.GetHostAddresses((string)(hostName));
					result = null;
					array = array2;
					num2 = 0;
					goto IL_007a;
				}
			__obf_state_1_1:
				{
					IPAddress iPAddress = array[num2];
					result = iPAddress;
					if (((IPAddress)(iPAddress)).AddressFamily != (AddressFamily)2)
					{
						goto __obf_state_1_3;
					}
					return iPAddress;
				}
			__obf_state_1_0:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_1_1;
					}
					return result;
				}
			IL_007a:
				goto __obf_state_1_0;


		}

		public static IPEndPoint ToIPEndPoint(string host, int port)
		{
			return new IPEndPoint(IPAddress.Parse((string)(host)), port);
		}

		public static IPEndPoint ToIPEndPoint(string address)
		{
			int num = address.LastIndexOf((char)(58));
			string text = address.Substring(ExprUtility.Multiply((-1691519837), (0)), num);
			int num2 = int.Parse(address.Substring(ExprUtility.Add((num), (1))));
			return NetworkHelper.ToIPEndPoint((string)(text), (num2));
		}

		public static void SetSioUdpConnReset(Socket socket)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
					{
						return;
					}
					break;
				case 1:
				{
					int num2 = -1744830452;
					byte[] array = new byte[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[0] = Convert.ToByte((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					((Socket)(socket)).IOControl((num2), (array), (null));
					return;
				}
				}
				num = 1;
			}
		}
	}
}
