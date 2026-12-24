namespace VGame.Model.SDK
{
	public class WebViewSDKModule : SDKModuleBase
	{
		public const int MsgTypeClose = 100;

		public const int MsgTypeJsCallNative = 101;

		public const int MsgTypeJsShare = 102;

		public const int MsgTypeJsSendMessage = 103;

		[CompilerGenerated]
		private Action<MSDKWebViewRet> m_OnWebViewMessage;

		public override string ModuleName => "WebView";

		public event Action<MSDKWebViewRet> OnWebViewMessage
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<MSDKWebViewRet> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnWebViewMessage;
						break;
					case 1:
					{
						Action<MSDKWebViewRet> action = action2;
						Action<MSDKWebViewRet> value2 = (Action<MSDKWebViewRet>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnWebViewMessage, value2, action);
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
				Action<MSDKWebViewRet> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnWebViewMessage;
						break;
					case 0:
					{
						Action<MSDKWebViewRet> action = action2;
						Action<MSDKWebViewRet> value2 = (Action<MSDKWebViewRet>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnWebViewMessage, value2, action);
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
			MSDKWebView.WebViewRetEvent += (OnMSDKRetEventHandler<MSDKWebViewRet>)(new OnMSDKRetEventHandler<MSDKWebViewRet>(OnWebViewRetEvent));
		}

		public override void Dispose()
		{
			MSDKWebView.WebViewRetEvent -= (OnMSDKRetEventHandler<MSDKWebViewRet>)(new OnMSDKRetEventHandler<MSDKWebViewRet>(OnWebViewRetEvent));
			this.m_OnWebViewMessage = null;
			((SDKModuleBase)(this)).Dispose();
		}

		private void OpenUrl(string url, MSDKWebViewOrientation screenType = MSDKWebViewOrientation.Auto, bool isFullScreen = false, bool isUseURLEncode = true, string extraJson = "", bool isBrowser = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)("[SDK] WebView OpenUrl failed: url is null or empty"));
					return;
				default:
					num = ((!string.IsNullOrEmpty(url)) ? 0 : 2);
					break;
				case 0:
					Log.LogInfo((string)(ZString.Format((string)("[SDK] WebView OpenUrl url={0} screenType={1} fullScreen={2} browser={3}"), (string)(url), (MSDKWebViewOrientation)((int)screenType), ((isFullScreen ? ((byte)1) : ((byte)0))) != 0, ((isBrowser ? ((byte)1) : ((byte)0))) != 0)));
					MSDKWebView.OpenUrl((string)(url), (MSDKWebViewOrientation)((int)screenType), ((isFullScreen ? ((byte)1) : ((byte)0))) != 0, ((isUseURLEncode ? ((byte)1) : ((byte)0))) != 0, (string)(extraJson), ((isBrowser ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		public void OpenEmbeddedUrl(string url, MSDKWebViewOrientation orientation = MSDKWebViewOrientation.Landscape, bool showToolBar = true, bool isFullScreen = true, bool isUseURLEncode = false)
		{
			string text = "";
			text = WebViewSDKModule.BuildExtraJson((((byte)(1))) != 0, ((showToolBar ? ((byte)1) : ((byte)0))) != 0, ((isFullScreen ? ((byte)1) : ((byte)0))) != 0, ((((showToolBar ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (string)(""));
			((WebViewSDKModule)(this)).OpenUrl((string)(url), (MSDKWebViewOrientation)((int)orientation), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((isUseURLEncode ? ((byte)1) : ((byte)0))) != 0, (string)(text), (((byte)(0))) != 0);
		}

		public void OpenSystemBrowser(string url, bool isUseURLEncode = false)
		{
			((WebViewSDKModule)(this)).OpenUrl((string)(url), (MSDKWebViewOrientation)(1), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((isUseURLEncode ? ((byte)1) : ((byte)0))) != 0, (string)(""), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private static string BuildExtraJson(bool isEmbed, bool toolBarEnable, bool fullScreen, bool landscapeBarHideable, string shareChannel = "")
		{
			int num = 3;
			object obj19 = default;
			object obj21 = default;
			object obj23 = default;
			object obj36 = default;
			object obj17 = default;
			object obj16 = default;
			object obj15 = default;
			object obj14 = default;
			object obj41 = default;
			object obj43 = default;
			object obj31 = default;
			object obj29 = default;
			object obj34 = default;
			object obj33 = default;
			object obj32 = default;
			object obj7 = default;
			object obj9 = default;
			object obj11 = default;
			object obj13 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			object obj4 = default;
			object obj5 = default;
			while (true)
			{
				object obj18;
				object obj20;
				object obj22;
				string text;
				object obj24;
				object obj25;
				object obj26;
				object obj27;
				string text2;
				object obj35;
				string text4;
				object obj28;
				object obj30;
				string text3;
				switch (num)
				{
				case 0:
					obj18 = obj19;
					obj20 = obj21;
					obj22 = obj23;
					text = "true";
					goto IL_0165;
				default:
					if (!isEmbed)
					{
						obj36 = "{{\"isEmbedWebView\":{0},\"withDialog\":true,\"WEBVIEW_IS_FULLSCREEN\":{1},\"WEBVIEW_TOOL_BAR_ENABLE\":{2},\"WEBVIEW_LANDSCAPE_BAR_HIDEABLE\":{3},\"WEBVIEW_SHARE_CHANNEL\":\"{4}\"}}";
						num = 6;
					}
					else
					{
						obj36 = "{{\"isEmbedWebView\":{0},\"withDialog\":true,\"WEBVIEW_IS_FULLSCREEN\":{1},\"WEBVIEW_TOOL_BAR_ENABLE\":{2},\"WEBVIEW_LANDSCAPE_BAR_HIDEABLE\":{3},\"WEBVIEW_SHARE_CHANNEL\":\"{4}\"}}";
						num = 11;
					}
					break;
				case 5:
					obj24 = obj17;
					obj25 = obj16;
					obj26 = obj15;
					obj27 = obj14;
					text2 = "false";
					goto IL_019e;
				case 12:
					obj18 = obj19;
					obj20 = obj21;
					obj22 = obj23;
					text = "false";
					goto IL_0165;
				case 6:
					obj35 = obj36;
					text4 = "false";
					goto IL_0107;
				case 10:
					obj24 = obj17;
					obj25 = obj16;
					obj26 = obj15;
					obj27 = obj14;
					text2 = "true";
					goto IL_019e;
				case 4:
				{
					object obj40 = obj41;
					object obj42 = obj43;
					if (!fullScreen)
					{
						obj31 = obj42;
						obj29 = obj40;
						num = 9;
					}
					else
					{
						obj31 = obj42;
						obj29 = obj40;
						num = 1;
					}
					break;
				}
				case 2:
				{
					object obj37 = obj34;
					object obj38 = obj33;
					object obj39 = obj32;
					if (!toolBarEnable)
					{
						obj23 = obj39;
						obj21 = obj38;
						obj19 = obj37;
						num = 12;
					}
					else
					{
						obj23 = obj39;
						obj21 = obj38;
						obj19 = obj37;
						num = 0;
					}
					break;
				}
				case 11:
					obj35 = obj36;
					text4 = "true";
					goto IL_0107;
				case 1:
					obj28 = obj29;
					obj30 = obj31;
					text3 = "true";
					goto IL_0132;
				case 9:
					obj28 = obj29;
					obj30 = obj31;
					text3 = "false";
					goto IL_0132;
				case 8:
				{
					object obj6 = obj7;
					object obj8 = obj9;
					object obj10 = obj11;
					object obj12 = obj13;
					if (!landscapeBarHideable)
					{
						obj14 = obj12;
						obj15 = obj10;
						obj16 = obj8;
						obj17 = obj6;
						num = 5;
					}
					else
					{
						obj14 = obj12;
						obj15 = obj10;
						obj16 = obj8;
						obj17 = obj6;
						num = 10;
					}
					break;
				}
				case 7:
					{
						return ZString.Format((string)(obj), (string)(obj2), (string)(obj3), (string)(obj4), (string)(obj5), (string)(shareChannel));
					}
					IL_0132:
					obj32 = text3;
					obj33 = obj30;
					obj34 = obj28;
					num = 2;
					break;
					IL_019e:
					obj5 = text2;
					obj4 = obj27;
					obj3 = obj26;
					obj2 = obj25;
					obj = obj24;
					num = 7;
					break;
					IL_0165:
					obj13 = text;
					obj11 = obj22;
					obj9 = obj20;
					obj7 = obj18;
					num = 8;
					break;
					IL_0107:
					obj43 = text4;
					obj41 = obj35;
					num = 4;
					break;
				}
			}
		}

		public void OpenGameDataAuthCenter(string url, MSDKWebViewOrientation screenType = MSDKWebViewOrientation.Auto, bool isFullScreen = false, string extraJson = "")
		{
			Log.LogInfo((string)(ZString.Format((string)("[SDK] WebView OpenGameDataAuthCenter url={0}"), (string)(url))));
			MSDKWebView.OpenGameDataAuthCenter((string)(url), (MSDKWebViewOrientation)((int)screenType), ((isFullScreen ? ((byte)1) : ((byte)0))) != 0, (string)(extraJson));
		}

		public void OpenDeleteAccountUrl(string url, MSDKWebViewOrientation screenType = MSDKWebViewOrientation.Auto, bool isFullScreen = false, string extraJson = "")
		{
			Log.LogInfo((string)(ZString.Format((string)("[SDK] WebView OpenDeleteAccountUrl url={0}"), (string)(url))));
			MSDKWebView.OpenDeleteAccountUrl((string)(url), (MSDKWebViewOrientation)((int)screenType), ((isFullScreen ? ((byte)1) : ((byte)0))) != 0, (string)(extraJson));
		}

		public string GetEncodeUrl(string url)
		{
			int num = 2;
			string text2 = default;
			object obj5 = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				object obj3;
				string text;
				switch (num)
				{
				default:
					num = ((!string.IsNullOrEmpty(url)) ? 1 : 3);
					break;
				case 1:
					text2 = MSDKWebView.GetEncodeUrl((string)(url));
					obj = "[SDK] WebView GetEncodeUrl src={0} encoded={1}";
					obj3 = url;
					text = text2;
					if (text == null)
					{
						obj5 = text;
						obj4 = obj3;
						obj2 = obj;
						num = 0;
						break;
					}
					goto IL_00b2;
				case 3:
					Log.LogError((string)("[SDK] WebView GetEncodeUrl failed: url is null or empty"));
					return url;
				case 4:
					Log.LogInfo((string)(ZString.Format((string)(obj2), (string)(obj4), (string)(obj5))));
					if (!string.IsNullOrEmpty(text2))
					{
						return text2;
					}
					return url;
				case 0:
					{
						obj = obj2;
						obj3 = obj4;
						text = "null";
						goto IL_00b2;
					}
					IL_00b2:
					obj5 = text;
					obj4 = obj3;
					obj2 = obj;
					num = 4;
					break;
				}
			}
		}

		public void CallJS(string jsonJsParam)
		{
			Log.LogInfo((string)(ZString.Format((string)("[SDK] WebView CallJS param={0}"), (string)(jsonJsParam))));
			MSDKWebView.CallJS((string)(jsonJsParam));
		}

		public void SetPosition(int x, int y, int width, int height)
		{
			Log.LogInfo((string)(ZString.Format((string)("[SDK] WebView SetPosition x={0} y={1} w={2} h={3}"), (x), (y), (width), (height))));
			MSDKWebView.SetPosition((x), (y), (width), (height));
		}

		public void SetVisibility(bool visibility)
		{
			Log.LogInfo((string)(ZString.Format((string)("[SDK] WebView SetVisibility={0}"), ((visibility ? ((byte)1) : ((byte)0))) != 0)));
			MSDKWebView.SetVisibility(((visibility ? ((byte)1) : ((byte)0))) != 0);
		}

		public void Close()
		{
			Log.LogInfo((string)("[SDK] WebView Close"));
			MSDKWebView.Close();
		}

		private void OnWebViewRetEvent(MSDKWebViewRet webViewRet)
		{
			int num = ((webViewRet == null) ? 3 : 4);
			object obj2 = default;
			object obj4 = default;
			int num3 = default;
			int num5 = default;
			int num7 = default;
			object obj5 = default;
			while (true)
			{
				object obj;
				object obj3;
				int num2;
				int num4;
				int num6;
				string text;
				switch (num)
				{
				case 2:
					Log.LogInfo((string)(ZString.Format((string)(obj2), (string)(obj4), (num3), (num5), (num7), (string)(obj5), (((MSDKWebViewRet)(webViewRet)).EmbedProgress))));
					if (!string.IsNullOrEmpty(((MSDKWebViewRet)(webViewRet)).MsgJsonData))
					{
						num = 1;
						continue;
					}
					break;
				case 4:
				{
					string text2 = WebViewSDKModule.ResolveMethodTag((((MSDKBaseRet)(webViewRet)).MethodNameId));
					obj = "[SDK] WebView Callback - MethodTag:{0}, MethodNameId:{1}, MsgType:{2}, RetCode:{3}, EmbedUrl:{4}, EmbedProgress:{5}";
					obj3 = text2;
					num2 = ((MSDKBaseRet)(webViewRet)).MethodNameId;
					num4 = ((MSDKWebViewRet)(webViewRet)).MsgType;
					num6 = ((MSDKBaseRet)(webViewRet)).RetCode;
					text = ((MSDKWebViewRet)(webViewRet)).EmbedUrl;
					if (text == null)
					{
						obj5 = text;
						num7 = num6;
						num5 = num4;
						num3 = num2;
						obj4 = obj3;
						obj2 = obj;
						num = 0;
						continue;
					}
					goto IL_0140;
				}
				default:
					Log.LogError((string)("[SDK] WebView callback ret is null"));
					return;
				case 0:
					obj = obj2;
					obj3 = obj4;
					num2 = num3;
					num4 = num5;
					num6 = num7;
					text = "null";
					goto IL_0140;
				case 1:
					{
						Log.LogInfo((string)(ZString.Format((string)("[SDK] WebView MsgJsonData:{0}"), (string)(((MSDKWebViewRet)(webViewRet)).MsgJsonData))));
						break;
					}
					IL_0140:
					obj5 = text;
					num7 = num6;
					num5 = num4;
					num3 = num2;
					obj4 = obj3;
					obj2 = obj;
					num = 2;
					continue;
				}
				break;
			}
			try
			{
				num = 1;
				Action<MSDKWebViewRet> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						action(webViewRet);
						return;
					case 2:
						return;
					}
					Action<MSDKWebViewRet> action2 = this.m_OnWebViewMessage;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 0;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)(ZString.Format((string)("[SDK] WebView OnWebViewMessage handler error:{0}\n{1}"), (string)(ex2.Message), (string)(ex2.StackTrace))));
			}
		}

		private static string ResolveMethodTag(int methodNameId)
		{
			return 0 switch
			{
				_ => (methodNameId - 411) switch
				{
					1 => "GetEncodeUrl", 
					2 => "JsCallNative", 
					3 => "JsShare", 
					4 => "JsSendMessage", 
					0 => "CloseWebView", 
					6 => "OpenUrl", 
					_ => "Unknown", 
				}, 
			};
		}
	}
}
