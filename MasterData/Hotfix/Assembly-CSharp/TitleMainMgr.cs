using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using Framework.State;
using GameLogic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.GameStates;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;
using UnityEngine.Device;

public class TitleMainMgr : MonoBehaviour
{
	private enum LoginStep
	{
		RequestDirServer,
		ChooseGameServer,
		CheckAppVersion,
		CheckBundleUpdate,
		ShowNotice,
		LoginSDKServer,
		ShaderWarm,
		LoginGameServer,
		LoginEnd,
		EnterGame
	}

	public float worldALastTime = 1f;

	public float worldBLastTime = 1f;

	private WorldMode _nextMode = WorldMode.WorldB;

	private Coroutine _startTask;

	private LoginStep _currentStep;

	private ProtoData_ServerStatus _currentSS;

	private List<ProtoData_ServerStatus> _listSS;

	public static bool SdkRelogin;

	public static string longConnectIp;

	public static int longConnectPort;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__LoginOutSdk>(Callback_LoginOutSdk);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__LoginGame>(Callback_LoginGame);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__LoginEnd>(Callback_LoginEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__EnterGame>(Callback_EnterGame);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__beginSdkLogin>(sig_Login__beginSdkLogin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__initOver>(Callback_ScenarioInitOver);
		Singleton<SignalManager>.Get().Subscribe<Signal_ShaderWarmComplete>(sig_ShaderWarmComplete);
		MonoSingleton<WorldTargetInput>.Set(gameObject.AddComponent<WorldTargetInput>());
		if (MonoSingleton<UIMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().EnableSceneCamera(enabled: false);
		}
		_listSS = new List<ProtoData_ServerStatus>();
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__LoginOutSdk>(Callback_LoginOutSdk);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__LoginGame>(Callback_LoginGame);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__LoginEnd>(Callback_LoginEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__EnterGame>(Callback_EnterGame);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__beginSdkLogin>(sig_Login__beginSdkLogin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__initOver>(Callback_ScenarioInitOver);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ShaderWarmComplete>(sig_ShaderWarmComplete);
		if (_startTask != null)
		{
			GameMain.StopTask(_startTask);
			_startTask = null;
		}
		MonoSingleton<WwiseAudioMgr>.Get()?.StopBGM();
		_listSS.Clear();
		_listSS = null;
		_currentSS = null;
	}

	private void ToggleMode()
	{
		Singleton<SignalManager>.Get().Find<Signal_World__ModeChangeRequest>()?.Invoke(_nextMode, WorldChangeMode.Scene, immediate: false);
		if (_nextMode == WorldMode.WorldA)
		{
			_nextMode = WorldMode.WorldB;
			Invoke("ToggleMode", worldALastTime);
		}
		else
		{
			_nextMode = WorldMode.WorldA;
			Invoke("ToggleMode", worldBLastTime);
		}
	}

	private void StopToggle()
	{
		if (IsInvoking("ToggleMode"))
		{
			CancelInvoke("ToggleMode");
			if (_nextMode == WorldMode.WorldA)
			{
				Singleton<SignalManager>.Get().Find<Signal_World__ModeChangeRequest>()?.Invoke(_nextMode, WorldChangeMode.Scene, immediate: false);
			}
		}
	}

	private void StartLogin(LoginStep step)
	{
		_currentStep = step;
		if (_startTask != null)
		{
			GameMain.StopTask(_startTask);
		}
		_startTask = GameMain.RunTask(Task_StartLogin());
	}

	private void RequestServerInfo(Action<bool> action)
	{
		if (!MonoSingleton<ChannelSDKBridge>.Valid())
		{
			Debug.LogError("no ChannelSDKBridge");
			return;
		}
		string text = "android";
		string version = Application.version;
		string url = Proto_GetServerStatus.GetUrl(Application.identifier, version, UnityEngine.Device.SystemInfo.deviceUniqueIdentifier, MonoSingleton<ChannelSDKBridge>.Get().GetChannelType(), MonoSingleton<ChannelSDKBridge>.Get().GetParentChannelType(), text);
		Singleton<GameOnlineManager>.Get().DirRequest(url, (Proto_GetServerStatus proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.ServerList.Length != 0)
			{
				string empty = string.Empty;
				_listSS.Clear();
				for (int i = 0; i < proto.ServerList.Length; i++)
				{
					_listSS.Add(proto.ServerList[i]);
					if (proto.ServerList[i] != null && empty == proto.ServerList[i].gs_http)
					{
						_currentSS = proto.ServerList[i];
					}
				}
				if (_currentSS == null)
				{
					_currentSS = proto.ServerList[0];
				}
				if (_currentSS != null)
				{
					Singleton<LocalizationManager>.Get().Init(_currentSS.region);
					SSReport.New_dir(_currentSS.server_name);
					SSReport.ServerName = _currentSS.server_name;
					_currentSS.target_url_client_real = _currentSS.target_url;
					MonoSingleton<VGMain>.Get().SetCdnFromServer(_currentSS.cdn);
					FlushServerData(_currentSS);
					try
					{
						if (!_currentSS.control.IsNullOrEmpty())
						{
							VGMain.SCI = new VGMain.ServerControlInfo();
							JsonUtility.FromJsonOverwrite(_currentSS.control, VGMain.SCI);
							if (VGMain.SCI != null && VGMain.SCI.pluginControl != null && VGMain.SCI.pluginControl.Length != 0)
							{
								for (int j = 0; j < VGMain.SCI.pluginControl.Length; j++)
								{
									if (VGMain.SCI.pluginControl[j] != null)
									{
										if (VGMain.SCI.pluginControl[j] == "CS_0")
										{
											PlayerPrefs.SetInt(SDKBridge.NAME_CRASH_SIGHT_ENABLED, 0);
										}
										else if (VGMain.SCI.pluginControl[j] == "CS_1")
										{
											PlayerPrefs.SetInt(SDKBridge.NAME_CRASH_SIGHT_ENABLED, 1);
										}
									}
								}
							}
						}
					}
					catch (Exception)
					{
					}
				}
				else
				{
					SSReport.New_dir("NA");
				}
				if (!SdkRelogin && MonoSingleton<ChannelSDKBridge>.Valid())
				{
					ChannelSDKBridge channelSDKBridge = MonoSingleton<ChannelSDKBridge>.Get();
					channelSDKBridge.init();
					channelSDKBridge.Singular_Init();
					channelSDKBridge.Tp2SdkInitEx();
					if (proto.DATA != null)
					{
						channelSDKBridge.InitCrash(proto.DATA.logLevel);
					}
				}
				if (_currentSS != null && proto.DATA != null)
				{
					if (!proto.DATA.downloadUrl.IsNullOrEmpty())
					{
						_currentSS.target_url_client_real = proto.DATA.downloadUrl;
					}
					if (!proto.DATA.callbackUrl.IsNullOrEmpty())
					{
						PayManager.QuickSdkCallbackUrl = proto.DATA.callbackUrl;
					}
				}
				action?.Invoke(obj: true);
			}
			else
			{
				Debug.LogError("Request error!");
				action?.Invoke(obj: false);
				if (!SdkRelogin && MonoSingleton<ChannelSDKBridge>.Valid())
				{
					MonoSingleton<ChannelSDKBridge>.Get().InitCrash(0);
				}
			}
		});
	}

	private void OpenAgreementUrl(string url, string title, Action<bool> close)
	{
	}

	private void OpenNoticeUrl(string url, string title, Action close)
	{
	}

	private void CheckAgreement(string url, long updatedAt, Action<bool> action)
	{
		List<LUGN> list = Singleton<PlayerDataCacheManager>.Get().Load<LUGN>();
		LUGN dataLUGN = ((list.Count == 0) ? new LUGN() : list.get_Item(0));
		if (updatedAt != dataLUGN.agreement_updated_at && !string.IsNullOrEmpty(url))
		{
			OpenAgreementUrl(url, Localization.Get("UI_Announce__title5"), (bool agree) =>
			{
				if (agree)
				{
					dataLUGN.agreement_updated_at = updatedAt;
					Singleton<PlayerDataCacheManager>.Get().Save(dataLUGN);
				}
				action?.Invoke(agree);
			});
		}
		else
		{
			action?.Invoke(obj: true);
		}
	}

	private void CheckGlobalNotice(string url, int showType, long updatedAt, Action action)
	{
		List<LUGN> list = Singleton<PlayerDataCacheManager>.Get().Load<LUGN>();
		LUGN dataLUGN = ((list.Count == 0) ? new LUGN() : list.get_Item(0));
		if ((showType == 1 || updatedAt != dataLUGN.notice_updated_at) && !string.IsNullOrEmpty(url))
		{
			GameTimer.Create("TitleMainMgr", 0.5f, null, () =>
			{
				OpenNoticeUrl(url, Localization.Get("UI_Announce__title2"), () =>
				{
					dataLUGN.notice_updated_at = updatedAt;
					Singleton<PlayerDataCacheManager>.Get().Save(dataLUGN);
					action?.Invoke();
				});
			});
		}
		else
		{
			action?.Invoke();
		}
	}

	private IEnumerator Task_StartLogin()
	{
		Singleton<GameOnlineManager>.Get().Reset();
		if (_currentStep == LoginStep.RequestDirServer)
		{
			SSReport.New_step(LoginStep.RequestDirServer.ToString());
			RequestServerInfo((bool value) =>
			{
				if (value)
				{
					if (_currentStep == LoginStep.RequestDirServer)
					{
						_currentStep = LoginStep.CheckAppVersion;
					}
				}
				else
				{
					CommonUI.ShowCommonTips(Localization.Get(Name_FloatText.LoginError1), string.Empty, () =>
					{
						StartLogin(LoginStep.RequestDirServer);
					}, () =>
					{
						GLMisc.QuitGame();
					});
				}
			});
			yield return new WaitUntil(() => _currentStep == LoginStep.CheckAppVersion);
		}
		EnvInfo envInfo = MonoSingleton<VGMain>.Get().Env;
		bool isTestEnv = MonoSingleton<VGMain>.Get().IsTestEnv;
		if (_currentStep == LoginStep.CheckAppVersion)
		{
			SSReport.New_step(LoginStep.CheckAppVersion.ToString());
			if (isTestEnv || string.IsNullOrEmpty(_currentSS.target_version) || string.IsNullOrEmpty(_currentSS.target_url_client_real))
			{
				_currentStep = LoginStep.CheckBundleUpdate;
			}
			else
			{
				int num = 0;
				int num2 = 0;
				if (!Version.TryParse(_currentSS.target_version, out var result))
				{
					result = new Version(0, 0, 0, 0);
				}
				else
				{
					num = result.Revision;
					result = new Version(result.Major, result.Minor, result.Build);
				}
				if (!Version.TryParse(Application.version, out var result2))
				{
					result2 = new Version(0, 0, 0, 0);
				}
				else
				{
					num2 = result2.Revision;
					result2 = new Version(result2.Major, result2.Minor, result2.Build);
				}
				if (result > result2)
				{
					CommonUI.ShowConfirmTips(Localization.Get("Code_Tip_ForceUpdateNewVersion"), string.Empty, () =>
					{
						ChannelSDKBridge.OpenURL(_currentSS.target_url_client_real);
						GLMisc.QuitGame();
					});
					yield return new WaitUntil(() => _currentStep == LoginStep.CheckBundleUpdate);
				}
				else if (!GLMisc.CheckTagNotValid($"{LoginStep.CheckAppVersion}:{_currentSS.target_version}") && result == result2 && num > num2)
				{
					CommonUI.ShowCommonTips(Localization.Get("Code_Tip_UpdateNewVersion"), string.Empty, () =>
					{
						ChannelSDKBridge.OpenURL(_currentSS.target_url_client_real);
						GLMisc.QuitGame();
					}, () =>
					{
						GLMisc.SetTagNotValid($"{LoginStep.CheckAppVersion}:{_currentSS.target_version}");
						_currentStep = LoginStep.CheckBundleUpdate;
					}, clickSpace: false, Localization.Get("Code_Tip_UpdateNewVersion_Confirm"), Localization.Get("Code_Tip_UpdateNewVersion_Cancel"));
					yield return new WaitUntil(() => _currentStep == LoginStep.CheckBundleUpdate);
				}
				else
				{
					_currentStep = LoginStep.CheckBundleUpdate;
				}
			}
		}
		if (_currentStep == LoginStep.CheckBundleUpdate)
		{
			SSReport.New_step(LoginStep.CheckBundleUpdate.ToString(), Singleton<AssetsManager>.Get().GetBundleVersion());
			string resUri = "";
			if (isTestEnv && envInfo.cdnDomain.IndexOf("@") >= 0)
			{
				resUri = envInfo.cdnDomain.Replace("@", "");
			}
			else
			{
				string text = MonoSingleton<VGMain>.Get().ResUri;
				if (string.IsNullOrEmpty(text))
				{
					string bundleVersion = Singleton<AssetsManager>.Get().GetBundleVersion();
					text = "bundle/Vgame-R/Android/Android-" + bundleVersion;
				}
				resUri = MonoSingleton<VGMain>.Get().CdnDomain + "/" + text;
			}
			yield return GameMain.RunTask(Singleton<AssetsManager>.Get().DownloadRemoteBundleInfo(resUri, (ResBundleInfo remoteBundle) =>
			{
				if (remoteBundle == null)
				{
					Debug.LogError("DownloadRemoteBundleInfo faile:" + resUri);
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Download });
					CommonUI.ShowCommonTips(Localization.Get("Code_System_Tips__Content02"), string.Empty, () =>
					{
						StartLogin(LoginStep.RequestDirServer);
					}, () =>
					{
						GLMisc.QuitGame();
					});
				}
				else
				{
					MonoSingleton<WwiseAudioMgr>.Get().ResetAllLanguageState(remoteBundle);
					long length = Singleton<AssetsManager>.Get().GetDownloadBundleLength(remoteBundle);
					if (length > 0)
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Download });
						string title = Localization.Get("Code_System_Tips__Title01");
						string empty = string.Empty;
						string arg = ((double)length / 1048576.0).ToString("f2");
						empty = ((!MonoSingleton<VGMain>.Get().IsWifi) ? string.Format(Localization.Get("Code_System_Tips__Content13"), remoteBundle.version, arg) : string.Format(Localization.Get("Code_System_Tips__Content12"), remoteBundle.version, arg));
						CommonUI.ShowCommonTips(empty, title, () =>
						{
							float beginTime = Time.realtimeSinceStartup;
							GameMain.RunTask(Singleton<AssetsManager>.Get().DownloadBundle(remoteBundle, (CheckBundleResult downloaded) =>
							{
								switch (downloaded)
								{
								case CheckBundleResult.StartDownload:
									SSReport.BundleDownloadBegin((int)(length / 1000), Singleton<AssetsManager>.Get().GetBundleVersion(), remoteBundle.version);
									Singleton<SignalManager>.Get().Find<Signal_AssetBundleDownloadStart>()?.Invoke();
									break;
								case CheckBundleResult.Downloaded:
									SSReport.BundleDownloadEnd((int)(Time.realtimeSinceStartup - beginTime));
									Singleton<SignalManager>.Get().Find<Signal_AssetBundleDownloadComplete>()?.Invoke();
									if (Singleton<AssetsManager>.Get().NeedRestartGame)
									{
										CommonUI.ShowConfirmTips(Localization.Get("Code_System_Tips__Content17"), title, () =>
										{
											GLMisc.QuitGame();
										}, clickSpace: false);
									}
									else
									{
										Singleton<DataHub>.Get().ReloadAll();
										MonoSingleton<VGMain>.Get().RefreshAssets();
										MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Download });
										if (_currentStep == LoginStep.CheckBundleUpdate)
										{
											MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Login });
											_currentStep = LoginStep.ShowNotice;
										}
										else
										{
											MonoSingleton<VGMain>.Get()?.Restart();
										}
									}
									break;
								}
							}));
						}, () =>
						{
							GLMisc.QuitGame();
						}, clickSpace: false);
					}
					else
					{
						MonoSingleton<WwiseAudioMgr>.Get().CallBack_DownloadComplete();
						_currentStep = LoginStep.ShowNotice;
					}
				}
			}));
			yield return new WaitUntil(() => _currentStep == LoginStep.ShowNotice);
		}
		if (_currentStep == LoginStep.ShowNotice)
		{
			SSReport.New_step(LoginStep.ShowNotice.ToString());
			Singleton<NoticeManager>.Get().RequestData((ProtoData_NoticeData noticeData) =>
			{
				if (_currentStep == LoginStep.ShowNotice)
				{
					if (noticeData == null || noticeData.items == null || noticeData.items.Length == 0)
					{
						_currentStep = LoginStep.ShaderWarm;
					}
					else
					{
						CommonUI.ShowBriefNotice(noticeData.items[0].context, () =>
						{
							if (Singleton<NoticeManager>.Get().CanEnter)
							{
								_currentStep = LoginStep.ShaderWarm;
							}
							else
							{
								GLMisc.QuitGame();
							}
						});
					}
				}
			});
			yield return new WaitUntil(() => _currentStep == LoginStep.ShaderWarm);
		}
		if (_currentStep == LoginStep.ShaderWarm)
		{
			SSReport.New_step(LoginStep.ShaderWarm.ToString());
			GameMain.RunTask(Singleton<AssetsManager>.Get().ShaderWarmup());
			yield return new WaitUntil(() => _currentStep == LoginStep.LoginSDKServer);
		}
		if (_currentStep == LoginStep.LoginSDKServer)
		{
			SSReport.New_step(LoginStep.LoginSDKServer.ToString());
			if (SdkRelogin)
			{
				SdkRelogin = false;
				MonoSingleton<ChannelSDKBridge>.Get().logout();
			}
			sdkLogin();
			yield return new WaitUntil(() => _currentStep == LoginStep.ChooseGameServer);
		}
		if (_currentStep == LoginStep.ChooseGameServer)
		{
			SSReport.New_step(LoginStep.ChooseGameServer.ToString());
			Singleton<SignalManager>.Get().Find<Signal_Login__SetCurrentServer>()?.Invoke(_listSS, _currentSS);
			yield return new WaitUntil(() => _currentStep == LoginStep.LoginGameServer);
		}
		if (_currentStep == LoginStep.LoginGameServer)
		{
			SSReport.New_step(LoginStep.LoginGameServer.ToString());
			yield return GameMain.RunTask(requestDeviceToken((string token) =>
			{
				MonoSingleton<VGMain>.Get().PushToken = (string.IsNullOrEmpty(token) ? "NA" : token);
			}));
			LoginProcess.Start(VGMain.AccountInfoGlobal, MonoSingleton<VGMain>.Get().LocalSI.server_id);
			yield return new WaitUntil(() => _currentStep == LoginStep.LoginEnd);
		}
		if (_currentStep == LoginStep.LoginEnd)
		{
			SSReport.New_step(LoginStep.LoginEnd.ToString());
			MonoSingleton<UIAtlasMgr>.Get().Init();
			Singleton<ScenarioManager>.Get().Init();
		}
	}

	private IEnumerator requestDeviceToken(Action<string> token)
	{
		token?.Invoke(string.Empty);
		yield break;
	}

	private void FlushServerData(ProtoData_ServerStatus ss)
	{
		if (!ss.gate_addr.IsNullOrEmpty())
		{
			string[] array = ss.gate_addr.Split(':');
			if (array.Length == 2)
			{
				longConnectIp = array[0];
				longConnectPort = array[1].ToInt();
			}
		}
		MonoSingleton<VGMain>.Get().LocalSI.server_id = ss.server_id;
		MonoSingleton<VGMain>.Get().Timezone = ss.timezoneOffset;
		MonoSingleton<VGMain>.Get().IpFromDir = ss.gs_http;
		MonoSingleton<VGMain>.Get().ResVer = ss.res_version_and;
		MonoSingleton<VGMain>.Get().ResUri = ss.res_addr_and;
	}

	private void pcAndIostempLogin()
	{
		Singleton<SignalManager>.Get().Find<Signal_Login__LoginSdkStart>()?.Invoke();
		MonoSingleton<VGMain>.Get().LoginAccountPc((AccountInfo info) =>
		{
			if (_currentStep == LoginStep.LoginSDKServer)
			{
				VGMain.AccountInfoGlobal = info;
				Singleton<SignalManager>.Get().Find<Signal_Login__LoginSdkComplete>()?.Invoke(VGMain.AccountInfoGlobal);
				_currentStep = LoginStep.ChooseGameServer;
			}
		}, (string error) =>
		{
			Debug.LogError("登录失败鸟");
		});
	}

	private void sdkLogin()
	{
		if (string.IsNullOrEmpty(SDKBridge.Login_CHANNEL))
		{
			Singleton<SignalManager>.Get().Find<Signal_Login__LoginSdkStart>()?.Invoke();
			GLMisc.LastLoginInfo lastLoginInfo = GLMisc.LoginInfo_get();
			if (lastLoginInfo != null && !lastLoginInfo.channel.IsNullOrEmpty() && !lastLoginInfo.platformUid.IsNullOrEmpty() && !lastLoginInfo.token.IsNullOrEmpty())
			{
				if (_currentStep == LoginStep.LoginSDKServer)
				{
					VGMain.AccountInfoGlobal = new AccountInfo
					{
						channelId = lastLoginInfo.channel,
						platformUid = lastLoginInfo.platformUid,
						extraParams = lastLoginInfo.token
					};
					Singleton<SignalManager>.Get().Find<Signal_Login__LoginSdkComplete>()?.Invoke(VGMain.AccountInfoGlobal);
					_currentStep = LoginStep.ChooseGameServer;
				}
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Login__SelectSdkChannel>()?.Invoke();
			}
		}
		else
		{
			sig_Login__beginSdkLogin(SDKBridge.Login_CHANNEL);
		}
	}

	private void sig_Login__beginSdkLogin(string in_sdkChannel)
	{
		Singleton<SignalManager>.Get().Find<Signal_Login__LoginSdkStart>()?.Invoke();
		MonoSingleton<VGMain>.Get().LoginAccountSdk((AccountInfo info) =>
		{
			if (_currentStep == LoginStep.LoginSDKServer)
			{
				VGMain.AccountInfoGlobal = info;
				Singleton<SignalManager>.Get().Find<Signal_Login__LoginSdkComplete>()?.Invoke(VGMain.AccountInfoGlobal);
				_currentStep = LoginStep.ChooseGameServer;
			}
		}, (string error) =>
		{
			Debug.LogError("登录失败鸟");
		}, in_sdkChannel);
	}

	private void Callback_LoginOutSdk()
	{
		if (_currentStep >= LoginStep.LoginEnd)
		{
			if (MonoSingleton<VGMain>.Valid())
			{
				MonoSingleton<VGMain>.Get().Restart();
			}
		}
		else
		{
			StartLogin(LoginStep.LoginSDKServer);
		}
	}

	private void Callback_LoginGame(ProtoData_ServerStatus ss)
	{
		if (ss != null)
		{
			_currentSS = ss;
			Singleton<LocalizationManager>.Get().Init(_currentSS.region);
			if (!ss.gate_addr.IsNullOrEmpty())
			{
				string[] array = ss.gate_addr.Split(':');
				if (array.Length == 2)
				{
					longConnectIp = array[0];
					longConnectPort = array[1].ToInt();
				}
			}
			if (_currentStep != LoginStep.ChooseGameServer)
			{
				return;
			}
			LUSI localSI = MonoSingleton<VGMain>.Get().LocalSI;
			localSI.server_id = ss.server_id;
			Singleton<PlayerDataCacheManager>.Get().Save(localSI);
			if (ss.status == 0)
			{
				CommonUI.ShowCommonTips(ss.notice, Localization.Get("UI_Announce__title2"), () =>
				{
					StartLogin(LoginStep.ChooseGameServer);
				}, () =>
				{
					GLMisc.QuitGame();
				}, clickSpace: false, Localization.Get("Prefab_AutoExportText228"), Localization.Get("Prefab_AutoExportText296"));
				return;
			}
			MonoSingleton<VGMain>.Get().IpFromDir = ss.gs_http;
			MonoSingleton<VGMain>.Get().ResVer = ss.res_version_and;
			MonoSingleton<VGMain>.Get().ResUri = ss.res_addr_and;
			bool num = ss.show_type == 1 || ss.updated_at != localSI.update_at;
			localSI.update_at = ss.updated_at;
			if (num && !string.IsNullOrEmpty(ss.notice))
			{
				CommonUI.ShowCommonTips(ss.notice, Localization.Get("UI_Announce__title2"), () =>
				{
					_currentStep = LoginStep.LoginGameServer;
				}, () =>
				{
					_currentStep = LoginStep.LoginGameServer;
				});
			}
			else
			{
				_currentStep = LoginStep.LoginGameServer;
			}
		}
		else
		{
			CommonUI.ShowCommonTips(Localization.Get("Code_System_Tips__Content05"), Localization.Get("Code_System_Tips__Title"), () =>
			{
				StartLogin(LoginStep.RequestDirServer);
			}, () =>
			{
				GLMisc.QuitGame();
			});
		}
	}

	private void Callback_LoginEnd()
	{
		if (_currentStep == LoginStep.LoginGameServer)
		{
			_currentStep = LoginStep.LoginEnd;
		}
	}

	private void Callback_EnterGame()
	{
		if (_currentStep == LoginStep.LoginEnd)
		{
			_currentStep = LoginStep.EnterGame;
		}
	}

	private void Callback_WorldLoadEnd(int id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__LoadEndLoadUI>()?.Invoke(id, initParam);
		StartLogin(LoginStep.RequestDirServer);
	}

	private void sig_ShaderWarmComplete()
	{
		_currentStep = LoginStep.LoginSDKServer;
	}

	private void Callback_ScenarioInitOver()
	{
		if (LoginProcess.PlayerStatus != 2)
		{
			Singleton<RegisterManager>.Get().StartRegister(() =>
			{
				LoginProcess.Reset();
				EnterGame();
			});
		}
		else
		{
			LoginProcess.Reset();
			EnterGame();
		}
	}

	private void EnterGame()
	{
		if (MonoSingleton<ChannelSDKBridge>.Valid())
		{
			MonoSingleton<ChannelSDKBridge>.Get().enterGame(Singleton<PlayerManager>.Get().Master.UserID.ToString(), Singleton<PlayerManager>.Get().Master.Name);
		}
		MonoSingleton<ChannelSDKBridge>.Get().CallBack_onEnterGame();
		Singleton<TutorialManager>.Get().CheckStartTutorial();
		int notPassTutorialId = -1;
		List<int> tutorialDungeonId = DataMisc.GetTutorialDungeonId();
		for (int i = 0; i < tutorialDungeonId.Count; i++)
		{
			if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(tutorialDungeonId.get_Item(i)))
			{
				notPassTutorialId = tutorialDungeonId.get_Item(i);
				break;
			}
		}
		if (notPassTutorialId > 0)
		{
			if (notPassTutorialId == tutorialDungeonId.get_Item(0))
			{
				Singleton<RegisterManager>.Get().PlayScenario(() =>
				{
					Singleton<RegisterManager>.Destroy();
					MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(notPassTutorialId, EnumDungeonType.Tutorial);
				});
			}
			else
			{
				Singleton<RegisterManager>.Destroy();
				MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(notPassTutorialId, EnumDungeonType.Tutorial);
			}
			return;
		}
		Singleton<RegisterManager>.Destroy();
		if (!DataMisc.LoadPlayerCity(out var ot_worldId))
		{
			ot_worldId = 1;
		}
		MonoSingleton<WorldSceneMgr>.Get().LoadWorld(ot_worldId);
		Singleton<PlayerManager>.Get().Master.StartStaminiaLoopCheck(0f);
		Singleton<StateManager>.Get().PushState<InGameState>();
		Singleton<SignalManager>.Get().Find<Signal_Input__TargetBindEnable>()?.Invoke(0, enable: false);
	}
}
