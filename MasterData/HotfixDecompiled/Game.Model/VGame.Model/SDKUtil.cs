namespace VGame.Model
{
	public class SDKUtil
	{
		public enum MD5_STRING_CASE
		{
			UPPER,
			LOWER
		}

		public const long UTC_OFFSET_LOCAL = 28800L;

		public static bool IsPCPlatform => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public static bool IsPlatformInstalled(ChannelType channel)
		{
			ChannelType channelType;
			if (channel != ChannelType.None)
			{
				channelType = channel;
				goto IL_00d8;
			}
			int num = 5;
			goto IL_0008;
			IL_0008:
			ChannelType channelType2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((channelType2 == (ChannelType)(1)) ? 3 : 6);
					continue;
				case 2:
					num = ((channelType2 == (ChannelType)2) ? 1 : 0);
					continue;
				case 7:
					channelType2 = (ChannelType)num2;
					num = ((channelType2 != (ChannelType)3) ? 2 : 4);
					continue;
				case 1:
					return SDKUtil.IsQQInstalled();
				case 4:
					return (byte)(1) != 0;
				case 3:
					return SDKUtil.IsWeChatInstalled();
				case 6:
					return (byte)(0) != 0;
				}
				break;
			}
			channelType = NetworkComponent.EPConfig.Platform;
			goto IL_00d8;
			IL_00d8:
			num2 = (int)channelType;
			num = 7;
			goto IL_0008;
		}

		public static bool IsQQInstalled()
		{
			return MSDKTools.IsAppInstalled((string)("com.tencent.mobileqq"), (string)(""));
		}

		public static bool IsWeChatInstalled()
		{
			return MSDKTools.IsAppInstalled((string)("com.tencent.mm"), (string)(""));
		}

		public static bool IsKwaiInstalled()
		{
			return MSDKTools.IsAppInstalled((string)("com.smile.gifmaker"), (string)(""));
		}

		public static void OpenKefu(string url)
		{
		}

		public static void OpenXYChat(string url)
		{
		}

		public static void OpenURLWithExtraInfo(string url, bool tencent = true, MSDKWebViewOrientation screenDir = MSDKWebViewOrientation.Auto, bool needToken = true)
		{
		}

		public static void OpenURL(string url, bool tencent = true, MSDKWebViewOrientation type = MSDKWebViewOrientation.Auto)
		{
		}

		public static void OpenURLWithChannelType(string url, bool tencent = true, MSDKWebViewOrientation type = MSDKWebViewOrientation.Auto)
		{
		}

		public static void SetWebViewRetEvent(OnMSDKRetEventHandler<MSDKWebViewRet> callback, bool add = true)
		{
			switch ((!add) ? 0 : 1)
			{
			default:
				MSDKWebView.WebViewRetEvent += (OnMSDKRetEventHandler<MSDKWebViewRet>)(callback);
				break;
			case 0:
				MSDKWebView.WebViewRetEvent -= (OnMSDKRetEventHandler<MSDKWebViewRet>)(callback);
				break;
			}
		}

		public static void OpenWeiXinDeepLink(string link)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					UnityEngine.Debug.Log((ZString.Concat((string)("OpenWeiXinDeepLink: "), (string)(link))));
					if (string.IsNullOrEmpty(link))
					{
						return;
					}
					break;
				case 1:
					MSDKTools.OpenDeepLink((string)(link));
					return;
				}
				num = 1;
			}
		}

		public static void OpenQQDeepLink(string link)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(link))
					{
						return;
					}
					break;
				case 1:
				{
					string text = Convert.ToBase64String(Encoding.UTF8.GetBytes(link));
					SDKUtil.OpenURL((string)(ZString.Format((string)("mqqapi://forward/url?url_prefix={0}&version=1&src_type=web"), (string)(text))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (MSDKWebViewOrientation)(1));
					return;
				}
				}
				num = 1;
			}
		}

		public static void OpenDeepLinkWithUserLoginPlatform(string link)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((NetworkComponent.EPConfig.Platform != (ChannelType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 2);
					break;
				default:
					num = ((NetworkComponent.EPConfig.Platform == (ChannelType)2) ? 3 : 4);
					break;
				case 2:
					SDKUtil.OpenWeiXinDeepLink((string)(link));
					return;
				case 3:
					SDKUtil.OpenQQDeepLink((string)(link));
					return;
				case 0:
				{
					object[] array = new object[1];
					array[ExprUtility.Multiply((-1691519837), (0))] = NetworkComponent.EPConfig.Platform;
					UnityEngine.Debug.LogErrorFormat((string)("Unsupported deep link platform {0}"), (array));
					return;
				}
				}
			}
		}

		public static List<T> TrimDuplicate<T>(List<T> list)
		{
			List<T> list2 = new List<T>();
			for (int i = 0; i < list.Count; i += 1)
			{
				if (!list2.Contains(list[i]))
				{
					list2.Add(list[i]);
				}
			}
			return list2;
		}

		public static void OnXiaoYueQuerySelfInfoCallBack(MSDKLoginRet loginRet)
		{
		}

		public static void OpenXiaoYue()
		{
		}

		public static string GetAccessToken()
		{
			if (NetworkComponent.AccountInfo == null)
			{
				return "";
			}
			switch (0)
			{
			default:
				LoginSDKModule.RefreshWeGameAccountInfo();
				return ((MSDKLoginRet)(NetworkComponent.AccountInfo)).Token;
			}
		}

		public static string GetQQPayToken(string qqPayToken)
		{
			if (NetworkComponent.AccountInfo != null)
			{
				int num = 1;
				string text;
				while (true)
				{
					switch (num)
					{
					default:
						text = qqPayToken;
						if (string.IsNullOrEmpty(text))
						{
							goto IL_002c;
						}
						break;
					case 0:
						text = DictionaryUtils.GetStringByKey((Dictionary<string, object>)(MiniJSON.Json.Deserialize((string)(((MSDKLoginRet)(NetworkComponent.AccountInfo)).ChannelInfo)) as Dictionary<string, object>), (string)("pay_token"), (string)(""));
						break;
					}
					break;
					IL_002c:
					num = 0;
				}
				return text;
			}
			return "";
		}

		public static string GetAreaID()
		{
			int num = 0;
			string result = default;
			ChannelType platform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					result = "2";
					break;
				case 2:
					if (platform == (ChannelType)2)
					{
						num = 1;
						continue;
					}
					break;
				default:
					result = "";
					platform = NetworkComponent.EPConfig.Platform;
					if (platform != (ChannelType)(1))
					{
						num = 2;
						continue;
					}
					result = "1";
					break;
				}
				break;
			}
			return result;
		}

		public static void OpenXinyue()
		{
		}

		public static void OnQueryPlatOpenIDThenOpenXinyue(string openid)
		{
			string.IsNullOrEmpty(openid);
		}

		private static void onQuerySelfInfo(MSDKLoginRet loginRet)
		{
		}

		private static void OpenXinyueWithHeadURL(string url)
		{
		}

		private static string EncodeForXinyue(string jsonStr, string secret)
		{
			string text = Convert.ToBase64String(Encoding.UTF8.GetBytes(jsonStr)).Replace("+", "-").Replace("/", "_")
				.Replace("=", "");
			string text2 = BitConverter.ToString(MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(ZString.Concat((string)(text), (string)(secret))))).Replace("-", "").Substring(8, 16)
				.ToLower();
			return ZString.Concat((string)(text), (string)(text2));
		}

		public static bool IsTXGameAssitLoginIOS()
		{
			return (byte)(0) != 0;
		}

		public static void OpenWebViewWithJson(string jsonStr)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(jsonStr))
					{
						return;
					}
					break;
				case 0:
					MSDKWebView.OpenUrl((string)(jsonStr), (MSDKWebViewOrientation)(1), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (string)(""), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 0;
			}
		}

		public static string CreateMD5Hash(string input, MD5_STRING_CASE stringCase = MD5_STRING_CASE.UPPER)
		{
			int num = 2;
			int num2 = default;
			byte[] array = default;
			StringBuilder stringBuilder = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004a;
				default:
				{
					MD5 mD = MD5.Create();
					byte[] bytes = Encoding.ASCII.GetBytes(input);
					array = mD.ComputeHash(bytes);
					stringBuilder = new StringBuilder();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004a;
				}
				case 4:
					stringBuilder.Append(array[num2].ToString("x2"));
					goto IL_0099;
				case 3:
					if (num2 >= array.Length)
					{
						num = 5;
					}
					else
					{
						num = ((stringCase == MD5_STRING_CASE.UPPER) ? 0 : 4);
					}
					break;
				case 0:
					stringBuilder.Append(array[num2].ToString("X2"));
					goto IL_0099;
				case 5:
					{
						return stringBuilder.ToString();
					}
					IL_0099:
					num = 1;
					break;
					IL_004a:
					num = 3;
					break;
				}
			}
		}

		public static uint ToUtcSeconds(DateTime dateTime)
		{
			int num = 1;
			DateTime dateTime2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (uint)(0);
				case 0:
					num = ((!((dateTime - dateTime2).TotalSeconds > -397975669)) ? 3 : 4);
					break;
				case 4:
					return (uint)ExprUtility.Subtract(((int)(uint)(dateTime - dateTime2).TotalSeconds), (0x50753023 ^ 1349861539));
				default:
					dateTime2 = new DateTime(1970, 1, 1);
					num = ((dateTime.CompareTo(dateTime2) < 0) ? 2 : 0);
					break;
				case 3:
					return (uint)(0);
				}
			}
		}

		public static void ChangeMSDKEnv(bool isformal)
		{
			int num = 1;
			Dictionary<string, string> dictionary4 = default;
			Dictionary<string, string> dictionary2 = default;
			object obj = default;
			while (true)
			{
				Dictionary<string, string> dictionary3;
				string text3;
				switch (num)
				{
				case 2:
					dictionary3 = dictionary4;
					text3 = "https://ipv6-hktest.itop.qq.com";
					goto IL_0052;
				case 0:
					dictionary3 = dictionary4;
					text3 = "https://ipv6-sh.itop.qq.com";
					goto IL_0052;
				case 3:
					{
						Dictionary<string, string> dictionary = dictionary2;
						string text = (dictionary["MSDK_URL"] = (string)obj);
						MSDKTools.UpdateConfig((Dictionary<string, string>)(dictionary));
						UnityEngine.Debug.Log((ZString.Concat((string)("MSDKTools: update MSDK_URL:"), (string)(text))));
						return;
					}
					IL_0052:
					obj = text3;
					dictionary2 = dictionary3;
					num = 3;
					continue;
				}
				Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
				if (!isformal)
				{
					dictionary4 = dictionary5;
					num = 2;
				}
				else
				{
					dictionary4 = dictionary5;
					num = 0;
				}
			}
		}

		public static void ChangeMSDKSetting(string key, string value)
		{
			MSDKTools.UpdateConfig((Dictionary<string, string>)(new Dictionary<string, string> { [key] = value }));
			UnityEngine.Debug.Log((ZString.Concat((string)("MSDKTools: update MSDKConfig: key="), (string)(key), (string)(" ,value="), (string)(value))));
		}

		public static void LogoutGame(bool msdkLogOut = true)
		{
			switch ((!msdkLogOut) ? 1 : 0)
			{
			default:
				((LoginSDKModule)(((SDKManager)(SDKManager.Instance)).GetModule<LoginSDKModule>())).Logout();
				break;
			case 1:
				TraceRt.ViewEnter((124663425));
				UIHelper.GoToLogin();
				TraceRt.ViewExit();
				break;
			}
		}

		public static void RebootGame()
		{
			switch (0)
			{
			}
			Log.Warning((string)("[RebootGame] ==============>>>>>"));
			try
			{
				switch (0)
				{
				}
				((AndroidJavaObject)(new AndroidJavaClass("com.tencent.VGame.MainActivity"))).CallStatic((string)("restartGame"), (Array.Empty<object>()));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((string)(ex.Message));
			}
		}

		public static void HandleLoginTicketExpired()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					Application.Quit();
					return;
				default:
					Log.Warning((string)(ZString.Concat((string)("[LoginTicketExpired] isPC="), ((SDKUtil.IsPCPlatform ? ((byte)1) : ((byte)0))) != 0)));
					num = ((!SDKUtil.IsPCPlatform) ? 0 : 2);
					break;
				case 0:
					TraceRt.ViewEnter((192308900));
					UIHelper.ClearMessageBox();
					TraceRt.ViewExit();
					SDKUtil.LogoutGame((((byte)(1))) != 0);
					return;
				}
			}
		}

		private static void QuitGame()
		{
			switch (0)
			{
			}
			Log.Warning((string)("[QuitGame] ==============>>>>>"));
			try
			{
				switch (0)
				{
				}
				((AndroidJavaObject)(new AndroidJavaClass("com.tencent.VGame.MainActivity"))).CallStatic((string)("exitGame"), (Array.Empty<object>()));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((string)(ex.Message));
			}
		}
	}
}
