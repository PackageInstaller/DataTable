using System;
using System.Collections.Generic;
using Azur;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Modules.AzurSystem;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.VersionCheck;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using MJUnionSDK;
using Protocal.Cs;
using Protocal.ErrCode;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Login;

public class LoginManager
{
	private const string WEGAME_CHANNEL_CODE = "C002";

	private const string WEGAME_SUB_CHANNEL_CODE = "SC020";

	private static bool b_isOpenInterim;

	private static string s_ServerToken = "";

	private static string s_ToSendToken = "";

	private static int m_TimerId = 0;

	private static int m_WaterFailedCount;

	private static int m_TempCheckCount = 5;

	private static string m_WaterCountent;

	private static int m_ExecuteTime = 45;

	private static int m_KcpPreInGameTimeoutTimerId = 0;

	private static float m_KcpPreInGameTimeoutSeconds = 0f;

	private static bool m_KcpPendingReconnectEnterGame = false;

	private static uint m_KcpPendingReconnectNtfSeq = 0u;

	private static readonly List<int> m_KcpLoginLineOrder = new List<int>(4);

	private static int m_KcpLoginLineCursor = 0;

	private const string LOGIN_JOURNEY_MASK_LOG = "登录流程-旅程遮罩";

	private static bool m_JourneyMaskOpen;

	private static bool s_BanNetTipVisible;

	private static bool s_NeedShowSdkLoginPopupAfterMaintainKick;

	private static LoginData m_LoginData;

	private static Dictionary<string, bool> m_pagesDontCloseWhenLogout = new Dictionary<string, bool>
	{
		{ "pageFps", true },
		{ "confirm", true },
		{ "loading", true }
	};

	private static readonly List<string> s_LogoutStackExclusions = new List<string>(1) { "pagePlatformLogin" };

	private static GameObject pageGo;

	private static LoginExturaParam exturaParam;

	public static uint lineId = 0u;

	public static uint creatorId;

	public static bool ShouldSuppressBanNetTip => s_BanNetTipVisible;

	public static void InitializeListener()
	{
		MJSDKManager.AddListener(EMJSDKType.Login, LoginStart);
		MJSDKManager.AddListener(EMJSDKType.Logout, Back2Login);
		MJSDKManager.AddListener(EMJSDKType.Abort, SdkAbort);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.LogoutGameOver, LogoutGameOver);
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnLoginPageStatusChanged);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnLoginPageStatusChanged);
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnLoginPageStatusChanged);
		UIManager.RegisterEvent(EUIStatus.Showed, OnLoginPageStatusChanged);
		NetManager.AddListener(CSProtoIDType.CSProtoLogin, OnReceiveCSProtoLogin);
		NetManager.AddListener(CSProtoIDType.CSProtoRetrun2Login, OnReceiveCSProtoRetrun2Login);
		NetManager.AddListener(CSProtoIDType.CSProtoKickOffline, OnReceiveCSProtoKickOffline);
		CDNManager.AddSendAction(OnCDNSendAction);
		CDNManager.AddSuccessAction(OnCDNSuccessAction);
		CDNManager.AddFailedAction(OnCDNFailedAction);
		MJLog.Instance.UpdateWebUpLoadLog(MJSDKManager.userInfo?.openId, 0u);
		ResolutionUtility.s_suppressLosingFocus = false;
		LogSystemInfo();
	}

	private static void OnLoginPageStatusChanged(EUIStatus status, VarList args)
	{
		if (!AppConfigManager.IsMobilePlatformForUI || args.GetString(0) != "pagePlatformLogin")
		{
			return;
		}
		Page page = UIManager.GetPage("pagePlatformLogin");
		if (page == null || page.gameObject == null)
		{
			return;
		}
		Transform[] componentsInChildren = page.gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name == "BtnRoot (3)")
			{
				transform.gameObject.SetActive(value: false);
				break;
			}
		}
	}

	private static void OpenJourneyMaskForStartJourney()
	{
		if (!m_JourneyMaskOpen)
		{
			m_JourneyMaskOpen = true;
			NetManager.ShowNetMask("登录流程-旅程遮罩");
		}
	}

	private static void CloseJourneyMask(string log)
	{
		if (m_JourneyMaskOpen)
		{
			m_JourneyMaskOpen = false;
			NetManager.HideNetMask(log);
		}
	}

	private static void CloseJourneyMaskBeforeTip(string log)
	{
		CloseJourneyMask(log);
	}

	private static string BuildSelectServerDiag()
	{
		GameLaunchResponseServer selectServer = InfoManager.SelectServer;
		if (selectServer == null)
		{
			return "SelectServer=null";
		}
		return $"serverId={selectServer.id}, state={selectServer.state}, addr={selectServer.addr}:{selectServer.port}, isWhite={InfoManager.IsWhiteUser}";
	}

	private static void BeginLoginFailureDiagnostic()
	{
	}

	private static void CompleteLoginFailureDiagnostic()
	{
	}

	private static void FailLoginFailureDiagnostic(string reason)
	{
	}

	private static void CancelLoginFailureDiagnostic()
	{
	}

	private static void ShowServerMaintenanceTip()
	{
		MJLog.LogError("[Login] Patch维护检查未通过，阻断进游戏。{0}", BuildSelectServerDiag(), ELogModule.Login);
		FailLoginFailureDiagnostic("服务器维护检查未通过");
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_notice_server_not_open");
		pageCommonTipParams.closeCallback = () =>
		{
			LoginMovieHelper.ResumeLoginMovie();
		};
		pageCommonTipParams.cancelCallback = pageCommonTipParams.closeCallback;
		pageCommonTipParams.hideConfirm = true;
		pageCommonTipParams.hideCancel = true;
		pageCommonTipParams.overrideSortingOrder = 31000;
		CloseJourneyMaskBeforeTip("登录流程-服务器维护弹窗展示");
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public static void ReqEnterGame(bool reconnect = false, uint ntfSeq = 0u, bool isIndicator = false)
	{
		OnCsEnterGameReady(GetCsEnterGame(reconnect, isIndicator), reconnect, ntfSeq);
	}

	private static void OnCsEnterGameReady(CSEnterGame csEnterGame, bool reconnect, uint ntfSeq)
	{
		if (reconnect)
		{
			csEnterGame.ntfSeq = ntfSeq;
			csEnterGame.serverToken = s_ServerToken;
			csEnterGame.queueTime = 1u;
		}
		MJLog.LogImportant("[Login]Start EnterGame ServerOpen! ZoneId:{0} ServerId:{1} APPID:{2}", csEnterGame.zoneId, InfoManager.SelectServer.id, csEnterGame.appId);
		NetManager.SendMessage(CSProtoIDType.CSProtoEnterGame, csEnterGame, EnterGameCallback);
	}

	private static void EnterGameCallback(int errorCode, object msgData)
	{
		if (errorCode > 0)
		{
			MJLog.LogError("[Login] CSProtoEnterGame失败。errorCode={0}({1}), {2}", errorCode, (ErrCodeType)errorCode, BuildSelectServerDiag(), ELogModule.Login);
			FailLoginFailureDiagnostic($"CSProtoEnterGame失败：errorCode={errorCode}({(ErrCodeType)errorCode})");
			StopKcpPreInGameTimeout();
			s_ServerToken = string.Empty;
			s_ToSendToken = string.Empty;
			CloseJourneyMask("登录流程-EnterGame协议错误");
			if (!IsInGameWorld() && errorCode == 10009)
			{
				if (!TryIgnoreDuplicateBanTip())
				{
					StopLoadingEnterGameFlowForAbort();
					ShowBanNetTip(null, (ErrCodeType)errorCode, () =>
					{
						LoginMovieHelper.ResumeLoginMovie();
					});
					NetManager.DisposeSocket();
				}
			}
			else
			{
				LoginMovieHelper.ResumeLoginMovie();
			}
		}
		else
		{
			if (errorCode == ClientProtocal.ClientCallBackErrorCode)
			{
				FailLoginFailureDiagnostic($"CSProtoEnterGame客户端回调失败：errorCode={errorCode}");
			}
			s_ToSendToken = s_ServerToken;
			try
			{
				DealGameEnter(errorCode, msgData);
			}
			catch (Exception ex)
			{
				FailLoginFailureDiagnostic("EnterGameCallback异常：" + ex.GetType().Name);
				throw;
			}
			if (errorCode == 0)
			{
				CompleteLoginFailureDiagnostic();
			}
		}
	}

	private static void DealGameEnter(int errorCode, object msgData)
	{
		if (errorCode == 0)
		{
			if (!(msgData is SCEnterGame sCEnterGame))
			{
				return;
			}
			s_ServerToken = sCEnterGame.serverToken;
			if ((!sCEnterGame.reconnect || sCEnterGame.data != null) && sCEnterGame.ShouldSerializeTimeZone() && sCEnterGame.ShouldSerializeTime() && sCEnterGame.ShouldSerializeTimeMsec())
			{
				TimeUtility.ResetServerTimeForNewSession();
				TimeUtility.SyncServerTime(sCEnterGame.time, sCEnterGame.timeMsec, sCEnterGame.timeZone, forceUpdate: true);
			}
			if (sCEnterGame.reconnect)
			{
				InitGame(errorCode, msgData).Forget();
				return;
			}
			lineId = sCEnterGame.lineId;
			string content = string.Empty;
			if (string.IsNullOrEmpty(AppConfigManager.WaterMaskTag) || string.IsNullOrWhiteSpace(AppConfigManager.WaterMaskTag))
			{
				content = StringTool.Concat(sCEnterGame.playerId, " ", TimeUtility.GetTimeStringWithFormat(TimeUtility.NowServer));
			}
			else
			{
				content = StringTool.Concat(AppConfigManager.WaterMaskTag, " ", sCEnterGame.playerId, " ", TimeUtility.GetTimeStringWithFormat(TimeUtility.NowServer));
			}
			if (!TDGameTable.QueryBool(ConstType.WATER_MASK_IS_MASK_OPEN, defaultValue: true))
			{
				MJLog.LogImportant("[LoadWaterMask] WATER_MASK_IS_MASK_OPEN is false ,Water Mask Close, InitGame", ELogModule.Login);
				InitGame(errorCode, msgData).Forget();
				return;
			}
			m_WaterCountent = content;
			AlibabaCloudHelper.LoadWaterMask("", content, (bool status, string code) =>
			{
				MJLog.LogImportant("[LoadWaterMask] WATER_MASK_IS_MASK_OPEN is true ,Water Mask Open, AlibabaCloud Water Load Success", ELogModule.Login);
				if (status)
				{
					InitGame(errorCode, msgData).Forget();
				}
				else if (WaterMaskFailed())
				{
					DealLogout();
					PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
					pageCommonTipParams.txtContent = TDWordsTable.Get("ui_hintWatermark_01", code.ToString());
					pageCommonTipParams.hideCancel = true;
					pageCommonTipParams.hideConfirm = true;
					GameUtil.ShowNetCommonTip(pageCommonTipParams);
				}
				else
				{
					m_ExecuteTime = TDGameTable.QueryInt(ConstType.WATER_MASK_START_TIME, 3);
					if (m_ExecuteTime <= 45)
					{
						m_ExecuteTime = 45;
					}
					StartReloadWaterMask(m_ExecuteTime, content);
					InitGame(errorCode, msgData).Forget();
				}
			});
		}
		else
		{
			InitGame(errorCode, msgData).Forget();
		}
	}

	private static async UniTaskVoid InitGame(int errorCode, object msgData)
	{
		await UniTask.DelayFrame(1);
		if (msgData is SCEnterGame sCEnterGame)
		{
			MainChannel mainChannel = (MainChannel)NetManager.GetChannel(NetChannel.Main);
			mainChannel.OnEnterGame(errorCode, msgData);
			if (mainChannel.GameConnectStatus == EGameConnectStatus.InGame)
			{
				StopKcpPreInGameTimeout();
			}
			if (errorCode == 0)
			{
				EnterGame(errorCode, msgData);
			}
			else
			{
				MJLog.LogError("[Login] SCEnterGame业务错误，关闭Loading。errorCode={0}({1}), {2}", errorCode, (ErrCodeType)errorCode, BuildSelectServerDiag(), ELogModule.Login);
				LuaShitManager.LoadingManager.DoAction("closeLoading");
			}
			if (!sCEnterGame.reconnect)
			{
				LuaShitManager.GameStore.DoAction("dealEnterGame");
			}
		}
	}

	private static void EnterGame(int errorCode, object msgData)
	{
		InnerEnterGame(errorCode, msgData);
		OutterEnterGame(errorCode, msgData);
	}

	private static void InnerEnterGame(int errorCode, object msgData)
	{
		if (msgData is SCEnterGame sCEnterGame)
		{
			if (sCEnterGame.ShouldSerializeTimeZone() && sCEnterGame.ShouldSerializeTime() && sCEnterGame.ShouldSerializeTimeMsec())
			{
				TimeUtility.SyncServerTime(sCEnterGame.time, sCEnterGame.timeMsec, sCEnterGame.timeZone);
			}
			AzurWorld.StatisticPointMgr.servetId = sCEnterGame.serverId;
			AzurWorld.StatisticPointMgr.nodeId = sCEnterGame.nodeId;
			if (sCEnterGame.data != null)
			{
				if (sCEnterGame.reconnect)
				{
					if (AzurWorld.TaskMgr.IsFinishTask(106001) && AzurWorld.TaskMgr.IsFinishTask(106002) && (AzurWorld.proxyCenter.defaultSceneId == 102 || AzurWorld.proxyCenter.defaultSceneId == 104))
					{
						UIManager.BackToRoot();
						UIManager.BackAllFree();
						if (!AzurWorld.proxyCenter.hasLoginCampaign)
						{
							TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.proxyCenter.defaultSceneId);
							if (data == null || data.mountAvailable == 0)
							{
								AzurWorld.mountMgr.SetReconnectToMountForbidScene(value: true);
							}
							AzurWorld.service.RequestEnterScene(251, 0, ETranslateLoadingType.Default, sCEnterGame.reconnect);
						}
						return;
					}
					if (!AzurWorld.playerMgr.myPlayerData.GetIsNewPlayer() || GetOpenInterim())
					{
						UIManager.BackToRoot();
						UIManager.BackAllFree();
						if (AzurWorld.culTrialMgr == null || !AzurWorld.culTrialMgr.CheckInfinity() || !AzurWorld.culTrialMgr.CheckCulTrialScene(AzurWorld.proxyCenter.defaultSceneId))
						{
							AzurWorld.service.RequestEnterScene(AzurWorld.proxyCenter.defaultSceneId, 0, ETranslateLoadingType.Default, sCEnterGame.reconnect);
						}
					}
				}
				else
				{
					if (AzurWorld.TaskMgr.IsFinishTask(106001) && AzurWorld.TaskMgr.IsFinishTask(106002) && (AzurWorld.proxyCenter.defaultSceneId == 102 || AzurWorld.proxyCenter.defaultSceneId == 104))
					{
						SetSdkInfo();
						UIManager.BackToRoot();
						UIManager.BackAllFree();
						if (!AzurWorld.proxyCenter.hasLoginCampaign)
						{
							AzurWorld.service.RequestEnterScene(251, 0, ETranslateLoadingType.Default, sCEnterGame.reconnect);
						}
						return;
					}
					if (AzurWorld.playerMgr.myPlayerData.GetIsNewPlayer())
					{
						if (GetOpenInterim())
						{
							if (!AzurWorld.proxyCenter.hasLoginCampaign)
							{
								AzurWorld.service.RequestEnterScene(AzurWorld.proxyCenter.defaultSceneId, 0);
							}
						}
						else
						{
							NotOpenInterim();
						}
					}
					else
					{
						SetSdkInfo();
						if (!AzurWorld.proxyCenter.hasLoginCampaign)
						{
							AzurWorld.service.RequestEnterScene(AzurWorld.proxyCenter.defaultSceneId, 0);
						}
					}
				}
			}
		}
		if (Singleton<ResCheckManager>.Instance.GetPackageStartTime() > 0)
		{
			long num = DateTimeOffset.Now.ToUnixTimeMilliseconds() - Singleton<ResCheckManager>.Instance.GetPackageStartTime();
			VarList args = VarList.Get() < num;
			AzurWorld.StatisticPointMgr?.Dispatch(EStatisticPointEvent.EPatchEnterGame, args);
		}
	}

	private static void OutterEnterGame(int errorCode, object msgData)
	{
		if (!(msgData is SCEnterGame sCEnterGame))
		{
			return;
		}
		if (sCEnterGame.data != null)
		{
			if (!sCEnterGame.reconnect)
			{
				if (!AzurWorld.playerMgr.myPlayerData.GetIsNewPlayer())
				{
					LuaShitManager.PhotoManager.DoAction("checkHeadTex");
				}
				GameSettingManager.OnEnterGame();
			}
			Singleton<AnnouncementManager>.Instance.GetAnnouncementStore().ReqAnnouncementByCs();
			LuaShitManager.ReddotManager.DoAction("setAllLeavesDirty");
			LuaShitManager.GuideManager.DoAction("startAllGuide");
			UIManager.OnLoginSuccess();
		}
		else if (!GameFlow.inLoading)
		{
			LuaShitManager.LoadingManager.DoAction("closeLoading");
		}
	}

	private static void SetSdkInfo()
	{
		string apiArgs = MJMiniJsonMapper.Serialize(new Dictionary<string, object>
		{
			["roleId"] = AzurWorld.playerMgr.myPlayerId,
			["roleName"] = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName,
			["roleLevel"] = AzurWorld.playerMgr.myPlayerData.baseInfoData.level
		});
		MJSDKManager.SetData(EMJSDKParamType.ESDKEnterServer, apiArgs);
	}

	public static void SdkLogout()
	{
		if (MJSDKManager.isLogin)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_loginout_confirm");
			pageCommonTipParams.confirmCallback = () =>
			{
				MJSDKManager.Logout((MJSDKData _) =>
				{
					if (VersionCheckHelper.IsShowAllServerUser())
					{
						ShowServerSelectPage().Forget();
					}
					MJSDKManager.Login();
				});
			};
			GameUtil.ShowNetCommonTip(pageCommonTipParams);
		}
		else
		{
			MJSDKManager.Login();
		}
	}

	public static void SdkLoginin()
	{
		StartupBlankCover.Release();
		MJSDKManager.Login((MJSDKData mjsdkData) =>
		{
			if (mjsdkData.code == 0)
			{
				OpenJourneyMaskForStartJourney();
				Singleton<VersionCheckManager>.GetInstance().RequestGamePatchInfoFromServer((bool isOk, GameLaunchResponse rspData) =>
				{
					if (isOk)
					{
						GameLaunchResponseServer selectServer = InfoManager.SelectServer;
						if (rspData != null && VersionCheckHelper.PackageIsClose(rspData))
						{
							CloseJourneyMaskBeforeTip("登录流程-关包或不可登录弹窗展示");
						}
						if (!VersionCheckHelper.CheckPackageIsCloseTips(rspData))
						{
							if (InfoManager.IsWhiteUser)
							{
								if (selectServer != null)
								{
									m_LoginData = new LoginData(string.Empty, selectServer.addr, selectServer.port, selectServer.bakGate);
									ConnectAccountServer(m_LoginData);
								}
								else
								{
									PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
									pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_notice_server_not_open");
									pageCommonTipParams.hideConfirm = true;
									pageCommonTipParams.hideCancel = true;
									CloseJourneyMaskBeforeTip("登录流程-白名单无服弹窗展示");
									GameUtil.ShowCommonTip(pageCommonTipParams);
								}
							}
							else if (selectServer == null)
							{
								PageCommonTipParams pageCommonTipParams2 = PoolManager.Instance.FastGet<PageCommonTipParams>();
								pageCommonTipParams2.txtContent = TDWordsTable.GetValue("ui_notice_server_not_open");
								pageCommonTipParams2.hideConfirm = true;
								pageCommonTipParams2.hideCancel = true;
								CloseJourneyMaskBeforeTip("登录流程-未选服弹窗展示");
								GameUtil.ShowCommonTip(pageCommonTipParams2);
							}
							else if (!CheckHotVersionRestartTip(rspData))
							{
								m_LoginData = new LoginData(string.Empty, selectServer.addr, selectServer.port, selectServer.bakGate);
								ConnectAccountServer(m_LoginData);
							}
						}
					}
					else
					{
						CloseJourneyMask("登录流程-Patch请求失败");
						NetConnectTimeOutCallback();
					}
				});
			}
			else
			{
				_ = mjsdkData.code;
				_ = -1;
			}
		});
	}

	private static bool CheckHotVersionRestartTip(GameLaunchResponse rspData)
	{
		if (rspData == null || rspData.data == null)
		{
			return false;
		}
		string text = VersionCheckHelper.GetHotVersion(rspData)?.version;
		if (string.IsNullOrEmpty(text) || text == InfoManager.AssetVersion)
		{
			return false;
		}
		if (InfoManager.IsWhiteUser)
		{
			MJLog.LogImportant("[Login] 白名单用户跳过热更重启弹窗 server:[{0}] client:[{1}]", text, InfoManager.AssetVersion, ELogModule.Login);
			return false;
		}
		MJLog.LogImportant("[Login] 检测到热更版本不一致 server:[{0}] client:[{1}], 弹窗提示并重启游戏", text, InfoManager.AssetVersion, ELogModule.Login);
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_logout_text");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("client_not_latest");
		CloseJourneyMaskBeforeTip("登录流程-热更重启弹窗展示");
		Action action = ResCheckHelper.QuitAndRestartApp;
		if (MJSDKManager.GetChannelCode() == "C002" && MJSDKManager.GetSubChannelCode() == "SC020")
		{
			action = CommonUtil.QuitGame;
		}
		pageCommonTipParams.closeCallback = action;
		pageCommonTipParams.confirmCallback = action;
		pageCommonTipParams.cancelCallback = action;
		pageCommonTipParams.hideConfirm = false;
		pageCommonTipParams.hideCancel = true;
		pageCommonTipParams.overrideSortingOrder = 11000;
		GameUtil.ShowCommonTip(pageCommonTipParams);
		return true;
	}

	private static void ConnectAccountServer(LoginData loginData)
	{
		BeginLoginFailureDiagnostic();
		Singleton<VersionCheckManager>.GetInstance().GetIsSeverOpen((bool isOpen) =>
		{
			MJLog.LogImportant("[Login] Patch维护检查完成。isOpen={0}, {1}", isOpen, BuildSelectServerDiag(), ELogModule.Login);
			if (!isOpen)
			{
				ShowServerMaintenanceTip();
			}
			else
			{
				CloseJourneyMask("登录流程-服务器可进入，关闭旅程遮罩");
				AzurEntry.instance.StartGame(() =>
				{
					if (NetManager.EnableKcp)
					{
						ResetKcpLoginLineOrder(loginData);
						if (!ConnectNextKcpLoginLine(loginData, "start login"))
						{
							HandleKcpLoginFailed(ClientProtocal.ClientCallBackErrorCode, "no kcp login line available.");
						}
					}
					else
					{
						StartTcpLogin(loginData);
					}
				});
			}
		});
	}

	private static void StartTcpLogin(LoginData loginData)
	{
		int index = UnityEngine.Random.Range(0, loginData.backs.Count);
		ConnectServer(loginData, index, isRandomFirst: true);
	}

	private static void ConnectServer(LoginData loginData, int index, bool isRandomFirst = false)
	{
		if (loginData.backs.IndexOutOfList(index))
		{
			NetConnectFailedCallback();
			return;
		}
		ServerPortData serverPortData = loginData.backs.SafeGetDataSlient(index);
		bool isKcpAttempt = NetManager.EnableKcp;
		NetManager.Connect(serverPortData.addr, serverPortData.port, NetChannel.Main, () =>
		{
			NetConnectSucCallback(isKcpAttempt);
		}, () =>
		{
			NetManager.Disconnect();
			TimerMgr.instance.Once((float detalTime) =>
			{
				if (isKcpAttempt)
				{
					if (NetManager.EnableKcp && !ConnectNextKcpLoginLine(loginData, "connect failure"))
					{
						FallbackToTcpAfterKcpLinesExhausted(loginData, "all kcp login lines connect failed.");
					}
				}
				else if (isRandomFirst)
				{
					MJLog.LogImportant("随机连接失败(index:{0}), 改为从 0 开始顺序连接!", index, ELogModule.Login);
					ConnectServer(loginData, 0);
				}
				else
				{
					MJLog.LogImportant("链接游戏服务器失败, 等待重新进行连接, 当前连接下标 {0} 尝试进行下一步连接!", index, ELogModule.Login);
					ConnectServer(loginData, index + 1);
				}
			}, 1f);
		});
	}

	public static void GetIsSeverOpen(Action<bool> callback)
	{
		Singleton<VersionCheckManager>.GetInstance().GetIsSeverOpen(callback);
	}

	private static void NetConnectSucCallback(bool isKcpAttempt)
	{
		if (isKcpAttempt == NetManager.EnableKcp)
		{
			if (isKcpAttempt)
			{
				ClearPendingKcpEnterGameState();
				StartKcpPreInGameTimeout();
				ReqCSLogin();
			}
			else
			{
				DoReqEnterGame();
			}
		}
	}

	private static void DoReqEnterGame()
	{
		LuaShitManager.ReddotManager.DoAction("checkStartReddotListener");
		bool kcpPendingReconnectEnterGame = m_KcpPendingReconnectEnterGame;
		uint ntfSeq = (kcpPendingReconnectEnterGame ? m_KcpPendingReconnectNtfSeq : 0u);
		ClearPendingKcpEnterGameState();
		ReqEnterGame(kcpPendingReconnectEnterGame, ntfSeq);
	}

	private static void NetConnectFailedCallback()
	{
		if (!s_BanNetTipVisible)
		{
			CloseJourneyMask("登录流程-网关连接失败");
			StopKcpPreInGameTimeout();
			ClearPendingKcpEnterGameState();
			MJLog.LogError("[Login] 网关Socket连接失败（ui_connect_fail）。{0}", BuildSelectServerDiag(), ELogModule.Login);
			FailLoginFailureDiagnostic("网关Socket连接失败");
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_connect_fail_title");
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_connect_fail_text");
			pageCommonTipParams.hideConfirm = true;
			pageCommonTipParams.hideCancel = true;
			GameUtil.ShowNetCommonTip(pageCommonTipParams);
			LuaShitManager.LoadingManager.DoAction("closeLoading");
			LoginMovieHelper.ResumeLoginMovie();
		}
	}

	private static void NetConnectTimeOutCallback()
	{
		CloseJourneyMask("登录流程-Patch超时或网络断开");
		FailLoginFailureDiagnostic("登录网络请求超时或连接断开");
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_network_timeOut");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_network_disconnected");
		pageCommonTipParams.hideConfirm = true;
		pageCommonTipParams.hideCancel = true;
		GameUtil.ShowNetCommonTip(pageCommonTipParams);
	}

	public static void LogoutAccount(Action<MJSDKData> callback = null)
	{
		if (!RuntimeConfigurationManager.IsCloudGame)
		{
			MJSDKManager.Logout(callback);
		}
	}

	public static void CloseAccount()
	{
		if (!RuntimeConfigurationManager.IsCloudGame)
		{
			MJSDKManager.CloseAccount();
		}
	}

	public static string GetIsSeverToken()
	{
		return s_ServerToken;
	}

	public static bool GetIsSeverOpenAllCheck()
	{
		return true;
	}

	public static void SetIsOpenInterim(bool isOpenInterim)
	{
		b_isOpenInterim = isOpenInterim;
	}

	public static bool GetOpenInterim()
	{
		if (Application.isEditor || Debug.isDebugBuild)
		{
			return b_isOpenInterim;
		}
		return TDGameTable.GetDataByDefaultInt("OPEN_PRELUDE_TASK", 1) == 1;
	}

	public static void NotOpenInterim()
	{
		LuaShitManager.GuideManager.DoAction("skipPrelude");
	}

	public static void ExitGame()
	{
		if (!RuntimeConfigurationManager.IsRuntimePolicyActive() || RuntimeConfigurationManager.CanQuitInGame())
		{
			MJSDKManager.SdkExit();
		}
	}

	public static bool GetIsDevLogin()
	{
		if (!Application.isEditor)
		{
			return Debug.isDebugBuild;
		}
		return true;
	}

	public static void GetAnnouncementOnLogin(Action<AnnouncementRespond, int> callback = null)
	{
		GameUtil.HttpMask(isMask: true, "");
		AnnouncementManager.ReqAnnouncementData((AnnouncementRespond respond, int code) =>
		{
			GameUtil.HttpMask(isMask: false, "");
			callback?.Invoke(respond, code);
		});
	}

	public static void GetGateWayData(Action<AnnouncementRespond, int> callback = null)
	{
		GameUtil.HttpMask(isMask: true, "");
		AnnouncementManager.ReqGateWayData((AnnouncementRespond respond, int code) =>
		{
			GameUtil.HttpMask(isMask: false, "");
			callback?.Invoke(respond, code);
		});
	}

	public static void Back2Login(MJSDKData data = null)
	{
		DealLogout();
	}

	private static bool ShouldShowSdkUiAfterServerKick(ErrCodeType errorCode)
	{
		if (errorCode != ErrCodeType.ErrCodeBan)
		{
			return errorCode != ErrCodeType.ErrCodeHeartTimeOut;
		}
		return false;
	}

	private static void MarkShowSdkLoginPopupIfMaintainKick(ErrCodeType errorCode)
	{
		if (ShouldShowSdkUiAfterServerKick(errorCode))
		{
			s_NeedShowSdkLoginPopupAfterMaintainKick = true;
		}
	}

	private static void TryShowSdkLoginPopupAfterMaintainKick()
	{
		if (!s_NeedShowSdkLoginPopupAfterMaintainKick)
		{
			return;
		}
		s_NeedShowSdkLoginPopupAfterMaintainKick = false;
		MJLog.LogImportant("[Login] 维护踢人回登录，强制唤起SDK登录弹窗", ELogModule.Login);
		MJSDKManager.LoginAndShowSdkUi((MJSDKData _) =>
		{
			Singleton<VersionCheckManager>.GetInstance().RequestGamePatchInfoFromServer((bool isOk, GameLaunchResponse rspData) =>
			{
				if (isOk && !VersionCheckHelper.CheckPackageIsCloseTips(rspData))
				{
					CheckHotVersionRestartTip(rspData);
				}
			});
		});
	}

	private static void LogoutGameOver(EGameFlowEvent id, VarList args)
	{
		if (InputManager.PlayerInput != null)
		{
			InputManager.PlayerInput.neverAutoSwitchControlSchemes = false;
		}
		LoginMovieHelper.PlayLoginMovie();
		bool flag = AzurWorld.WorldCreated && AzurWorld.Instance != null && AzurWorld.Instance.inGame;
		if (s_NeedShowSdkLoginPopupAfterMaintainKick)
		{
			if (flag)
			{
				TryShowSdkLoginPopupAfterMaintainKick();
			}
			return;
		}
		MJSDKManager.Login((MJSDKData _) =>
		{
			Singleton<VersionCheckManager>.GetInstance().RequestGamePatchInfoFromServer((bool isOk, GameLaunchResponse rspData) =>
			{
				if (isOk && !VersionCheckHelper.CheckPackageIsCloseTips(rspData))
				{
					CheckHotVersionRestartTip(rspData);
				}
			});
		});
	}

	public static void LoginStart(MJSDKData data = null)
	{
		Singleton<ResCheckManager>.GetInstance().GetAccountIsNewPlayer((bool isOld) =>
		{
		});
		MJSDKUserInfo userInfo = MJSDKManager.userInfo;
		if (userInfo != null && !string.IsNullOrEmpty(userInfo.openId))
		{
			MJLog.Instance.UpdateWebUpLoadLog(userInfo.openId, 0u);
		}
		GameSettingManager.OnLogIn();
	}

	private static void LogSystemInfo()
	{
		if (RuntimeConfigurationManager.IsCloudGame)
		{
			Resolution currentResolution = Screen.currentResolution;
			string arg = ZString.Format("{0}x{1}@{2}Hz 窗口:{3}x{4}/{5}", currentResolution.width, currentResolution.height, currentResolution.refreshRateRatio.value, Screen.width, Screen.height, Screen.fullScreenMode);
			string arg2 = ZString.Format("{0}/{1}", SystemInfo.batteryStatus, SystemInfo.batteryLevel);
			MJLog.LogImportant(ZString.Format("[Login]SystemInfo 系统:{0} 设备:{1} CPU:{2} 核心数:{3} 主频:{4}MHz 显卡:{5} 图形接口:{6} 显存:{7}MB 内存:{8}MB 分辨率:{9} 电池:{10}", SystemInfo.operatingSystem, SystemInfo.deviceModel, SystemInfo.processorType, SystemInfo.processorCount, SystemInfo.processorFrequency, SystemInfo.graphicsDeviceName, SystemInfo.graphicsDeviceType, SystemInfo.graphicsMemorySize, SystemInfo.systemMemorySize, arg, arg2), ELogModule.Login);
		}
	}

	private static void DealLogout()
	{
		bool flag = AzurWorld.WorldCreated && AzurWorld.Instance != null && AzurWorld.Instance.inGame;
		PlayerInput playerInput = InputManager.PlayerInput;
		if (playerInput != null)
		{
			if ((InputManager.IsEnableGamePad || InputManager.WasEnableGamePad) && Gamepad.current != null)
			{
				playerInput.SwitchCurrentControlScheme("Gamepad", Gamepad.current);
			}
			playerInput.neverAutoSwitchControlSchemes = true;
		}
		CancelLoginFailureDiagnostic();
		CloseJourneyMask("登录流程-登出");
		NetManager.ClearNetMask();
		lineId = 0u;
		StopKcpPreInGameTimeout();
		TimerMgr.instance.Stop(m_TimerId);
		m_TimerId = 0;
		m_TempCheckCount = 5;
		m_WaterCountent = string.Empty;
		m_ExecuteTime = 45;
		s_ServerToken = string.Empty;
		s_ToSendToken = string.Empty;
		ClearPendingKcpEnterGameState();
		CloseNotStackWindow();
		AntiCheatManager.Logout();
		NetManager.DisposeSocket();
		UIManager.ClearQueue();
		if (UIManager.GetTopPage(EUIGroup.Stack)?.name != "pagePlatformLogin")
		{
			UIManager.OpenRoot("pagePlatformLogin", null, null, s_LogoutStackExclusions);
			UIManager.BackAllFree();
		}
		DynamicAtlasManager.ForceGarbage();
		AlibabaCloudHelper.ClearWaterMark();
		AzurEntry.instance.ExitGame();
		GameSettingManager.OnLogOut();
		if (!flag && InputManager.PlayerInput != null)
		{
			InputManager.PlayerInput.neverAutoSwitchControlSchemes = false;
		}
	}

	private static void CloseNotStackWindow(List<string> exDontCloseList = null)
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		if (exDontCloseList != null)
		{
			foreach (string exDontClose in exDontCloseList)
			{
				dictionary.Add(exDontClose, value: true);
			}
		}
		foreach (EUIGroup value in Enum.GetValues(typeof(EUIGroup)))
		{
			if (value == EUIGroup.Stack)
			{
				continue;
			}
			List<Page> allPages = UIManager.GetAllPages(value);
			int count = allPages.Count;
			for (int i = 0; i < count; i++)
			{
				if (!m_pagesDontCloseWhenLogout.ContainsKey(allPages.get_Item(i).name) && !dictionary.ContainsKey(allPages.get_Item(i).name))
				{
					UIManager.Close(allPages.get_Item(i).name);
				}
			}
		}
		(UIManager.GetGroup(EUIGroup.Freedom) as UIFreedomGroup).ClearCache();
	}

	public static CSEnterGame GetCsEnterGame(bool reconnect = false, bool isIndicator = false)
	{
		MJSDKUserInfo userInfo = MJSDKManager.userInfo;
		MJSDKDeviceInfo deviceInfo = MJSDKManager.GetDeviceInfo();
		return BuildCsEnterGame(userInfo, deviceInfo, MJSDKManager.GetChannelCode(), MJSDKManager.GetSubChannelCode(), MJSDKManager.GetGameId(), MJSDKManager.GetAppId(), MJSDKManager.GetSessionId(), reconnect, isIndicator);
	}

	public static void GetCsEnterGame(bool reconnect, bool isIndicator, Action<CSEnterGame> callback)
	{
		MJSDKUserInfo userInfo = MJSDKManager.userInfo;
		MJSDKManager.GetDeviceInfo((MJSDKDeviceInfo device) =>
		{
			callback?.Invoke(BuildCsEnterGame(userInfo, device ?? new MJSDKDeviceInfo(), MJSDKManager.GetChannelCode(), MJSDKManager.GetSubChannelCode(), MJSDKManager.GetGameId(), MJSDKManager.GetAppId(), MJSDKManager.GetSessionId(), reconnect, isIndicator));
		});
	}

	private static CSEnterGame BuildCsEnterGame(MJSDKUserInfo userInfo, MJSDKDeviceInfo device, string channelCode, string subChannelCode, int gameId, int appId, string sessionId, bool reconnect, bool isIndicator)
	{
		CSEnterGame cSEnterGame = ProtoFactory.Get<CSEnterGame>();
		cSEnterGame.openId = userInfo.openId;
		cSEnterGame.token = userInfo.token ?? string.Empty;
		cSEnterGame.channelCode = channelCode;
		cSEnterGame.appId = appId.ToString();
		cSEnterGame.reconnect = reconnect;
		cSEnterGame.tourIndicator = (isIndicator ? 1u : 0u);
		cSEnterGame.channelId = (uint)appId;
		cSEnterGame.appVersion = InfoManager.AppVersion;
		cSEnterGame.platformStr = device.platform ?? string.Empty;
		cSEnterGame.jobName = InfoManager.JobName;
		cSEnterGame.deviceId = device.device_id ?? string.Empty;
		cSEnterGame.zoneId = (uint)InfoManager.ZoneId;
		cSEnterGame.mac = device.device_mac ?? string.Empty;
		cSEnterGame.model = device.device_model ?? string.Empty;
		cSEnterGame.osVersion = device.device_os_version ?? string.Empty;
		cSEnterGame.network = device.device_network ?? string.Empty;
		cSEnterGame.gameId = gameId.ToString();
		cSEnterGame.initTraceId = string.Empty;
		cSEnterGame.previousTraceId = string.Empty;
		cSEnterGame.currentTraceId = string.Empty;
		cSEnterGame.buildPipe = InfoManager.BuildPipe.ToString();
		cSEnterGame.deviceGrade = (uint)DeviceGradingManager.deviceGrade;
		cSEnterGame.osType = GetOSType();
		cSEnterGame.sessionId = sessionId;
		cSEnterGame.subChannel = subChannelCode;
		cSEnterGame.extra = GetExtraParam();
		MJLog.LogImportant("[Login] BuildCsEnterGame subChannel: {0}", subChannelCode, ELogModule.Login);
		return cSEnterGame;
	}

	private static string GetExtraParam()
	{
		if (exturaParam == null)
		{
			exturaParam = new LoginExturaParam();
			exturaParam.branch = AppConfigManager.Channel;
			exturaParam.baseLine = AppConfigManager.ChangeList;
		}
		return JsonUtility.ToJson(exturaParam, prettyPrint: true);
	}

	private static uint GetOSType()
	{
		switch (Application.platform)
		{
		case RuntimePlatform.WindowsPlayer:
		case RuntimePlatform.WindowsEditor:
			return 0u;
		case RuntimePlatform.IPhonePlayer:
			return 2u;
		case RuntimePlatform.PS5:
			return 3u;
		default:
			return 1u;
		}
	}

	public static void SdkAbort(MJSDKData data = null)
	{
		string msg = data.msg;
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = msg;
		pageCommonTipParams.closeCallback = () =>
		{
			if (!UIManager.IsPageShowed("pagePlatformLogin"))
			{
				Back2Login();
			}
		};
		pageCommonTipParams.cancelCallback = pageCommonTipParams.closeCallback;
		pageCommonTipParams.hideConfirm = true;
		pageCommonTipParams.hideCancel = true;
		pageCommonTipParams.overrideSortingOrder = 11000;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private static bool WaterMaskFailed()
	{
		if (!string.IsNullOrEmpty(AppConfigManager.WaterMaskTag) && !string.IsNullOrWhiteSpace(AppConfigManager.WaterMaskTag))
		{
			return true;
		}
		m_WaterFailedCount++;
		int num = TDGameTable.QueryInt(ConstType.WATER_MASK_FAILED_COUNT, 3);
		return m_WaterFailedCount <= num;
	}

	private static void StartReloadWaterMask(int time, string content)
	{
		TimerMgr.instance.Stop(m_TimerId);
		int num = TDGameTable.QueryInt(ConstType.WATER_MASK_MAX_TIME, 660);
		if (time <= num)
		{
			m_TempCheckCount = 5;
			m_TimerId = TimerMgr.instance.Repeat(OnTimeTick, time, m_TempCheckCount);
		}
	}

	private static void OnTimeTick(float deltatime)
	{
		AlibabaCloudHelper.LoadWaterMask("", m_WaterCountent, (bool status, string code) =>
		{
			if (!status)
			{
				m_TempCheckCount--;
				if (m_TempCheckCount <= 0)
				{
					int num = TDGameTable.QueryInt(ConstType.WATER_MASK_LOOP_TIME, 120);
					m_ExecuteTime += num;
					StartReloadWaterMask(m_ExecuteTime, m_WaterCountent);
				}
			}
		});
	}

	private static async UniTaskVoid ShowServerSelectPage()
	{
		GameObject uiRoot = GameObject.Find("[UI Root]");
		ResourceRequest request = Resources.LoadAsync("UI/StaticPages/SDKPage/PageServerChoose");
		await request.ToUniTask();
		pageGo = request.asset as GameObject;
		if (pageGo != null)
		{
			pageGo = UnityEngine.Object.Instantiate(pageGo);
			pageGo.transform.SetParent(uiRoot.transform, worldPositionStays: false);
			pageGo.GetComponent<PageServerChoose>().SetCallBack(OnSelectOver);
		}
	}

	private static void OnSelectOver(GameLaunchResponseServer server, GameLaunchVersion version)
	{
		InfoManager.SetSelectServer(server);
		InfoManager.SetSelectVersion(version);
		UnityEngine.Object.Destroy(pageGo);
	}

	private static void OnReceiveCSProtoRetrun2Login(int errCode, object msgdata)
	{
		ErrCodeType errorCode = (ErrCodeType)errCode;
		bool beforeInGame = !IsInGameWorld();
		MarkShowSdkLoginPopupIfMaintainKick(errorCode);
		if (errorCode == ErrCodeType.ErrCodeBan && TryIgnoreDuplicateBanTip())
		{
			return;
		}
		if (errorCode == ErrCodeType.ErrCodeBan)
		{
			StopKcpPreInGameTimeout();
		}
		Action closeCallback = () =>
		{
			if (errorCode == ErrCodeType.ErrCodeKickByGmHotUpdate)
			{
				Back2Login();
			}
			else if (errorCode == ErrCodeType.ErrCodeKickByGS)
			{
				Back2Login();
			}
			else if (NetManager.EnableHeartReconnect && errorCode == ErrCodeType.ErrCodeHeartTimeOut)
			{
				NetManager.GetChannel(NetChannel.Main).Reconnect();
			}
			else if (errorCode != ErrCodeType.ErrCodeKickPrevLogin)
			{
				if ((errorCode == ErrCodeType.ErrCodeBan) & beforeInGame)
				{
					LoginMovieHelper.ResumeLoginMovie();
				}
				else
				{
					Back2Login();
				}
			}
		};
		if (errorCode == ErrCodeType.ErrcodeTeenTimeLimit)
		{
			Back2Login();
		}
		else if ((errorCode == ErrCodeType.ErrCodeBan) & beforeInGame)
		{
			StopLoadingEnterGameFlowForAbort();
		}
		ShowBanNetTip((Kickout)msgdata, errorCode, closeCallback);
		if (!NetManager.EnableHeartReconnect || errorCode != ErrCodeType.ErrCodeHeartTimeOut)
		{
			NetManager.DisposeSocket();
		}
	}

	private static void OnReceiveCSProtoKickOffline(int errCode, object msgdata)
	{
		ErrCodeType errorCode = (ErrCodeType)errCode;
		bool beforeInGame = !IsInGameWorld();
		MarkShowSdkLoginPopupIfMaintainKick(errorCode);
		if (errorCode == ErrCodeType.ErrCodeBan && TryIgnoreDuplicateBanTip())
		{
			return;
		}
		if (errorCode == ErrCodeType.ErrCodeBan)
		{
			StopKcpPreInGameTimeout();
		}
		Action closeCallback = () =>
		{
			if (errorCode == ErrCodeType.ErrCodeKickByGmHotUpdate)
			{
				Back2Login();
			}
			else if (NetManager.EnableHeartReconnect && errorCode == ErrCodeType.ErrCodeHeartTimeOut)
			{
				NetManager.GetChannel(NetChannel.Main).Reconnect();
			}
			else if ((errorCode == ErrCodeType.ErrCodeBan) & beforeInGame)
			{
				LoginMovieHelper.ResumeLoginMovie();
			}
			else
			{
				Back2Login();
			}
		};
		if ((errorCode == ErrCodeType.ErrCodeBan) & beforeInGame)
		{
			StopLoadingEnterGameFlowForAbort();
		}
		ShowBanNetTip((Kickout)msgdata, errorCode, closeCallback);
		if (!NetManager.EnableHeartReconnect || errorCode != ErrCodeType.ErrCodeHeartTimeOut)
		{
			NetManager.DisposeSocket();
		}
	}

	private static bool TryIgnoreDuplicateBanTip()
	{
		return s_BanNetTipVisible;
	}

	private static bool IsInGameWorld()
	{
		if (AzurWorld.WorldCreated)
		{
			return AzurWorld.Instance.inGame;
		}
		return false;
	}

	private static void StopLoadingEnterGameFlowForAbort()
	{
		if (GameFlow.inLoading)
		{
			GameFlow.InterruptCurrentFlow();
		}
		LoadingAdapter.SetLoadingUIVisible(visible: false);
		LuaShitManager.LoadingManager.DoAction("closeLoading");
	}

	private static void ShowBanNetTip(Kickout data, ErrCodeType errorCode, Action closeCallback = null)
	{
		string text = TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetData((int)errorCode).name.value;
		switch (errorCode)
		{
		case ErrCodeType.ErrCodeBan:
			if (data != null)
			{
				ulong uuid = data.uuid;
				uint timestamp = data.timestamp;
				string reason = data.reason;
				if (timestamp != 0)
				{
					text = string.Format(text, uuid, TimeUtility.GetTimeStringWithFormat(timestamp), reason);
				}
				else
				{
					MJLog.LogError("后端没发封禁信息", ELogModule.Net);
				}
			}
			break;
		case ErrCodeType.ErrCodeKickOffMsg:
			if (!string.IsNullOrEmpty(data.reason))
			{
				text = ZString.Format(text, data.reason);
			}
			break;
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_logout_text");
		pageCommonTipParams.txtContent = text;
		pageCommonTipParams.hideCancel = true;
		pageCommonTipParams.hideConfirm = true;
		if (errorCode == ErrCodeType.ErrCodeBan)
		{
			s_BanNetTipVisible = true;
			pageCommonTipParams.closeCallback = () =>
			{
				s_BanNetTipVisible = false;
				closeCallback?.Invoke();
			};
		}
		else
		{
			pageCommonTipParams.closeCallback = closeCallback;
		}
		pageCommonTipParams.cancelCallback = pageCommonTipParams.closeCallback;
		GameUtil.ShowNetCommonTip(pageCommonTipParams);
	}

	private static void OnCDNSendAction()
	{
		NetManager.ShowNetMask("faceImgUpload start");
	}

	private static void OnCDNSuccessAction()
	{
		NetManager.HideNetMask("faceImgUploadSuccess");
	}

	private static void OnCDNFailedAction()
	{
		NetManager.HideNetMask("faceImgUploadFailed");
	}

	private static void ResetKcpLoginLineOrder(LoginData loginData)
	{
		m_KcpLoginLineOrder.Clear();
		m_KcpLoginLineCursor = 0;
		int valueOrDefault = (loginData?.backs?.Count).GetValueOrDefault();
		if (valueOrDefault <= 0)
		{
			return;
		}
		int num = UnityEngine.Random.Range(0, valueOrDefault);
		m_KcpLoginLineOrder.Add(num);
		for (int i = 0; i < valueOrDefault; i++)
		{
			if (i != num)
			{
				m_KcpLoginLineOrder.Add(i);
			}
		}
	}

	private static bool ConnectNextKcpLoginLine(LoginData loginData, string reason)
	{
		if (loginData?.backs == null || m_KcpLoginLineCursor >= m_KcpLoginLineOrder.Count)
		{
			return false;
		}
		int index = m_KcpLoginLineOrder.get_Item(m_KcpLoginLineCursor++);
		ConnectServer(loginData, index);
		return true;
	}

	public static void ReqKcpReconnectLogin(uint ntfSeq)
	{
		if (!NetManager.EnableKcp)
		{
			ReqEnterGame(reconnect: true, ntfSeq);
			return;
		}
		m_KcpPendingReconnectEnterGame = true;
		m_KcpPendingReconnectNtfSeq = ntfSeq;
		StartKcpPreInGameTimeout();
		ReqCSLogin();
	}

	private static void ReqCSLogin()
	{
		if (MJSDKManager.userInfo == null || string.IsNullOrEmpty(MJSDKManager.userInfo.openId))
		{
			HandleKcpLoginFailed(ClientProtocal.ClientCallBackErrorCode, "userInfo is null before CSProtoLogin.");
			return;
		}
		CSLogin cSLogin = ProtoFactory.Get<CSLogin>();
		cSLogin.openId = MJSDKManager.userInfo.openId;
		cSLogin.token = MJSDKManager.userInfo.token ?? string.Empty;
		cSLogin.appVersion = InfoManager.AppVersion;
		MJSDKDeviceInfo deviceInfo = MJSDKManager.GetDeviceInfo();
		cSLogin.deviceId = deviceInfo.device_id ?? string.Empty;
		cSLogin.jobName = InfoManager.JobName;
		cSLogin.buildPipe = InfoManager.BuildPipe.ToString();
		cSLogin.zoneId = (uint)InfoManager.ZoneId;
		if (!string.IsNullOrEmpty(s_ServerToken))
		{
			cSLogin.serverToken = s_ServerToken;
		}
		cSLogin.reconnect = m_KcpPendingReconnectEnterGame;
		cSLogin.gameId = MJSDKManager.GetGameId().ToString();
		cSLogin.channelCode = MJSDKManager.GetChannelCode();
		cSLogin.appId = MJSDKManager.GetAppId().ToString();
		NetManager.SendMessage(CSProtoIDType.CSProtoLogin, cSLogin, null, isMask: false);
	}

	private static void OnReceiveCSProtoLogin(int errCode, object msgdata)
	{
		if (NetManager.EnableKcp)
		{
			if (errCode != 0)
			{
				HandleKcpLoginFailed(errCode, "server returned non-zero code for CSProtoLogin.");
			}
			else if (!(msgdata is SCLogin sCLogin))
			{
				HandleKcpLoginFailed(ClientProtocal.ClientCallBackErrorCode, "SCLogin payload is invalid.");
			}
			else if (sCLogin.guid <= 1)
			{
				HandleKcpLoginFailed(ClientProtocal.ClientCallBackErrorCode, $"invalid SCLogin guid={sCLogin.guid}.");
			}
			else if (NetManager.GetChannel(NetChannel.Main) is MainChannel channel)
			{
				SwitchKcpConvAndEnterGame(channel, sCLogin.guid, sCLogin.sign).Forget();
			}
		}
	}

	private static async UniTaskVoid SwitchKcpConvAndEnterGame(MainChannel channel, uint targetConv, ulong signature)
	{
		if (!channel.SwitchKcpConvSilently(targetConv, signature))
		{
			HandleKcpLoginFailed(ClientProtocal.ClientCallBackErrorCode, $"failed to switch conv to {targetConv}.");
			return;
		}
		StartKcpPreInGameTimeout();
		for (int i = 0; i < 8; i++)
		{
			if (channel.GetKcpConv() == targetConv)
			{
				DoReqEnterGame();
				return;
			}
			await UniTask.Yield(PlayerLoopTiming.Update);
		}
		HandleKcpLoginFailed(ClientProtocal.ClientCallBackErrorCode, $"conv switch timeout, expected={targetConv}, actual={channel.GetKcpConv()}.");
	}

	private static void HandleKcpLoginFailed(int errCode, string reason)
	{
		StopKcpPreInGameTimeout();
		ClearPendingKcpEnterGameState();
		MJLog.LogError("[KCP] CSProtoLogin failed. errCode={0}, reason={1}", errCode, reason, ELogModule.Net);
		NetManager.DisposeSocket();
		NetConnectFailedCallback();
	}

	private static void ClearPendingKcpEnterGameState()
	{
		m_KcpPendingReconnectEnterGame = false;
		m_KcpPendingReconnectNtfSeq = 0u;
	}

	private static string BuildKcpConnectionDiag(MainChannel channel)
	{
		if (channel.Socket == null)
		{
			return $"socket=null, conv={channel.GetKcpConv()}";
		}
		channel.Socket.GetEndpointInfo(out var targetAddress, out var targetPort, out var localEndPoint, out var remoteEndPoint);
		return $"lineAddr={targetAddress}, linePort={targetPort}, socketLocal={localEndPoint}, socketRemote={remoteEndPoint}, conv={channel.GetKcpConv()}";
	}

	private static void StartKcpPreInGameTimeout()
	{
		StopKcpPreInGameTimeout();
		m_KcpPreInGameTimeoutSeconds = 5f;
		m_KcpPreInGameTimeoutTimerId = TimerMgr.instance.Once(OnKcpPreInGameTimeout, m_KcpPreInGameTimeoutSeconds, "KcpPreInGameTimeout");
	}

	public static void StopKcpPreInGameTimeout()
	{
		if (m_KcpPreInGameTimeoutTimerId > 0)
		{
			TimerMgr.instance.Stop(m_KcpPreInGameTimeoutTimerId);
			m_KcpPreInGameTimeoutTimerId = 0;
		}
	}

	private static void OnKcpPreInGameTimeout(float deltaTime)
	{
		m_KcpPreInGameTimeoutTimerId = 0;
		if (!NetManager.EnableKcp || !(NetManager.GetChannel(NetChannel.Main) is MainChannel { GameConnectStatus: not EGameConnectStatus.InGame } mainChannel))
		{
			return;
		}
		if (mainChannel.GameConnectStatus == EGameConnectStatus.Reconnecting)
		{
			ClearPendingKcpEnterGameState();
			mainChannel.Disconnect(isBreak: true);
			return;
		}
		string text = $"timeout before InGame, timeout={m_KcpPreInGameTimeoutSeconds:0.##}s";
		MJLog.LogError("[KCP] login line timeout. attempt={0}/{1}, timeout={2:0.##}s, {3}", m_KcpLoginLineCursor, m_KcpLoginLineOrder.Count, m_KcpPreInGameTimeoutSeconds, BuildKcpConnectionDiag(mainChannel), ELogModule.Login);
		if (!ConnectNextKcpLoginLine(m_LoginData, text))
		{
			FallbackToTcpAfterKcpLinesExhausted(m_LoginData, "all kcp login lines failed, " + text);
		}
	}

	private static void FallbackToTcpAfterKcpLinesExhausted(LoginData loginData, string reason)
	{
		StopKcpPreInGameTimeout();
		ClearPendingKcpEnterGameState();
		if (NetManager.TryFallbackToTcpForCurrentLogin())
		{
			m_KcpLoginLineOrder.Clear();
			m_KcpLoginLineCursor = 0;
			StartTcpLogin(loginData);
		}
	}
}
