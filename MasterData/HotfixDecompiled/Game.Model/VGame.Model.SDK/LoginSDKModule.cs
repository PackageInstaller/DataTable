namespace VGame.Model.SDK
{
	public class LoginSDKModule : SDKModuleBase
	{
		private enum LoginStep
		{
			WaitLogin,
			AutoLogin,
			Manual
		}

		private static string payToken;

		private LoginStep _loginstep;

		[CompilerGenerated]
		private Action<MSDKLoginRet> m_OnLoginResultCallback;

		[CompilerGenerated]
		private Action<int> m_OnLogOutResultCallback;

		private bool _AccServiceListen;

		private float _LoginTimeout = -2146324607;

		private ETCancellationToken _loginCancellationToken;

		private bool _weGameLoginInFlight;

		public static ChannelType Channel
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!LoginSDKModule.UseWeGameLogin)
						{
							num = 1;
							break;
						}
						goto IL_0065;
					case 1:
						NetworkComponent.AccountInfo = LoginSDKModule.GetRecord();
						goto IL_0065;
					case 2:
						return (ChannelType)((MSDKLoginRet)(NetworkComponent.AccountInfo)).ChannelId;
					case 3:
						{
							return (ChannelType)ExprUtility.Multiply((-1691519837), (0));
						}
						IL_0065:
						num = ((NetworkComponent.AccountInfo == null) ? 3 : 2);
						break;
					}
				}
			}
		}

		public static bool UseWeGameLogin => WeGameSDKModule.UseAutoLogin;

		public static string PayToken => payToken;

		public override string ModuleName => "Login";

		public event Action<MSDKLoginRet> OnLoginResultCallback
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<MSDKLoginRet> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<MSDKLoginRet> action2 = action;
						Action<MSDKLoginRet> value2 = (Action<MSDKLoginRet>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnLoginResultCallback, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnLoginResultCallback;
						break;
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<MSDKLoginRet> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnLoginResultCallback;
						break;
					case 0:
					{
						Action<MSDKLoginRet> action = action2;
						Action<MSDKLoginRet> value2 = (Action<MSDKLoginRet>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnLoginResultCallback, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public event Action<int> OnLogOutResultCallback
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<int> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnLogOutResultCallback;
						break;
					case 1:
					{
						Action<int> action = action2;
						Action<int> value2 = (Action<int>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnLogOutResultCallback, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<int> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnLogOutResultCallback;
						break;
					case 0:
					{
						Action<int> action = action2;
						Action<int> value2 = (Action<int>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnLogOutResultCallback, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public override void Initialize(Scene scene)
		{
			((SDKModuleBase)(this)).Initialize((Scene)(scene));
			((LoginSDKModule)(this)).AddListenEvent();
		}

		public override void Dispose()
		{
			this.m_OnLoginResultCallback = null;
			this.m_OnLogOutResultCallback = null;
			((LoginSDKModule)(this)).RemoveListenEvent();
			((SDKModuleBase)(this)).Dispose();
		}

		public void _AutoLogin()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((LoginSDKModule)(this))._WeGameAutoLogin();
					return;
				default:
					_loginstep = (LoginStep)ExprUtility.Xor((-2097817526), (-2097817525));
					num = (LoginSDKModule.UseWeGameLogin ? 2 : 0);
					break;
				case 0:
					MSDKLogin.AutoLogin();
					Log.Info((string)("[LoginSDKModule] _AutoLogin"));
					return;
				}
			}
		}

		private void _WeGameAutoLogin()
		{
			int num = 4;
			WeGameSDKModule weGameSDKModule = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (_weGameLoginInFlight ? 1 : 2);
					break;
				case 1:
					Log.Info((string)("[LoginSDKModule] _WeGameAutoLogin already in flight, skip"));
					return;
				case 2:
					weGameSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<WeGameSDKModule>();
					num = ((weGameSDKModule != null) ? 3 : 0);
					break;
				case 0:
					((LoginSDKModule)(this))._LoginCallBack((MSDKLoginRet)(LoginSDKModule.ToLoginRet((WeGameAccountInfo)(WeGameAccountInfo.Fail(((uint)(1099001)), (string)("WeGame module not found"))))));
					return;
				case 3:
					_weGameLoginInFlight = (byte)(1) != 0;
					Log.Info((string)("[LoginSDKModule] _WeGameAutoLogin"));
					((WeGameSDKModule)(weGameSDKModule)).AutoLogin((Action<WeGameAccountInfo>)(new Action<WeGameAccountInfo>(OnWeGameAutoLogin)));
					return;
				}
			}
		}

		private void OnWeGameAutoLogin(WeGameAccountInfo info)
		{
			int num = 1;
			MSDKLoginRet mSDKLoginRet = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					NetworkComponent.AccountInfo = mSDKLoginRet;
					goto IL_009e;
				case 0:
					Log.Warning((string)(ZString.Format((string)("[LoginSDKModule] WeGame AutoLogin failed, code={0}, msg={1}"), (((MSDKBaseRet)(mSDKLoginRet)).RetCode), (string)(((MSDKBaseRet)(mSDKLoginRet)).RetMsg))));
					goto IL_009e;
				case 2:
					{
						((LoginSDKModule)(this))._LoginCallBack((MSDKLoginRet)(mSDKLoginRet));
						return;
					}
					IL_009e:
					num = 2;
					continue;
				}
				_weGameLoginInFlight = (byte)(0) != 0;
				mSDKLoginRet = LoginSDKModule.ToLoginRet((WeGameAccountInfo)(info));
				num = ((((MSDKBaseRet)(mSDKLoginRet)).RetCode != 0) ? 0 : 3);
			}
		}

		public unsafe static void RefreshWeGameAccountInfo()
		{
			int num = 1;
			MSDKLoginRet accountInfo = default;
			WeGameAccountInfo weGameAccountInfo = default;
			WeGameSDKModule weGameSDKModule = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((MSDKLoginRet)(accountInfo)).Pf = (string)(weGameAccountInfo.Pf);
					goto IL_0191;
				case 4:
					Log.Warning((string)("[LoginSDKModule] RefreshWeGameAccountInfo openid mismatch, skip"));
					return;
				case 2:
					accountInfo = NetworkComponent.AccountInfo;
					if (accountInfo == null)
					{
						return;
					}
					num = 9;
					break;
				case 0:
					((MSDKLoginRet)(accountInfo)).PfKey = (string)(weGameAccountInfo.PfKey);
					return;
				case 10:
					weGameSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<WeGameSDKModule>();
					if (weGameSDKModule != null)
					{
						num = 3;
						break;
					}
					return;
				case 8:
					if (!string.IsNullOrEmpty(weGameAccountInfo.PfKey))
					{
						num = 0;
						break;
					}
					return;
				case 3:
					if (!((WeGameSDKModule)(weGameSDKModule)).TryGetAccountInfo(out *(WeGameAccountInfo*)((UIntPtr)(&weGameAccountInfo))) || weGameAccountInfo == null)
					{
						return;
					}
					num = 7;
					break;
				case 5:
					((MSDKLoginRet)(accountInfo)).Token = (string)(weGameAccountInfo.Token);
					((MSDKLoginRet)(accountInfo)).TokenExpire = (weGameAccountInfo.TokenExpireTime);
					if (!string.IsNullOrEmpty(weGameAccountInfo.Pf))
					{
						num = 6;
						break;
					}
					goto IL_0191;
				case 7:
					num = (string.Equals(weGameAccountInfo.OpenId, ((MSDKLoginRet)(accountInfo)).OpenId, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) ? 5 : 4);
					break;
				case 9:
					if (!string.IsNullOrEmpty(((MSDKLoginRet)(accountInfo)).OpenId))
					{
						num = 10;
						break;
					}
					return;
				default:
					{
						if (!LoginSDKModule.UseWeGameLogin)
						{
							return;
						}
						num = 2;
						break;
					}
					IL_0191:
					num = 8;
					break;
				}
			}
		}

		private static MSDKLoginRet ToLoginRet(WeGameAccountInfo info)
		{
			int num = 16;
			MSDKLoginRet mSDKLoginRet2 = default;
			MSDKLoginRet mSDKLoginRet4 = default;
			MSDKLoginRet mSDKLoginRet10 = default;
			MSDKLoginRet mSDKLoginRet12 = default;
			string text = default;
			int num3 = default;
			MSDKLoginRet mSDKLoginRet5 = default;
			MSDKLoginRet mSDKLoginRet15 = default;
			MSDKLoginRet mSDKLoginRet14 = default;
			object obj2 = default;
			MSDKLoginRet mSDKLoginRet7 = default;
			MSDKLoginRet mSDKLoginRet8 = default;
			int num2 = default;
			while (true)
			{
				MSDKLoginRet mSDKLoginRet;
				MSDKLoginRet mSDKLoginRet3;
				object obj;
				MSDKLoginRet mSDKLoginRet9;
				MSDKLoginRet mSDKLoginRet11;
				int num4;
				switch (num)
				{
				case 8:
					mSDKLoginRet = mSDKLoginRet2;
					mSDKLoginRet3 = mSDKLoginRet4;
					obj = null;
					goto IL_0384;
				case 9:
					num = ((!string.Equals(info.Channel, "WeChat", (StringComparison)5)) ? 6 : 10);
					continue;
				case 1:
					mSDKLoginRet9 = mSDKLoginRet10;
					mSDKLoginRet11 = mSDKLoginRet12;
					num4 = 1099004;
					goto IL_0355;
				case 0:
					text = "WeChat";
					goto IL_024b;
				case 18:
					if (num3 == 2)
					{
						text = "QQ";
					}
					goto IL_024b;
				case 6:
					if (string.Equals(info.Channel, "QQ", (StringComparison)5))
					{
						num3 = 2;
					}
					goto IL_0302;
				case 11:
					((MSDKLoginRet)(mSDKLoginRet5)).OpenId = (string)(info.OpenId);
					((MSDKLoginRet)(mSDKLoginRet5)).Token = (string)(info.Token);
					((MSDKLoginRet)(mSDKLoginRet5)).TokenExpire = (info.TokenExpireTime);
					((MSDKLoginRet)(mSDKLoginRet5)).UserName = (string)(info.UserName);
					((MSDKLoginRet)(mSDKLoginRet5)).PictureUrl = (string)(info.PictureUrl);
					((MSDKLoginRet)(mSDKLoginRet5)).Pf = (string)(info.Pf);
					((MSDKLoginRet)(mSDKLoginRet5)).PfKey = (string)(info.PfKey);
					((MSDKLoginRet)(mSDKLoginRet5)).RealNameAuth = ((info.RealNameAuth ? ((byte)1) : ((byte)0))) != 0;
					((MSDKLoginRet)(mSDKLoginRet5)).ChannelId = (num3);
					((MSDKLoginRet)(mSDKLoginRet5)).Channel = (string)(text);
					((MSDKLoginRet)(mSDKLoginRet5)).RegChannelDis = (string)(info.RegisterChannelId);
					if (!string.IsNullOrEmpty(info.ExtStr))
					{
						num = 3;
						continue;
					}
					break;
				case 12:
					if (!string.IsNullOrEmpty(info.Channel))
					{
						num = 9;
						continue;
					}
					goto IL_0302;
				case 5:
				{
					MSDKLoginRet mSDKLoginRet16 = mSDKLoginRet15;
					((MSDKBaseRet)(mSDKLoginRet14)).RetMsg = (string)(obj2);
					mSDKLoginRet5 = mSDKLoginRet16;
					if (info != null)
					{
						num = 15;
						continue;
					}
					goto IL_0270;
				}
				case 2:
					text = info.Channel;
					num = ((num3 == (1)) ? 0 : 18);
					continue;
				default:
				{
					MSDKLoginRet mSDKLoginRet13 = new MSDKLoginRet();
					((MSDKBaseRet)(mSDKLoginRet13)).MethodNameId = (111);
					if (info != null)
					{
						mSDKLoginRet12 = mSDKLoginRet13;
						mSDKLoginRet10 = mSDKLoginRet13;
						num = 7;
					}
					else
					{
						mSDKLoginRet12 = mSDKLoginRet13;
						mSDKLoginRet10 = mSDKLoginRet13;
						num = 1;
					}
					continue;
				}
				case 10:
					num3 = 1;
					goto IL_0302;
				case 7:
					mSDKLoginRet9 = mSDKLoginRet10;
					mSDKLoginRet11 = mSDKLoginRet12;
					num4 = (int)info.ErrorCode;
					goto IL_0355;
				case 3:
					if (info.ExtStr.TrimStart().StartsWith("{"))
					{
						num = 14;
						continue;
					}
					break;
				case 15:
					if (((WeGameAccountInfo)(info)).IsSuccess)
					{
						num = 17;
						continue;
					}
					goto IL_0270;
				case 17:
					num3 = (int)info.ChannelId;
					if (num3 == 0)
					{
						num = 12;
						continue;
					}
					goto IL_0302;
				case 4:
				{
					MSDKLoginRet mSDKLoginRet6 = mSDKLoginRet7;
					((MSDKBaseRet)(mSDKLoginRet8)).RetCode = (num2);
					if (info == null)
					{
						mSDKLoginRet4 = mSDKLoginRet6;
						mSDKLoginRet2 = mSDKLoginRet6;
						num = 8;
					}
					else
					{
						mSDKLoginRet4 = mSDKLoginRet6;
						mSDKLoginRet2 = mSDKLoginRet6;
						num = 13;
					}
					continue;
				}
				case 14:
					((MSDKLoginRet)(mSDKLoginRet5)).ChannelInfo = (string)(info.ExtStr);
					break;
				case 13:
					{
						mSDKLoginRet = mSDKLoginRet2;
						mSDKLoginRet3 = mSDKLoginRet4;
						obj = info.ErrorMsg;
						goto IL_0384;
					}
					IL_0302:
					num = 2;
					continue;
					IL_0384:
					obj2 = obj;
					mSDKLoginRet14 = mSDKLoginRet3;
					mSDKLoginRet15 = mSDKLoginRet;
					num = 5;
					continue;
					IL_024b:
					num = 11;
					continue;
					IL_0270:
					return mSDKLoginRet5;
					IL_0355:
					num2 = num4;
					mSDKLoginRet8 = mSDKLoginRet11;
					mSDKLoginRet7 = mSDKLoginRet9;
					num = 4;
					continue;
				}
				break;
			}
			return mSDKLoginRet5;
		}

		public void LoginChannel(int type)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					((LoginSDKModule)(this)).QRCodeLogin((ChannelType)(ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 2:
					if (type == 3)
					{
						num = 1;
						break;
					}
					return;
				default:
					if (type != (1))
					{
						num = ((type == 0) ? 6 : 3);
					}
					else
					{
						num = 0;
					}
					break;
				case 3:
					num = ((type == 2) ? 4 : 2);
					break;
				case 6:
					((LoginSDKModule)(this))._ManualLogin((ChannelType)(2));
					return;
				case 0:
					((LoginSDKModule)(this))._ManualLogin((ChannelType)(1));
					return;
				case 1:
					((LoginSDKModule)(this)).QRCodeLogin((ChannelType)(2));
					return;
				}
			}
		}

		public void _ManualLogin(ChannelType channelType)
		{
			int num = 1;
			string text2 = default;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text;
				switch (num)
				{
				case 2:
				{
					string text3 = text2;
					if (!(text2 == "QQ"))
					{
						obj4 = text3;
						num = 5;
					}
					else
					{
						obj4 = text3;
						num = 4;
					}
					break;
				}
				case 5:
					obj3 = obj4;
					text = "";
					goto IL_0114;
				case 6:
					MSDKLogin.Login((string)(text2), (string)(""), (string)(""), (string)("{\"QRCode\":true}"));
					return;
				case 7:
					UnityEngine.Debug.Log(("[LoginSDKModule] _ManualLogin"));
					_loginstep = (LoginStep)2;
					text2 = ((ChannelType)((int)channelType)).ToMSDKChannel();
					if (text2 == "WeChat")
					{
						num = 0;
						break;
					}
					goto IL_00b9;
				default:
					if (_loginstep != (LoginStep)2)
					{
						num = 7;
						break;
					}
					return;
				case 4:
					obj3 = obj4;
					text = "all";
					goto IL_0114;
				case 0:
					if (!SDKUtil.IsWeChatInstalled())
					{
						num = 6;
						break;
					}
					goto IL_00b9;
				case 3:
					{
						MSDKLogin.Login((string)(obj), (string)(obj2), (string)(""), (string)(""));
						return;
					}
					IL_0114:
					obj2 = text;
					obj = obj3;
					num = 3;
					break;
					IL_00b9:
					num = 2;
					break;
				}
			}
		}

		public void QRCodeLogin(ChannelType channelType)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.Log(("[LoginSDKModule] _ManualLogin"));
					_loginstep = (LoginStep)2;
					text = ((ChannelType)((int)channelType)).ToMSDKChannel();
					num = ((channelType != (ChannelType)2) ? 2 : 3);
					break;
				case 3:
					MSDKLogin.Login((string)(text), (string)("all"), (string)(""), (string)("{\"QRCode\":true}"));
					return;
				default:
					if (_loginstep != (LoginStep)2)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					MSDKLogin.Login((string)(text), (string)(""), (string)(""), (string)("{\"QRCode\":true}"));
					return;
				}
			}
		}

		public void RefreshAccessToken()
		{
		}

		public void Logout()
		{
			int num = 4;
			Action<int> action2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					action2(0);
					goto case 0;
				case 0:
					num = 3;
					continue;
				case 1:
				{
					Action<int> action = this.m_OnLogOutResultCallback;
					if (action == null)
					{
						action2 = action;
						num = 0;
					}
					else
					{
						action2 = action;
						num = 2;
					}
					continue;
				}
				case 3:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = SceneUtil.FirstClientScene();
					TraceRt.ViewEnter((145317445));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
					TraceRt.ViewExit();
					return;
				}
				}
				((LoginSDKModule)(this))._EndLogin();
				_loginstep = (LoginStep)(0);
				LoginSDKModule.AccLogout();
				if (LoginSDKModule.UseWeGameLogin)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static MSDKLoginRet GetRecord()
		{
			int num = 0;
			MSDKLoginRet mSDKLoginRet = default;
			while (true)
			{
				switch (num)
				{
				default:
					mSDKLoginRet = MSDKLogin.GetLoginRet();
					if (mSDKLoginRet != null)
					{
						num = 2;
						continue;
					}
					goto IL_008c;
				case 3:
					UnityEngine.Debug.LogError(("GetAccountInfo Error"));
					break;
				case 2:
					if (((MSDKBaseRet)(mSDKLoginRet)).RetCode == 0)
					{
						num = 1;
						continue;
					}
					goto IL_008c;
				case 1:
					{
						UnityEngine.Debug.Log((ZString.Concat((string)("RefreshTokenContent:"), (string)(((MSDKLoginRet)(mSDKLoginRet)).Token))));
						break;
					}
					IL_008c:
					num = 3;
					continue;
				}
				break;
			}
			return mSDKLoginRet;
		}

		public static void AccLogout()
		{
			int num = 4;
			TssSDKModule tssSDKModule2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((TssSDKModule)(tssSDKModule2)).Logout();
					goto case 1;
				case 1:
					num = 5;
					break;
				case 0:
				{
					TssSDKModule tssSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<TssSDKModule>();
					if (tssSDKModule == null)
					{
						tssSDKModule2 = tssSDKModule;
						num = 1;
					}
					else
					{
						tssSDKModule2 = tssSDKModule;
						num = 3;
					}
					break;
				}
				case 2:
					MSDKLogin.Logout((string)(""), (string)(""), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0037;
				default:
					if (!LoginSDKModule.UseWeGameLogin)
					{
						num = 2;
						break;
					}
					goto IL_0037;
				case 5:
					{
						NetworkComponent.AccountInfo = new MSDKLoginRet();
						return;
					}
					IL_0037:
					num = 0;
					break;
				}
			}
		}

		public void RegisterLoginResultCallback(Action<MSDKLoginRet> callback)
		{
			if (callback != null)
			{
				switch (0)
				{
				}
				((LoginSDKModule)(this)).OnLoginResultCallback += (Action<MSDKLoginRet>)(callback);
			}
		}

		public void UnregisterLoginResultCallback(Action<MSDKLoginRet> callback)
		{
			if (callback != null)
			{
				switch (0)
				{
				}
				((LoginSDKModule)(this)).OnLoginResultCallback -= (Action<MSDKLoginRet>)(callback);
			}
		}

		public void RegisterLogOutResultCallback(Action<int> callback)
		{
			if (callback != null)
			{
				switch (0)
				{
				}
				((LoginSDKModule)(this)).OnLogOutResultCallback += (Action<int>)(callback);
			}
		}

		public void UnregisterLogOutResultCallback(Action<int> callback)
		{
			if (callback != null)
			{
				switch (0)
				{
				}
				((LoginSDKModule)(this)).OnLogOutResultCallback -= (Action<int>)(callback);
			}
		}

		public void AddListenEvent()
		{
			MSDKLogin.LoginRetEvent += (OnMSDKRetEventHandler<MSDKLoginRet>)(new OnMSDKRetEventHandler<MSDKLoginRet>(OnLoginRetEvent));
			MSDKLogin.LoginBaseRetEvent += (OnMSDKRetEventHandler<MSDKBaseRet>)(new OnMSDKRetEventHandler<MSDKBaseRet>(OnLoginBaseRetEvent));
			MSDKWebView.WebViewRetEvent += (OnMSDKRetEventHandler<MSDKWebViewRet>)(new OnMSDKRetEventHandler<MSDKWebViewRet>(OnWebViewRetEvent));
		}

		public void RemoveListenEvent()
		{
			MSDKLogin.LoginRetEvent -= (OnMSDKRetEventHandler<MSDKLoginRet>)(new OnMSDKRetEventHandler<MSDKLoginRet>(OnLoginRetEvent));
			MSDKLogin.LoginBaseRetEvent -= (OnMSDKRetEventHandler<MSDKBaseRet>)(new OnMSDKRetEventHandler<MSDKBaseRet>(OnLoginBaseRetEvent));
			MSDKWebView.WebViewRetEvent -= (OnMSDKRetEventHandler<MSDKWebViewRet>)(new OnMSDKRetEventHandler<MSDKWebViewRet>(OnWebViewRetEvent));
		}

		private void OnLoginRetEvent(MSDKLoginRet loginRet)
		{
			int num = 10;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((MSDKBaseRet)(loginRet)).MethodNameId != ExprUtility.Multiply((279410775), (1201556140))) ? 5 : 8);
					break;
				case 3:
					text = "Bind";
					goto IL_0171;
				case 6:
					num = ((((MSDKBaseRet)(loginRet)).MethodNameId == 113) ? 3 : 1);
					break;
				case 2:
					text = "LoginWithConfirmCode";
					((LoginSDKModule)(this)).OnLogin((MSDKLoginRet)(loginRet), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0171;
				default:
					UnityEngine.Debug.Log(("OnLoginRetNotify in LoginSDKModule"));
					text = "";
					num = ((((MSDKBaseRet)(loginRet)).MethodNameId != ExprUtility.Multiply((-1283068237), (-1515113008))) ? 6 : 4);
					break;
				case 5:
					if (((MSDKBaseRet)(loginRet)).MethodNameId == 118)
					{
						num = 2;
						break;
					}
					goto IL_0171;
				case 8:
					text = "QueryUserInfo";
					goto IL_0171;
				case 9:
					text = "AutoLogin";
					((LoginSDKModule)(this)).OnAutoLogin((MSDKLoginRet)(loginRet));
					goto IL_0171;
				case 1:
					num = ((((MSDKBaseRet)(loginRet)).MethodNameId == 111) ? 9 : 7);
					break;
				case 4:
					text = "Login";
					((LoginSDKModule)(this)).OnLogin((MSDKLoginRet)(loginRet), (((byte)(0))) != 0);
					goto IL_0171;
				case 0:
					{
						Log.LogInfo((string)(ZString.Concat((string)(text), (string)(loginRet.ToString()))));
						return;
					}
					IL_0171:
					num = 0;
					break;
				}
			}
		}

		private void OnWebViewRetEvent(MSDKWebViewRet webViewRet)
		{
			Log.LogInfo((string)(ZString.Format((string)("[LoginSDKModule] OnWebViewRetEvent msgType={0}, retCode={1}"), (((MSDKWebViewRet)(webViewRet)).MsgType), (((MSDKBaseRet)(webViewRet)).RetCode))));
		}

		private void OnLoginBaseRetEvent(MSDKBaseRet baseRet)
		{
			int num = 5;
			string text = default;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 0;
					break;
				case 3:
				{
					text = "Logout";
					Action<int> action2 = this.m_OnLogOutResultCallback;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 1;
					}
					break;
				}
				default:
					text = "";
					if (((MSDKBaseRet)(baseRet)).MethodNameId == 117)
					{
						num = 3;
						break;
					}
					goto IL_00c9;
				case 0:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = SceneUtil.FirstClientScene();
					TraceRt.ViewEnter((201900754));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
					TraceRt.ViewExit();
					goto IL_00c9;
				}
				case 1:
					action(((MSDKBaseRet)(baseRet)).RetCode);
					goto case 2;
				case 4:
					{
						Log.LogInfo((string)(ZString.Concat((string)(text), (string)(baseRet.ToString()))));
						return;
					}
					IL_00c9:
					num = 4;
					break;
				}
			}
		}

		private void OnAutoLogin(MSDKLoginRet loginRet)
		{
						goto __obf_state_1226_default;
			__obf_state_1226_1:
				((LoginSDKModule)(this))._EndLogin();
				NetworkComponent.AccountInfo = LoginSDKModule.GetRecord();
				goto IL_001a;
			__obf_state_1226_default:
				if (((MSDKBaseRet)(loginRet)).RetCode == 0)
				{
					goto __obf_state_1226_1;
				}
				goto IL_001a;
			__obf_state_1226_0:
				{
					((LoginSDKModule)(this))._LoginCallBack((MSDKLoginRet)(loginRet));
					return;
				}
			IL_001a:
				goto __obf_state_1226_0;


		}

		private void OnLogin(MSDKLoginRet loginRet, bool useConfirmCode)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((LoginSDKModule)(this))._EndLogin();
					num = ((((MSDKBaseRet)(loginRet)).RetCode == 0) ? 3 : 0);
					break;
				case 3:
					NetworkComponent.AccountInfo = LoginSDKModule.GetRecord();
					((LoginSDKModule)(this))._LoginCallBack((MSDKLoginRet)(loginRet));
					return;
				case 0:
					UnityEngine.Debug.Log((ZString.Concat((string)("[LoginSDKModule] _OnLoginEvent Error = "), (string)(loginRet.ToString()))));
					num = ((!useConfirmCode) ? 4 : 2);
					break;
				case 2:
					UnityEngine.Debug.Log(("[LoginSDKModule] Login failed, try to login again with confirm code"));
					MSDKLogin.LoginWithConfirmCode((ExprUtility.Multiply((-1691519837), (0))), (string)(((MSDKLoginRet)(loginRet)).ConfirmCode), (string)(((MSDKBaseRet)(loginRet)).ExtraJson));
					return;
				case 4:
					((LoginSDKModule)(this))._LoginCallBack((MSDKLoginRet)(loginRet));
					return;
				}
			}
		}

		private void handleDiifAccount(MSDKBaseRet baseRet)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					switch (num2 - (1011))
					{
					case 0:
					case 1:
					case 2:
					case 3:
						break;
					}
					return;
				}
				num2 = ((MSDKBaseRet)(baseRet)).RetCode;
				if (num2 != 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void _EndLogin()
		{
		}

		private void _LoginCallBack(MSDKLoginRet loginRet)
		{
			int num = 1;
			TssSDKModule tssSDKModule = default;
			Action<MSDKLoginRet> action2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
					ReportSDKModule reportSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<ReportSDKModule>();
					((ReportSDKModule)(reportSDKModule)).SetGPMOpenId((string)(((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId));
					string text = ((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId;
					((ReportSDKModule)(reportSDKModule)).SetTGPAOpenId((string)(text));
					((ReportSDKModule)(reportSDKModule)).TGPADeviceBind((Dictionary<string, string>)(new Dictionary<string, string> { { "openid", text } }));
					((ReportSDKModule)(reportSDKModule)).SetTGPAReportSceneInfo((TGPASceneID)(3));
					((ReportSDKModule)(reportSDKModule)).SetTGPATargetFPSInfo((FrameRateController.LogicalTargetFps));
					((PushModule)(((SDKManager)(SDKManager.Instance)).GetModule<PushModule>())).ResisterXGPush();
					TssSDKModule tssSDKModule2 = ((SDKManager)(SDKManager.Instance)).GetModule<TssSDKModule>();
					if (tssSDKModule2 == null)
					{
						tssSDKModule = tssSDKModule2;
						num = 3;
					}
					else
					{
						tssSDKModule = tssSDKModule2;
						num = 5;
					}
					break;
				}
				case 4:
					((HttpDnsManager)(Singleton<HttpDnsManager>.Instance)).SetOpenId((string)(((MSDKLoginRet)(loginRet)).OpenId));
					return;
				case 2:
					action2(loginRet);
					goto case 0;
				default:
				{
					_loginstep = (LoginStep)(0);
					Action<MSDKLoginRet> action = this.m_OnLoginResultCallback;
					if (action == null)
					{
						action2 = action;
						num = 0;
					}
					else
					{
						action2 = action;
						num = 2;
					}
					break;
				}
				case 5:
					((TssSDKModule)(tssSDKModule)).OnLoginSuccess((string)(((MSDKLoginRet)(loginRet)).OpenId), (((MSDKLoginRet)(loginRet)).ChannelId));
					goto case 3;
				case 3:
					num = 4;
					break;
				case 6:
					if (((MSDKBaseRet)(loginRet)).RetCode == 0)
					{
						num = 7;
						break;
					}
					return;
				case 0:
					num = 6;
					break;
				}
			}
		}

		private void ParseLoginRet(MSDKLoginRet loginRet)
		{
			int num = 5;
			string value = default;
			Dictionary<string, object> dictionary = default;
			Dictionary<string, object> dictionary2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					value = dictionary["launchfrom"].ToString();
					goto IL_0051;
				case 1:
					num = ((!dictionary.ContainsKey("openid")) ? 9 : 0);
					break;
				case 9:
					UnityEngine.Debug.LogError(("Openid error"));
					return;
				case 8:
					dictionary = dictionary2["params"] as Dictionary<string, object>;
					num = ((dictionary == null) ? 3 : 11);
					break;
				case 11:
					value = "";
					num = ((!dictionary.ContainsKey("launchfrom")) ? 4 : 7);
					break;
				case 12:
					num = ((!string.IsNullOrEmpty(value)) ? 1 : 10);
					break;
				case 2:
					if (dictionary2.ContainsKey("params"))
					{
						num = 8;
						break;
					}
					goto IL_008e;
				case 4:
					if (dictionary.ContainsKey("_wxobject_message_ext"))
					{
						num = 13;
						break;
					}
					goto IL_0051;
				case 10:
					UnityEngine.Debug.LogError(("Channel error"));
					return;
				default:
					dictionary2 = GCloud.MSDK.MiniJSON.Json.Deserialize((string)(((MSDKBaseRet)(loginRet)).ExtraJson)) as Dictionary<string, object>;
					if (dictionary2 != null)
					{
						num = 2;
						break;
					}
					goto IL_008e;
				case 6:
					UnityEngine.Debug.LogError(("ExtraDict error"));
					return;
				case 13:
					value = dictionary["_wxobject_message_ext"].ToString();
					goto IL_0051;
				case 3:
					UnityEngine.Debug.LogError(("paramDict error"));
					return;
				case 0:
					{
						dictionary["openid"].ToString();
						return;
					}
					IL_008e:
					num = 6;
					break;
					IL_0051:
					num = 12;
					break;
				}
			}
		}
	}
}
