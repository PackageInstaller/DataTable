namespace VGame.Model.Network
{
	public class IPV6Helper
	{
		public static string GetIPv6(string mHost, string mPort)
		{
			return ZString.Concat((string)(mHost), (string)("&&ipv4"));
		}

		public static void getIPType(string serverIp, string serverPorts, out string newServerIp, out AddressFamily mIPType)
		{
			switch (0)
			{
			}
			mIPType = (AddressFamily)2;
			newServerIp = serverIp;
			try
			{
				string[] array = default;
				string text = default;
								goto __obf_state_1250_default;
				__obf_state_1250_3:
					array = Regex.Split((string)(text), (string)("&&"));
					if (array != null)
					{
						goto __obf_state_1250_2;
					}
					return;
				__obf_state_1250_1:
					if (array[1] == "ipv6")
					{
						goto __obf_state_1250_4;
					}
					return;
				__obf_state_1250_2:
					if (array.Length >= 2)
					{
						goto __obf_state_1250_1;
					}
					return;
				__obf_state_1250_default:
					text = IPV6Helper.GetIPv6((string)(serverIp), (string)(serverPorts));
					if (!string.IsNullOrEmpty(text))
					{
						goto __obf_state_1250_3;
					}
					return;
				__obf_state_1250_4:
					newServerIp = array[ExprUtility.Multiply((-1691519837), (0))];
					mIPType = (AddressFamily)23;
					return;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				UnityEngine.Debug.Log((ZString.Concat((string)("GetIPv6 error:"), (Exception)(ex2))));
			}
		}

		public static string getRealIP(string serverIP)
		{
			string result = "";
			try
			{
				int num = 0;
				string[] array = default;
				string text = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (array.Length >= 2)
						{
							num = 3;
							continue;
						}
						break;
					case 2:
						array = Regex.Split((string)(text), (string)("&&"));
						if (array != null)
						{
							num = 1;
							continue;
						}
						break;
					default:
						text = IPV6Helper.GetIPv6((string)(serverIP), (string)("0"));
						if (!string.IsNullOrEmpty(text))
						{
							num = 2;
							continue;
						}
						break;
					case 3:
						_ = array[ExprUtility.Xor((-2097817526), (-2097817525))];
						result = array[ExprUtility.Multiply((-1691519837), (0))];
						break;
					}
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
					UnityEngine.Debug.Log((ZString.Concat((string)("GetIPv6 error:"), (Exception)(ex2))));
					break;
				}
				}
			}
			return result;
		}
	}
}
