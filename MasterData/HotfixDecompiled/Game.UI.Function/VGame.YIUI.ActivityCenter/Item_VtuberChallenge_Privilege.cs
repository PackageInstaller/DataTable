namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_VtuberChallenge_Privilege : Item_VtuberChallenge_PrivilegeBase
	{
		private string _url;

		private bool _isAlreadySetQuestion;

		private long _questBeginTimeSec;

		private bool _webViewAudioMuted;

		private float _savedMainVolume;

		protected override void Initialize()
		{
			int num = 0;
			WebViewSDKModule webViewSDKModule = default;
			while (true)
			{
				switch (num)
				{
				default:
					((TMP_Text)(((Item_VtuberChallenge_PrivilegeBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(Lang.GetText((1500064), (((byte)(0))) != 0));
					((TMP_Text)(((Item_VtuberChallenge_PrivilegeBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(Lang.GetText((1500070), (((byte)(0))) != 0));
					((TMP_Text)(((Item_VtuberChallenge_PrivilegeBase)(this)).u_ComTxt_TipsTextMeshProUGUI_1)).text = (string)(Lang.GetText((1500069), (((byte)(0))) != 0));
					webViewSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<WebViewSDKModule>();
					if (webViewSDKModule != null)
					{
						break;
					}
					return;
				case 1:
					((WebViewSDKModule)(webViewSDKModule)).OnWebViewMessage += (Action<MSDKWebViewRet>)(new Action<MSDKWebViewRet>(OnWebViewMessage));
					return;
				}
				num = 1;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			WebViewSDKModule webViewSDKModule = default;
						goto __obf_state_1116_default;
			__obf_state_1116_2:
				((WebViewSDKModule)(webViewSDKModule)).OnWebViewMessage -= (Action<MSDKWebViewRet>)(new Action<MSDKWebViewRet>(OnWebViewMessage));
				goto IL_0033;
			__obf_state_1116_default:
				webViewSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<WebViewSDKModule>();
				if (webViewSDKModule != null)
				{
					goto __obf_state_1116_2;
				}
				goto IL_0033;
			__obf_state_1116_1:
				{
					((Item_VtuberChallenge_Privilege)(this)).RestoreGameAudio();
					return;
				}
			IL_0033:
				goto __obf_state_1116_1;


		}

		protected override void OnEventOpenUrlAction()
		{
			int num = 7;
			WebViewSDKModule webViewSDKModule = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					webViewSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<WebViewSDKModule>();
					text = ((WebViewSDKModule)(webViewSDKModule)).GetEncodeUrl((string)(Item_VtuberChallenge_Privilege.AppendAreaId((string)(_url))));
					num = (string.IsNullOrEmpty(text) ? 1 : 6);
					break;
				case 0:
				{
					string text3 = Lang.GetText((1500092), (((byte)(0))) != 0);
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					int num5 = 0;
					TraceRt.ViewEnter((6521991));
					UIHelper.ShowTips((string)(text3), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					if (_questBeginTimeSec > 0)
					{
						num = 4;
						break;
					}
					goto IL_00f0;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30015), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num = (_isAlreadySetQuestion ? 3 : 5);
					break;
				case 3:
				{
					string text2 = Lang.GetText((ExprUtility.Xor((-999932441), (-999236029))), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((122633012));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					if (TimeHelper.ServerNow() < _questBeginTimeSec * (1000))
					{
						num = 0;
						break;
					}
					goto IL_00f0;
				case 1:
					Log.LogError((string)("[VtuberChallenge] 出题链接为空，无法打开 webview"));
					return;
				case 6:
					{
						Log.LogInfo((string)("MSDKOpenUrlWithCryptoLoginInfo:{0}"), (string)(text));
						((Item_VtuberChallenge_Privilege)(this)).MuteGameAudio();
						((WebViewSDKModule)(webViewSDKModule)).OpenEmbeddedUrl((string)(text), (MSDKWebViewOrientation)(3), (((byte)(1))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_00f0:
					num = 2;
					break;
				}
			}
		}

		public void SetData(bool isAlreadySetQuestion, string url, long questBeginTimeSec)
		{
			int num = 1;
			Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege3 = default;
			Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege5 = default;
			Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege4 = default;
			object url2 = default;
			Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege = default;
			int num2 = default;
			while (true)
			{
				Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege2;
				object obj;
				Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege6;
				int num3;
				switch (num)
				{
				case 0:
					item_VtuberChallenge_Privilege2 = item_VtuberChallenge_Privilege3;
					obj = url.Trim();
					goto IL_009f;
				case 2:
					item_VtuberChallenge_Privilege6 = item_VtuberChallenge_Privilege5;
					num3 = 0;
					goto IL_00c6;
				case 3:
					item_VtuberChallenge_Privilege6 = item_VtuberChallenge_Privilege5;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c6;
				default:
					if (url == null)
					{
						item_VtuberChallenge_Privilege3 = this;
						num = 4;
					}
					else
					{
						item_VtuberChallenge_Privilege3 = this;
						num = 0;
					}
					break;
				case 6:
					item_VtuberChallenge_Privilege4._url = (string)url2;
					_isAlreadySetQuestion = isAlreadySetQuestion;
					_questBeginTimeSec = questBeginTimeSec;
					if (!isAlreadySetQuestion)
					{
						item_VtuberChallenge_Privilege5 = this;
						num = 2;
					}
					else
					{
						item_VtuberChallenge_Privilege5 = this;
						num = 3;
					}
					break;
				case 4:
					item_VtuberChallenge_Privilege2 = item_VtuberChallenge_Privilege3;
					obj = null;
					goto IL_009f;
				case 5:
					{
						((Item_VtuberChallenge_PrivilegeBase)(item_VtuberChallenge_Privilege)).ApplyStateIsSetQuestion((Item_VtuberChallenge_PrivilegeBase.EIsSetQuestion)(num2));
						return;
					}
					IL_00c6:
					num2 = num3;
					item_VtuberChallenge_Privilege = item_VtuberChallenge_Privilege6;
					num = 5;
					break;
					IL_009f:
					url2 = obj;
					item_VtuberChallenge_Privilege4 = item_VtuberChallenge_Privilege2;
					num = 6;
					break;
				}
			}
		}

		private void OnWebViewMessage(MSDKWebViewRet webViewRet)
		{
			if (webViewRet == null)
			{
				return;
			}
			int num = 3;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					num = ((((MSDKBaseRet)(webViewRet)).MethodNameId == 411) ? 2 : 4);
					break;
				case 2:
					num3 = 1;
					goto IL_00ce;
				case 4:
					num3 = ((((MSDKWebViewRet)(webViewRet)).MsgType == 100) ? 1 : 0);
					goto IL_00ce;
				case 1:
					((Item_VtuberChallenge_Privilege)(this)).RestoreGameAudio();
					return;
				case 0:
					{
						bool flag = (byte)num2 != 0;
						Log.LogInfo((string)("[VtuberChallenge][WebViewAudio] OnWebViewMessage methodNameId={0} msgType={1} isClose={2} muted={3}"), (((MSDKBaseRet)(webViewRet)).MethodNameId), (((MSDKWebViewRet)(webViewRet)).MsgType), ((flag ? ((byte)1) : ((byte)0))) != 0, ((_webViewAudioMuted ? ((byte)1) : ((byte)0))) != 0);
						if (flag)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_00ce:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		private void MuteGameAudio()
		{
			int num = 4;
			Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege6 = default;
			Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege8 = default;
			float? num4 = default;
			float? num5 = default;
			Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege4 = default;
			Scene scene = default;
			Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege2 = default;
			SettingsComponent settingsComponent = default;
			SettingsData settingsData = default;
			object obj = default;
			Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege = default;
			float savedMainVolume = default;
			while (true)
			{
				Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege5;
				float? num3;
				Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege3;
				float num2;
				object obj2;
				switch (num)
				{
				case 10:
					item_VtuberChallenge_Privilege5 = item_VtuberChallenge_Privilege6;
					num3 = null;
					goto IL_01a7;
				case 3:
				{
					Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege9 = item_VtuberChallenge_Privilege8;
					num4 = num5;
					if (!num4.HasValue)
					{
						item_VtuberChallenge_Privilege4 = item_VtuberChallenge_Privilege9;
						num = 5;
					}
					else
					{
						item_VtuberChallenge_Privilege4 = item_VtuberChallenge_Privilege9;
						num = 0;
					}
					break;
				}
				case 12:
				{
					_webViewAudioMuted = (byte)(1) != 0;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 2;
					}
					else
					{
						scene = clientScene;
						num = 6;
					}
					break;
				}
				case 5:
					item_VtuberChallenge_Privilege3 = item_VtuberChallenge_Privilege4;
					num2 = -1148162845;
					goto IL_01d0;
				case 1:
				{
					Item_VtuberChallenge_Privilege item_VtuberChallenge_Privilege7 = item_VtuberChallenge_Privilege2;
					SettingsData settingsData2 = ((SettingsComponent)(settingsComponent)).SettingsData;
					if (settingsData2 == null)
					{
						settingsData = settingsData2;
						item_VtuberChallenge_Privilege6 = item_VtuberChallenge_Privilege7;
						num = 10;
					}
					else
					{
						settingsData = settingsData2;
						item_VtuberChallenge_Privilege6 = item_VtuberChallenge_Privilege7;
						num = 13;
					}
					break;
				}
				case 0:
					item_VtuberChallenge_Privilege3 = item_VtuberChallenge_Privilege4;
					num2 = num4.GetValueOrDefault();
					goto IL_01d0;
				case 2:
					obj2 = null;
					goto IL_0162;
				case 11:
					item_VtuberChallenge_Privilege5 = item_VtuberChallenge_Privilege2;
					num3 = null;
					goto IL_01a7;
				case 13:
					item_VtuberChallenge_Privilege5 = item_VtuberChallenge_Privilege6;
					num3 = ((SettingsData)(settingsData)).MainVolume;
					goto IL_01a7;
				default:
					num = (_webViewAudioMuted ? 7 : 12);
					break;
				case 6:
					obj2 = ((Entity)(scene)).SettingsComp();
					goto IL_0162;
				case 7:
					Log.LogInfo((string)("[VtuberChallenge][WebViewAudio] MuteGameAudio skipped: already muted"));
					return;
				case 8:
					settingsComponent = (SettingsComponent)obj;
					if (settingsComponent == null)
					{
						item_VtuberChallenge_Privilege2 = this;
						num = 11;
					}
					else
					{
						item_VtuberChallenge_Privilege2 = this;
						num = 1;
					}
					break;
				case 9:
					{
						item_VtuberChallenge_Privilege._savedMainVolume = savedMainVolume;
						((VGameAudioManager)(VGameAudioManager.Instance)).SetRtpc((VolumeType)(1), (1913848805));
						Log.LogInfo((string)("[VtuberChallenge][WebViewAudio] MuteGameAudio savedMainVolume={0} -> set Volume_Main=0"), (_savedMainVolume));
						return;
					}
					IL_01d0:
					savedMainVolume = num2;
					item_VtuberChallenge_Privilege = item_VtuberChallenge_Privilege3;
					num = 9;
					break;
					IL_0162:
					obj = obj2;
					num = 8;
					break;
					IL_01a7:
					num5 = num3;
					item_VtuberChallenge_Privilege8 = item_VtuberChallenge_Privilege5;
					num = 3;
					break;
				}
			}
		}

		private void RestoreGameAudio()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogInfo((string)("[VtuberChallenge][WebViewAudio] RestoreGameAudio skipped: not muted"));
					return;
				default:
					num = (_webViewAudioMuted ? 2 : 0);
					break;
				case 2:
					_webViewAudioMuted = (byte)(0) != 0;
					((VGameAudioManager)(VGameAudioManager.Instance)).SetRtpc((VolumeType)(1), (_savedMainVolume));
					Log.LogInfo((string)("[VtuberChallenge][WebViewAudio] RestoreGameAudio set Volume_Main={0}"), (_savedMainVolume));
					return;
				}
			}
		}

		private static string AppendAreaId(string url)
		{
			int num = 6;
			object obj4 = default;
			int num3 = default;
			object obj6 = default;
			object obj7 = default;
			int num4 = default;
			object obj9 = default;
			string text = default;
			object obj10 = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				object obj3;
				string text2;
				object obj5;
				int num5;
				string text3;
				switch (num)
				{
				case 10:
					obj3 = obj4;
					text2 = string.Empty;
					goto IL_0220;
				case 13:
					num3 = 5000;
					goto IL_01c6;
				case 5:
					num3 = ExprUtility.Xor((1547091891), (1547086019));
					goto IL_01c6;
				case 7:
					num = ((GameOptions.VGameEnv == (GameEnvironment)ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 14);
					break;
				case 14:
					num = ((GameOptions.VGameEnv == (GameEnvironment)3) ? 13 : 3);
					break;
				case 12:
					obj5 = obj6;
					num5 = 63;
					goto IL_024c;
				case 3:
					num3 = Item_VtuberChallenge_Privilege.GetTestAreaId();
					goto IL_01c6;
				case 4:
				{
					object obj11 = obj7;
					if (num4 < 0)
					{
						obj4 = obj11;
						num = 10;
					}
					else
					{
						obj4 = obj11;
						num = 9;
					}
					break;
				}
				case 2:
				{
					object obj8 = obj9;
					text = (string)obj10;
					if (((string)obj8).IndexOf((char)ExprUtility.Add((575908696), (-575908633))) < ExprUtility.Multiply((-1691519837), (0)))
					{
						obj6 = obj8;
						num = 12;
					}
					else
					{
						obj6 = obj8;
						num = 8;
					}
					break;
				}
				case 11:
					num4 = url.IndexOf((char)(35));
					if (num4 < ExprUtility.Multiply((-1691519837), (0)))
					{
						text3 = url;
						goto IL_01f6;
					}
					num = 0;
					break;
				case 0:
					text3 = url.Substring(ExprUtility.Multiply((-1691519837), (0)), num4);
					goto IL_01f6;
				case 8:
					obj5 = obj6;
					num5 = 38;
					goto IL_024c;
				default:
					if (!string.IsNullOrEmpty(url))
					{
						num = 7;
						break;
					}
					return url;
				case 9:
					obj3 = obj4;
					text2 = url.Substring(num4);
					goto IL_0220;
				case 1:
					{
						object obj = obj2;
						char c = (char)num2;
						return ZString.Concat((string)(obj), (char)((c)), (string)("areaid="), (num3), (string)(text));
					}
					IL_024c:
					num2 = num5;
					obj2 = obj5;
					num = 1;
					break;
					IL_01f6:
					obj7 = text3;
					num = 4;
					break;
					IL_01c6:
					num = 11;
					break;
					IL_0220:
					obj10 = text2;
					obj9 = obj3;
					num = 2;
					break;
				}
			}
		}

		private static int GetTestAreaId()
		{
			int num = 21;
			int num2 = default;
			int num6 = default;
			List<CServerInfo> list = default;
			object obj2 = default;
			int num4 = default;
			Scene scene = default;
			NetworkComponent networkComponent = default;
			List<ZoneInfo> list2 = default;
			TbServerInfo tbServerInfo2 = default;
			CServerInfo cServerInfo2 = default;
			object obj6 = default;
			int num5 = default;
			object obj = default;
			while (true)
			{
				object obj4;
				object obj3;
				int num3;
				object obj5;
				switch (num)
				{
				case 10:
					num2 = 0;
					goto IL_0078;
				case 1:
					num6 = 0;
					goto IL_022d;
				case 15:
					list = (List<CServerInfo>)obj2;
					num = ((num4 > 0 && list != null) ? 1 : 14);
					break;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 18;
					}
					else
					{
						scene = clientScene;
						num = 11;
					}
					break;
				}
				case 8:
					num = ((num6 >= list.Count) ? 3 : 17);
					break;
				case 11:
					obj4 = ((Entity)(scene)).GetComponent<NetworkComponent>();
					goto IL_02d1;
				case 4:
					obj3 = null;
					goto IL_0309;
				case 5:
					num3 = ((NetworkComponent)(networkComponent)).GetCurrentZoneId();
					goto IL_02df;
				case 14:
					return ExprUtility.Multiply((-1691519837), (0));
				case 6:
					if (num2 < list2.Count)
					{
						num = 12;
						break;
					}
					goto IL_0102;
				case 19:
					return ((CServerInfo)(list[num6])).ZoneAreaID;
				case 12:
					if (list2[num2] != null)
					{
						num = 22;
						break;
					}
					goto IL_010e;
				case 9:
					num6 += 1;
					goto IL_022d;
				case 16:
					obj3 = ((TbServerInfo)(tbServerInfo2)).DataList;
					goto IL_0309;
				case 20:
					obj5 = ((CServerInfo)(cServerInfo2)).ZoneList;
					goto IL_0333;
				case 18:
					obj4 = null;
					goto IL_02d1;
				case 17:
				{
					CServerInfo cServerInfo = list[num6];
					if (cServerInfo == null)
					{
						cServerInfo2 = cServerInfo;
						num = 0;
					}
					else
					{
						cServerInfo2 = cServerInfo;
						num = 20;
					}
					break;
				}
				case 22:
					if (((ZoneInfo)(list2[num2])).ZoneID == num4)
					{
						num = 19;
						break;
					}
					goto IL_010e;
				case 7:
					list2 = (List<ZoneInfo>)obj6;
					if (list2 != null)
					{
						num = 10;
						break;
					}
					goto IL_0102;
				case 13:
				{
					num4 = num5;
					TbServerInfo tbServerInfo = ((Tables)(CfgManager.tables)).TbServerInfo;
					if (tbServerInfo == null)
					{
						tbServerInfo2 = tbServerInfo;
						num = 4;
					}
					else
					{
						tbServerInfo2 = tbServerInfo;
						num = 16;
					}
					break;
				}
				case 0:
					obj5 = null;
					goto IL_0333;
				case 23:
					networkComponent = (NetworkComponent)obj;
					if (networkComponent != null)
					{
						num = 5;
						break;
					}
					num3 = -1;
					goto IL_02df;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0078;
				case 3:
					{
						return 0;
					}
					IL_0309:
					obj2 = obj3;
					num = 15;
					break;
					IL_02d1:
					obj = obj4;
					num = 23;
					break;
					IL_0078:
					num = 6;
					break;
					IL_022d:
					num = 8;
					break;
					IL_0333:
					obj6 = obj5;
					num = 7;
					break;
					IL_010e:
					num = 2;
					break;
					IL_0102:
					num = 9;
					break;
					IL_02df:
					num5 = num3;
					num = 13;
					break;
				}
			}
		}
	}
}
