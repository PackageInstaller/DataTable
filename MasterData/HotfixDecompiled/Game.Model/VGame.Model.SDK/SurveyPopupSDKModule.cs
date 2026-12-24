namespace VGame.Model.SDK
{
	public class SurveyPopupSDKModule : SDKModuleBase
	{
		public override string ModuleName => "SurveyPopup";

		public override void Initialize(Scene scene)
		{
			((SDKModuleBase)(this)).Initialize((Scene)(scene));
			SurveyPopupView.EnableLog();
		}

		public override void Dispose()
		{
			((SDKModuleBase)(this)).Dispose();
		}

		public void OpenSurveyPopup(int id)
		{
			int num = 2;
			string text = default;
			CSurvey cSurvey = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					string text2 = ZString.Format((string)("openid={0}"), (string)(((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId));
					SurveyPopupView.Open((string)(text), (string)(text2));
					return;
				}
				case 3:
					text = ((CSurvey)(cSurvey)).SurveyId;
					num = ((!string.IsNullOrEmpty(((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId)) ? 0 : 1);
					continue;
				case 1:
					Log.LogError((string)("Can not Open SurveyPopupView,beacuse openid is null"));
					return;
				}
				cSurvey = ((TbSurvey)(((Tables)(CfgManager.tables)).TbSurvey)).GetOrDefault((id));
				if (cSurvey == null)
				{
					return;
				}
				num = 3;
			}
		}

		public void OpenQuestionnairePopup(int questionnaireId, string surveyUrl)
		{
			string text2 = default;
						goto __obf_state_1231_default;
			__obf_state_1231_4:
				text2 = SurveyPopupSDKModule.ExtractSurveyIdFromUrl((string)(surveyUrl));
				if (string.IsNullOrEmpty(text2))
				{
					goto __obf_state_1231_3;
				}
				goto IL_00a7;
			__obf_state_1231_3:
				text2 = questionnaireId.ToString();
				Log.LogWarning((string)("Questionnaire surveyId fallback to questionnaireId={0}, surveyUrl={1}"), (questionnaireId), (string)(surveyUrl));
				goto IL_00a7;
			__obf_state_1231_5:
				if (string.IsNullOrEmpty(((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId))
				{
					goto IL_0081;
				}
				goto __obf_state_1231_4;
			__obf_state_1231_2:
				Log.LogError((string)("Can not Open QuestionnairePopup, questionnaireId is invalid"));
				return;
			__obf_state_1231_default:
				if (questionnaireId <= 0)
				{
					goto __obf_state_1231_2;
				}
				if (NetworkComponent.AccountInfo != null)
				{
					goto __obf_state_1231_5;
				}
				goto IL_0081;
			__obf_state_1231_1:
				Log.LogError((string)("Can not Open SurveyPopupView,beacuse openid is null"));
				return;
			__obf_state_1231_0:
				{
					string text = ((SurveyPopupSDKModule)(this)).BuildQuestionnaireUrlParams((questionnaireId));
					Log.LogInfo((string)(ZString.Format((string)("[Survey] Open questionnaire surveyId={0} params={1}"), (string)(text2), (string)(text))));
					SurveyPopupView.Open((string)(text2), (string)(text));
					return;
				}
			IL_00a7:
				goto __obf_state_1231_0;
			IL_0081:
				goto __obf_state_1231_1;


		}

		private unsafe void OpenQuestionnaireByWebView(string surveyId, string surveyUrl, string urlParams)
		{
			int num = 2;
			Uri uri = default;
			WebViewSDKModule webViewSDKModule = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Uri)(uri)).Scheme != Uri.UriSchemeHttps)
					{
						num = 4;
						break;
					}
					goto IL_00a9;
				case 4:
					if (((Uri)(uri)).Scheme != Uri.UriSchemeHttp)
					{
						goto IL_0049;
					}
					goto IL_00a9;
				case 0:
					Log.LogError((string)("[Survey] WebViewSDKModule 未找到，PC 端无法打开问卷"));
					return;
				case 1:
					if (Uri.TryCreate((string)(surveyUrl), (UriKind)(1), out *(Uri*)((UIntPtr)(&uri))))
					{
						num = 5;
						break;
					}
					goto IL_0049;
				case 3:
					Log.LogError((string)("[Survey] 问卷链接非法，PC 端无法打开问卷 surveyUrl={0}"), (string)(surveyUrl));
					return;
				default:
					webViewSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<WebViewSDKModule>();
					num = ((webViewSDKModule == null) ? 0 : 1);
					break;
				case 6:
					{
						string text = SurveyPopupSDKModule.BuildQuestionnaireFullUrl((Uri)(uri), (string)(surveyId), (string)(urlParams));
						Log.LogInfo((string)(ZString.Format((string)("[Survey] Open questionnaire by WebView url={0}"), (string)(text))));
						((WebViewSDKModule)(webViewSDKModule)).OpenEmbeddedUrl((string)(text), (MSDKWebViewOrientation)(3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0049:
					num = 3;
					break;
					IL_00a9:
					num = 6;
					break;
				}
			}
		}

		private static string BuildQuestionnaireFullUrl(Uri surveyUri, string surveyId, string urlParams)
		{
			UriBuilder uriBuilder = new UriBuilder(surveyUri);
			((UriBuilder)(uriBuilder)).Query = (string)(ZString.Concat((string)("sid="), (string)(surveyId)));
			((UriBuilder)(uriBuilder)).Fragment = (string)(string.Empty);
			return ZString.Concat((string)(((Uri)(((UriBuilder)(uriBuilder)).Uri)).AbsoluteUri), (string)("&"), (string)(urlParams));
		}

		private static string ExtractSurveyIdFromUrl(string url)
		{
			int num = 4;
			int num4 = default;
			string[] array = default;
			string text = default;
			int num3 = default;
			int num5 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(url))
					{
						return string.Empty;
					}
					num = 1;
					continue;
				case 3:
					if (num4 < array.Length)
					{
						num = 5;
						continue;
					}
					return string.Empty;
				case 0:
					if (string.Equals(text.Substring(0, num3).Trim(), "sid", (StringComparison)5))
					{
						num = 6;
						continue;
					}
					goto IL_0046;
				case 10:
					num4 += 1;
					goto IL_0092;
				case 2:
					text2 = url.Substring(num5 + (1));
					break;
				case 6:
					return text.Substring(num3 + (1)).Trim();
				case 8:
					url = url.Substring(0, num2);
					goto IL_009e;
				case 5:
					text = array[num4];
					num3 = text.IndexOf((char)(61));
					if (num3 > 0)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 7:
					num5 = url.IndexOf((char)(63));
					if (num5 < 0)
					{
						text2 = url;
						break;
					}
					num = 2;
					continue;
				case 9:
					array = ((string)obj).Split((char)38, (StringSplitOptions)(0));
					num4 = 0;
					goto IL_0092;
				case 1:
					{
						num2 = url.IndexOf((char)(35));
						if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 8;
							continue;
						}
						goto IL_009e;
					}
					IL_0046:
					num = 10;
					continue;
					IL_009e:
					num = 7;
					continue;
					IL_0092:
					num = 3;
					continue;
				}
				obj = text2;
				num = 9;
			}
		}

		private string BuildQuestionnaireUrlParams(int questionnaireId)
		{
			int num = 10;
			NetTransportComponent netTransportComponent = default;
			Scene scene2 = default;
			Scene scene3 = default;
			ulong num4 = default;
			int num2 = default;
			Scene scene6 = default;
			Scene scene4 = default;
			object obj5 = default;
			int num3 = default;
			int num5 = default;
			PlayerComponent playerComponent = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				int num6;
				object obj2;
				string text2;
				switch (num)
				{
				case 15:
					obj3 = null;
					goto IL_02ff;
				case 0:
					if (((NetTransportComponent)(netTransportComponent)).ZoneId > 0)
					{
						num = 21;
						break;
					}
					goto IL_0161;
				case 3:
				{
					Scene scene7 = ((Entity)(scene2)).Root();
					if (scene7 == null)
					{
						scene3 = scene7;
						num = 8;
					}
					else
					{
						scene3 = scene7;
						num = 7;
					}
					break;
				}
				case 18:
					num6 = (int)NetworkComponent.EPConfig.Platform;
					goto IL_030d;
				case 4:
				{
					num4 = (ulong)(0);
					Scene scene = ((SDKModuleBase)(this))._Scene;
					if (scene == null)
					{
						scene2 = scene;
						num = 15;
					}
					else
					{
						scene2 = scene;
						num = 3;
					}
					break;
				}
				default:
				{
					num2 = 0;
					Scene scene8 = ((SDKModuleBase)(this))._Scene;
					if (scene8 == null)
					{
						scene6 = scene8;
						num = 16;
					}
					else
					{
						scene6 = scene8;
						num = 12;
					}
					break;
				}
				case 12:
				{
					Scene scene5 = ((Entity)(scene6)).Root();
					if (scene5 == null)
					{
						scene4 = scene5;
						num = 20;
					}
					else
					{
						scene4 = scene5;
						num = 13;
					}
					break;
				}
				case 19:
					if (((MSDKLoginRet)(NetworkComponent.AccountInfo)).ChannelId <= 0)
					{
						goto IL_01bb;
					}
					num = 17;
					break;
				case 20:
					obj2 = null;
					goto IL_02b9;
				case 13:
					obj2 = ((Entity)(scene4)).GetComponent<NetTransportComponent>();
					goto IL_02b9;
				case 17:
					num6 = ((MSDKLoginRet)(NetworkComponent.AccountInfo)).ChannelId;
					goto IL_030d;
				case 6:
					netTransportComponent = (NetTransportComponent)obj5;
					if (netTransportComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_0161;
				case 14:
					if (((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId == null)
					{
						goto IL_0119;
					}
					num = 1;
					break;
				case 1:
					text2 = ((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId;
					goto IL_031b;
				case 7:
					obj3 = ((Entity)(scene3)).GetComponent<PlayerComponent>();
					goto IL_02ff;
				case 9:
					num3 = num5;
					if (NetworkComponent.AccountInfo != null)
					{
						num = 14;
						break;
					}
					goto IL_0119;
				case 21:
					num2 = ((NetTransportComponent)(netTransportComponent)).ZoneId;
					goto IL_0161;
				case 5:
					num4 = ((PlayerComponent)(playerComponent)).GID;
					goto IL_013a;
				case 11:
					playerComponent = (PlayerComponent)obj4;
					if (playerComponent != null)
					{
						num = 5;
						break;
					}
					goto IL_013a;
				case 8:
					obj3 = null;
					goto IL_02ff;
				case 16:
					obj2 = null;
					goto IL_02b9;
				case 2:
					{
						string text = (string)obj;
						return ZString.Format((string)("openid={0}&AreaId={1}&PlatId={2}&Partition={3}&RoleId={4}&QuestionnaireNotice=effective&QuestionnaireId={5}"), (string)(Uri.EscapeDataString((string)(text))), (num2), (num3), (num2), (num4), (questionnaireId));
					}
					IL_0161:
					num = 4;
					break;
					IL_013a:
					if (NetworkComponent.AccountInfo != null)
					{
						num = 19;
						break;
					}
					goto IL_01bb;
					IL_0119:
					text2 = string.Empty;
					goto IL_031b;
					IL_031b:
					obj = text2;
					num = 2;
					break;
					IL_02ff:
					obj4 = obj3;
					num = 11;
					break;
					IL_02b9:
					obj5 = obj2;
					num = 6;
					break;
					IL_01bb:
					num = 18;
					break;
					IL_030d:
					num5 = num6;
					num = 9;
					break;
				}
			}
		}

		public void CloseSurveyPopup()
		{
			SurveyPopupView.Close();
		}
	}
}
