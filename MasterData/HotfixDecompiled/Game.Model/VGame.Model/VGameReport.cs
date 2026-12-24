namespace VGame.Model
{
	public class VGameReport
	{
		public static bool isMsdkReportInited = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public static int IsNewUser = -1;

		public static int TotalZoneNum = -1;

		public static void Report(string eventname)
		{
			VGameReport.Report((string)(eventname), (List<KeyValuePair<string, string>>)(new List<KeyValuePair<string, string>>()));
		}

		public static void Report(string eventname, string key, string value)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			list.Add(new KeyValuePair<string, string>(key, value));
			VGameReport.Report((string)(eventname), (List<KeyValuePair<string, string>>)(list));
		}

		public static void Report(string eventname, List<KeyValuePair<string, string>> param)
		{
			try
			{
				Dictionary<string, string> dictionary = default;
				int num2 = default;
								goto __obf_state_1188_default;
				__obf_state_1188_3:
					dictionary.Add(param[num2].Key, param[num2].Value);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0062;
				__obf_state_1188_1:
					if (num2 < param.Count)
					{
						goto __obf_state_1188_3;
					}
					if (!isMsdkReportInited)
					{
						return;
					}
					goto __obf_state_1188_0;
				__obf_state_1188_default:
					Log.Info((string)(ZString.Concat((string)("灯塔上报:"), (string)(eventname))));
					dictionary = new Dictionary<string, string>();
					num2 = 0;
					goto IL_0062;
				__obf_state_1188_0:
					{
						MSDKReport.ReportEvent((string)(eventname), (Dictionary<string, string>)(dictionary), (string)(""), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
				IL_0062:
					goto __obf_state_1188_1;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.Error((string)(ZString.Concat((string)("灯塔上报异常:"), (string)(ex2.Message))));
			}
		}

		public static void Report(string eventname, Dictionary<string, string> dict)
		{
			try
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						Log.Info((string)(ZString.Concat((string)("灯塔上报:"), (string)(eventname))));
						if (!isMsdkReportInited)
						{
							return;
						}
						break;
					case 0:
						MSDKReport.ReportEvent((string)(eventname), (Dictionary<string, string>)(dict), (string)(""), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					num = 0;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.Error((string)(ZString.Concat((string)("灯塔上报异常:"), (string)(ex2.Message))));
			}
		}

		public static void reportLoginEvent(string platform, string linkurl, string eventName = "Game_Login", int errCode = 0, string errMsg = "")
		{
		}

		public static void reportConnectEvent(string eventName, int errCode, string errMsg, string linkurl)
		{
		}

		public static void reportClientEvent(string eventName, int errCode, string errMsg)
		{
		}

		public static void reportConnectTimeOut(string url)
		{
			int num = 6;
			string value = default;
			List<KeyValuePair<string, string>> list = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					KeyValuePair<string, string> item3 = new KeyValuePair<string, string>("platform_", value);
					list.Add(item3);
					if (NetworkComponent.AccountInfo != null)
					{
						num = 2;
						break;
					}
					goto IL_006f;
				}
				case 5:
					value = "QQ";
					goto IL_00c9;
				case 0:
					if (NetworkComponent.EPConfig.Platform == (ChannelType)(1))
					{
						num = 3;
						break;
					}
					value = "other";
					goto IL_00c9;
				default:
					list = new List<KeyValuePair<string, string>>();
					value = "QQ";
					num = ((NetworkComponent.EPConfig.Platform != (ChannelType)2) ? 0 : 5);
					break;
				case 3:
					value = "WX";
					goto IL_00c9;
				case 2:
				{
					KeyValuePair<string, string> item2 = new KeyValuePair<string, string>("openid", ((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId);
					list.Add(item2);
					goto IL_006f;
				}
				case 1:
					{
						KeyValuePair<string, string> item = new KeyValuePair<string, string>("url", url);
						list.Add(item);
						VGameReport.Report((string)("ConnectTimeOut_Event"), (List<KeyValuePair<string, string>>)(list));
						return;
					}
					IL_00c9:
					num = 4;
					break;
					IL_006f:
					num = 1;
					break;
				}
			}
		}

		public static void ReportPrajna(string serialStr)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(serialStr))
					{
						return;
					}
					break;
				case 1:
					MSDKTools.ReportPrajna((string)(serialStr));
					return;
				}
				num = 1;
			}
		}

		public static void ReportLoginStep(LoginStep step, Dictionary<string, string> param = null)
		{
		}

		public static string GetPlatId()
		{
			return "1";
		}
	}
}
