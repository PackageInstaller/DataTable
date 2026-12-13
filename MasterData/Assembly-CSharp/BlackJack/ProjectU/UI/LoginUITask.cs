using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.Tools;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.LibClient;
using BlackJack.ProjectU.Misc;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.SDK;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LoginUITask : LoginUITaskBase
{
	private float mfDownloadServerListTime;

	private LoginUIController m_mainCtrl;

	private ServerListUIController m_serverListCtrl;

	private LoginUIQueueUIController m_queueCtrl;

	private LoginAnnouncementUIController m_announcementUICtrl;

	private HeartBeatTask m_heartBeatTask;

	private LoginUIServerInfo.ServerInfo m_currentServerInfo;

	protected bool m_bAgreement = true;

	protected string m_password;

	protected bool m_hasUserSettingChanged;

	protected Coroutine m_downloadServerListCoroutine;

	private Action<bool> m_downloadServerListCB;

	private bool m_isNewRole;

	private static LoginUIServerInfo m_loginUIServerInfo = new LoginUIServerInfo();

	protected bool m_isClearSessionFailed;

	public static int m_serverId = -1;

	public static int m_areaId = -1;

	public static int m_recommendServerIndex = -1;

	private bool m_bFinishShowUI;

	private static bool m_isRecentLoginServerIDInServerlist = true;

	private int m_retryLoginBySessionTokenCount;

	private int m_retryLoginByAuthTokenCount;

	private bool m_ignoreNetworkErrorOnce;

	public static float m_totalRecommandWeight = 0f;

	private static bool m_isReturnToLoginAndSwitchUser = false;

	public static bool m_isReturnToLoginAndLogin = false;

	private static string m_prefKeyForLastLoginServerIP = "LastLoginServerIP";

	private static string m_prefKeyForLastLoginServerPort = "LastLoginServerPort";

	private static string m_prefKeyForAccountName = "AccountName";

	private static string m_prefKeyForAgreementToggle = "AgreementToggle";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[5]
	{
		new LayerDesc
		{
			m_layerName = "LoginUILayer",
			m_layerResPath = ConstDefine.m_loginUIResPathOB1,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "ServerListUILayer",
			m_layerResPath = ConstDefine.m_serverListUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "LoginUIQueueUILayer",
			m_layerResPath = ConstDefine.m_loginQueueResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "AnnouncementUILayer",
			m_layerResPath = ConstDefine.m_annoucementUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "3DLoginLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LoginScene01Series/Maps/LoginScene01_ABS/LoginScene01.unity",
			m_isUILayer = false
		}
	};

	private readonly LayerDesc[] m_layerDescArrayOp = new LayerDesc[4]
	{
		new LayerDesc
		{
			m_layerName = "LoginUILayer",
			m_layerResPath = ConstDefine.m_loginUIResPathOB1,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "ServerListUILayer",
			m_layerResPath = ConstDefine.m_serverListUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "LoginUIQueueUILayer",
			m_layerResPath = ConstDefine.m_loginQueueResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "AnnouncementUILayer",
			m_layerResPath = ConstDefine.m_annoucementUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LoginUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LoginUIController"),
			m_ctrlName = "LoginUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ServerListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ServerListUIController"),
			m_ctrlName = "ServerListUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "LoginUIQueueUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LoginUIQueueUIController"),
			m_ctrlName = "LoginUIQueueUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "AnnouncementUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LoginAnnouncementUIController"),
			m_ctrlName = "LoginAnnouncementUIController"
		}
	};

	private string SessionTokenCacheFileName
	{
		get
		{
			if (string.IsNullOrEmpty(SessionAccountInfo))
			{
				Debug.Log("LoginUITask.SessionTokenCacheFileName.get SessionAccountInfo is null.");
				return string.Empty;
			}
			return $"{Application.persistentDataPath}/SessionToken.{SessionAccountInfo}.txt";
		}
	}

	public string SessionAccountInfo
	{
		get
		{
			LoginUIServerInfo.ServerInfo currentSelectServerInfo = GetCurrentSelectServerInfo();
			if (currentSelectServerInfo == null)
			{
				Debug.Log("LoginUITask.SessionAccountInfo.get GetCurrentSelectServerInfo is null.");
				return null;
			}
			if (Singleton<SDKProxy>.Instance.IsInit)
			{
				return $"{Application.platform}_{Singleton<SDKProxy>.Instance.UserId}_{currentSelectServerInfo.m_serverId}_{currentSelectServerInfo.m_channelId}";
			}
			return $"{m_mainCtrl.GetUserName()}_{currentSelectServerInfo.m_serverId}";
		}
	}

	public static List<LoginUIServerInfo.ServerInfo> ServerList => m_loginUIServerInfo.GetRecommandServerList();

	protected override LayerDesc[] LayerDescArray
	{
		get
		{
			if (!UseMovieOp())
			{
				return m_layerDescArray;
			}
			return m_layerDescArrayOp;
		}
	}

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public LoginUITask(string _1)
		: base(_1)
	{
		InitLocalConfig();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.SDK_INIT_SUCCESS, OnInitSuccess);
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.SDK_INIT_FAIL, OnInitFail);
		Singleton<EventManager>.Instance._0024nNb<List<string>>(EventID.SDK_LOGIN_SUCCESS, OnLoginSuccess);
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.SDK_LOGIN_FAIL, OnLoginFail);
		Singleton<EventManager>.Instance._0024MNb(EventID.LOGINAGENT_SUCCESS, OnLoginAgentSuccess);
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.LOGINAGENT_FAIL, OnLoginAgentFail);
		Singleton<EventManager>.Instance._0024MNb(EventID.SDK_QRCODE_SUCCESS, OnLoginQRSuccess);
		Singleton<EventManager>.Instance._0024MNb(EventID.SDK_QRCODE_FAIL, OnLoginQRFail);
		GetHeartBeatTask()._0024gob();
		Singleton<OpenSceneCreator>.Instance.StopOpScene();
		MessageBox.Close();
		ResourceManager.Instance.EventOnBundleDataVersionMisMatch = OnBundleDataVersionMisMatch;
		Singleton<ProjectUGameStateMachine>.Instance._0024COb(ProjectUGameStateMachine.E_GAMESTATE.E_LOGIN);
		LockUITask.StartTask();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.SDK_INIT_SUCCESS, OnInitSuccess);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_INIT_FAIL, OnInitFail);
		Singleton<EventManager>.Instance._0024PNb<List<string>>(EventID.SDK_LOGIN_SUCCESS, OnLoginSuccess);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_LOGIN_FAIL, OnLoginFail);
		Singleton<EventManager>.Instance._0024pNb(EventID.LOGINAGENT_SUCCESS, OnLoginAgentSuccess);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.LOGINAGENT_FAIL, OnLoginAgentFail);
		Singleton<EventManager>.Instance._0024pNb(EventID.SDK_QRCODE_SUCCESS, OnLoginQRSuccess);
		Singleton<EventManager>.Instance._0024pNb(EventID.SDK_QRCODE_FAIL, OnLoginQRFail);
		base.OnStop();
	}

	private static void OnBundleDataVersionMisMatch()
	{
		CommonUtility.ShowVitalErrorCodeMessageBox(-34, Application.Quit);
	}

	private void InitLocalConfig()
	{
		string text = "";
		text = ((Application.platform == RuntimePlatform.WindowsEditor) ? (Application.persistentDataPath + "/Config_Editor/") : (Application.persistentDataPath + "/Config/"));
		try
		{
			Directory.CreateDirectory(text);
		}
		catch (Exception ex)
		{
			Debug.LogError("InitLocalConfig CreateDirectory Error: " + ex);
		}
		LocalConfig.Instance = new LocalConfig();
		LocalConfig.Instance.SetFileName(text + "Config.txt");
		LocalConfig.Instance.Load();
		LocalConfig.Instance.Apply(_1: true);
		LocalUserConfig.Instance = new LocalUserConfig();
		LocalUserConfig.Instance.SetFileName(text);
		LocalConfig.Instance.SetUserSavePath(text);
		TravelLocalSaveManager.Initialize(text);
		YunShanLocalDataManager.CleanData();
		SouShenLocalDataManager.CleanData();
		FengShenYanYiPlotLocalDataManager.CleanData();
		CharacterUtil.CleanLocalRunningData();
		BattleLocalManager.Instance.SetSaveFolderPathFormat(text);
		BattleLogManager.Instance.Init(text);
		BattleLogManager.Instance.CleanOldLogs();
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_LoginVideoForceChangeFlag);
		if (LocalConfig.Instance.Data.LoginVideoForceChangeFlag != num)
		{
			bool flag = num % 2 == 1;
			LocalConfig.Instance.Data.LoginVideoId = (flag ? 9999999 : 9999997);
			LocalConfig.Instance.Data.LoginVideoForceChangeFlag = num;
			LocalConfig.Instance.Apply();
			LocalConfig.Instance.Save();
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnLoginButtonClick -= OnLoginButtonClick;
			m_mainCtrl.EventOnServerListOpenButtonClick -= OnClickOpenServerListUI;
			m_mainCtrl.EventOnAnnouncementOpenButtonClick -= OnLoginAnnoucementButtonClick;
			m_mainCtrl.EventOnSwitchUserButtonClick -= OnChangeAccountButtonClick;
			m_mainCtrl.EventOnFinishShowUI = null;
			m_mainCtrl.EventOnToggleAgreement = null;
		}
		if (m_serverListCtrl != null)
		{
			m_serverListCtrl.EventOnConfirmButtonClick = null;
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length > 2)
		{
			m_mainCtrl = m_uiCtrlArray[0] as LoginUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnLoginButtonClick += OnLoginButtonClick;
				m_mainCtrl.EventOnServerListOpenButtonClick += OnClickOpenServerListUI;
				m_mainCtrl.EventOnAnnouncementOpenButtonClick += OnLoginAnnoucementButtonClick;
				m_mainCtrl.SetButtonClickListener("m_loginImmediateButton", OnLoginImmediateButtonClick);
				m_mainCtrl.SetButtonClickListener("m_videoSettingBtn", OnVideoSettingClick);
				m_mainCtrl.EventOnSwitchUserButtonClick += OnChangeAccountButtonClick;
				m_mainCtrl.EventOnFinishShowUI = () =>
				{
					m_bFinishShowUI = true;
					EnableUIInput(true, true);
				};
				if (Singleton<SDKProxy>.Instance.GetChannelID() == "2010091001")
				{
					Text component = m_mainCtrl.GetChildByPath("./UnderDescGroup/Text1").GetComponent<Text>();
					string text = component.text.Replace("天津群溢科技", "上海紫灏信息技术");
					text = text.Replace("1063780", "1000346");
					component.text = text;
				}
				m_mainCtrl.ShowAgreementToggle(m_bAgreement);
				m_mainCtrl.EventOnToggleAgreement = () =>
				{
					m_bAgreement = !m_bAgreement;
					m_mainCtrl.ShowAgreementToggle(m_bAgreement);
				};
			}
			m_serverListCtrl = m_uiCtrlArray[1] as ServerListUIController;
			if (m_serverListCtrl != null)
			{
				m_serverListCtrl.gameObject.GetOrAddComponent<LayerLayoutDesc>().Priority = 1;
				m_serverListCtrl.EventOnConfirmButtonClick = OnServerListConfirmButtonClick;
				m_serverListCtrl.gameObject.SetActive(value: false);
			}
			m_queueCtrl = m_uiCtrlArray[2] as LoginUIQueueUIController;
			if (m_queueCtrl != null)
			{
				m_queueCtrl.gameObject.GetOrAddComponent<LayerLayoutDesc>().Priority = 1;
				m_queueCtrl.m_actionOnCancelBtnClicked = OnLoginQueueCancelClick;
				m_queueCtrl.m_actionOnServerBtnClicked = OnLoginQueueServerClick;
				m_queueCtrl.Show(_1: false);
			}
			m_announcementUICtrl = m_uiCtrlArray[3] as LoginAnnouncementUIController;
			if (m_announcementUICtrl != null)
			{
				m_announcementUICtrl.gameObject.GetOrAddComponent<LayerLayoutDesc>().Priority = 2;
				m_announcementUICtrl.SetActiveSafely(_1: false);
			}
		}
		if (m_isReturnToLoginAndSwitchUser)
		{
			m_isReturnToLoginAndSwitchUser = false;
			SwitchUser();
		}
		if (m_isReturnToLoginAndLogin)
		{
			m_isReturnToLoginAndLogin = false;
			Singleton<SDKProxy>.Instance.Login();
		}
	}

	protected override bool IsNeedSelectServer()
	{
		return false;
	}

	protected override string GetLastLoginedServerId()
	{
		return string.Empty;
	}

	protected override void InitServerCtxByServerId(string _1)
	{
	}

	private IEnumerator PlayVideoDelay()
	{
		yield return new WaitForSeconds(0.1f);
		if (UseMovieOp())
		{
			m_mainCtrl.TryPlayVideo();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), _1: true, delegate
			{
				m_bFinishShowUI = true;
			});
		}
		if (SDKHelper.IsUseSdk())
		{
			m_mainCtrl.m_userInput.SetActiveSafely(_1: false);
		}
		LocalConfig.Instance.ApplyVolume(BlackJack.BJFramework.Runtime.AudioType.BGMusic);
		LocalConfig.Instance.ApplyVolume(BlackJack.BJFramework.Runtime.AudioType.Sound);
		LocalConfig.Instance.ApplyVolume(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		AudioPlayUtility.PlayBackGroundMusic(UseMovieOp() ? ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_LoginBGM) : "BGM_Theme_General");
		BattleSceneEclipse.ClearEclipseShader();
		BattleSceneOverlay.ClearSceneColorShader();
		if (UseMovieOp())
		{
			m_corutineHelper.StartCorutine(PlayVideoDelay);
		}
		LoginPostUpdateView();
		if (GMManager.Instance != null)
		{
			GMManager.Instance.mbFirstIn = true;
		}
	}

	protected override void LoginPostUpdateView()
	{
		base.LoginPostUpdateView();
		if (!SDKHelper.IsUseSdk())
		{
			DownloadServerList(false, true);
		}
		else if (Singleton<SDKProxy>.Instance.IsInit && Singleton<SDKProxy>.Instance.meState == SDKProxy.E_STATE.E_LOGIN_AGENT)
		{
			DownloadServerList(true, true);
		}
		if (LoaderUtil.ErrorType != LoaderUtil.ErrType.None)
		{
			LockUITask.ShowLockUI(LockUIType.NetLock, 0f, 86400f);
			GameManager.Instance.StartCorutine(GameManager.Instance.UploadClientLogFile(delegate
			{
				LockUITask.HideLockUI();
			}));
			int num = 0;
			switch (LoaderUtil.ErrorType)
			{
			case LoaderUtil.ErrType.DownLoadError:
				num = -112;
				break;
			case LoaderUtil.ErrType.HybridError:
				num = -113;
				break;
			}
			CommonUtility.ShowVitalErrorCodeMessageBox(num, Application.Quit);
		}
	}

	private void DownloadServerList(bool _1, bool _1, Action _1 = null, Action _1 = null)
	{
		EnableUIInput(_1: false);
		if (_1)
		{
			m_corutineHelper.StartCorutine(DownloadServerList((bool flag) =>
			{
				EnableUIInput(_1: true);
				if (!flag)
				{
					CommonUtility.ShowErrorCodeStringInfo(-99);
				}
				else
				{
					if (m_loginUIServerInfo.IsAllMaintain())
					{
						DownloadAnnounceFile(_1: true);
					}
					Singleton<SDKProxy>.Instance.Event(20);
					if (m_currentServerInfo == null || m_serverId == -1)
					{
						m_currentServerInfo = GetCurrentSelectServerInfo();
					}
					else
					{
						m_currentServerInfo = m_loginUIServerInfo.GetServerInfo(m_serverId);
					}
					m_mainCtrl.SetServerInfo(m_currentServerInfo, m_loginUIServerInfo.GetServerOpen(), m_loginUIServerInfo.GetServerOpenMsg1());
					if (_1 != null)
					{
						_1();
					}
					if (_1)
					{
						FetchRoleList(m_loginUIServerInfo.GetAreaInfo(m_currentServerInfo).m_areaId, Singleton<SDKProxy>.Instance.UserId, Singleton<SDKProxy>.Instance.PlatformName, _1);
					}
				}
			}));
			return;
		}
		m_corutineHelper.StartCorutine(DownloadServerList((bool flag) =>
		{
			EnableUIInput(_1: true);
			if (!flag)
			{
				CommonUtility.ShowErrorCodeStringInfo(-99);
			}
			else
			{
				if (m_loginUIServerInfo.IsAllMaintain())
				{
					DownloadAnnounceFile(_1: true);
				}
				if (m_currentServerInfo == null || m_serverId == -1)
				{
					m_currentServerInfo = GetCurrentSelectServerInfo();
				}
				else
				{
					m_currentServerInfo = m_loginUIServerInfo.GetServerInfo(m_serverId);
				}
				m_mainCtrl.SetServerInfo(m_currentServerInfo, m_loginUIServerInfo.GetServerOpen(), m_loginUIServerInfo.GetServerOpenMsg1());
				string userName = m_mainCtrl.GetUserName();
				if (_1 != null)
				{
					_1();
				}
				if (_1)
				{
					FetchRoleList(m_loginUIServerInfo.GetAreaInfo(m_currentServerInfo).m_areaId, userName, "Self", _1);
				}
			}
		}));
	}

	public float GetDownloadServerListTick()
	{
		return 300f;
	}

	protected override void OnTick()
	{
		if (mfDownloadServerListTime > GetDownloadServerListTick())
		{
			mfDownloadServerListTime = 0f;
			m_corutineHelper.StartCorutine(DownloadServerList(RefreshDonwloadServerListUI));
		}
		else
		{
			mfDownloadServerListTime += Time.deltaTime;
		}
		base.OnTick();
	}

	public void RefreshDonwloadServerListUI(bool _1)
	{
		EnableUIInput(_1: true);
		if (_1)
		{
			m_mainCtrl.SetServerInfo(GetCurrentServerInfo(), m_loginUIServerInfo.GetServerOpen(), m_loginUIServerInfo.GetServerOpenMsg1());
		}
	}

	protected override IEnumerator DownloadServerList(Action<bool> _1)
	{
		m_downloadServerListCB = _1;
		string serverListUrlKey = Singleton<ServerSettingManager>.Instance.ServerListUrlKey;
		HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024Mob(Singleton<ServerSettingManager>.Instance.GetServerSettingInfoValue(serverListUrlKey), 5, _1: true);
		if (httpRequest != null)
		{
			MonoSingleton<HttpManager>.Instance._0024Nob(httpRequest, OnDownloadServerListSuccess, OnDownloadServerListFail);
		}
		else if (m_downloadServerListCB != null)
		{
			m_downloadServerListCB(obj: false);
		}
		yield return null;
	}

	protected void OnClickOpenServerListUI()
	{
		if (!IsUIInputEnable)
		{
			return;
		}
		EnableUIInput(_1: false);
		Singleton<SDKProxy>.Instance.Event(23);
		m_corutineHelper.StartCorutine(DownloadServerList((bool flag) =>
		{
			EnableUIInput(_1: true);
			if (flag)
			{
				List<LoginUIServerInfo.AreaInfo> areaInfoList = m_loginUIServerInfo.GetAreaInfoList();
				if (areaInfoList != null)
				{
					if (m_currentServerInfo == null || m_serverId == -1)
					{
						m_currentServerInfo = GetCurrentSelectServerInfo();
					}
					else
					{
						m_currentServerInfo = m_loginUIServerInfo.GetServerInfo(m_serverId);
					}
					if (m_currentServerInfo != null)
					{
						m_mainCtrl.SetServerInfo(m_currentServerInfo, m_loginUIServerInfo.GetServerOpen(), m_loginUIServerInfo.GetServerOpenMsg1());
						string text = (SDKHelper.IsUseSdk() ? Singleton<SDKProxy>.Instance.PlatformName : "Self");
						string text2 = ((!SDKHelper.IsUseSdk()) ? m_mainCtrl.GetUserName() : (Singleton<SDKProxy>.Instance.IsInit ? Singleton<SDKProxy>.Instance.UserId : ""));
						List<int> list = new List<int>();
						foreach (LoginUIServerInfo.AreaInfo item in areaInfoList)
						{
							list.Add(item.m_areaId);
						}
						FetchRoleList(list, text2, text, ShowServerListUI);
					}
				}
			}
		}));
	}

	protected override void ShowServerListUI()
	{
		if (m_areaId <= 0)
		{
			int areaId = m_loginUIServerInfo.GetAreaInfoList().get_Item(0).m_areaId;
			m_serverListCtrl.SetAreaServerId(areaId, m_serverId);
		}
		else
		{
			m_serverListCtrl.SetAreaServerId(m_areaId, m_serverId);
		}
		m_serverListCtrl.UpdateAreaList(m_loginUIServerInfo);
		m_serverListCtrl.UpdateAndShowServerList(_1: true);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		SceneLayerBase layerByName = GetLayerByName("ServerListUILayer");
		if (layerByName.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(layerByName);
		}
		SceneLayerBase layerByName2 = GetLayerByName("AnnouncementUILayer");
		if (layerByName2.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(layerByName2);
		}
		SceneLayerBase layerByName3 = GetLayerByName("LoginUIQueueUILayer");
		if (layerByName3.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(layerByName3);
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void StartInitSDK()
	{
		Debug.Log("<color=red>StartInitSDK</color>");
		base.StartInitSDK();
		Singleton<SDKProxy>.Instance.Init();
	}

	protected override void StartSDKLogin()
	{
		base.StartSDKLogin();
		Singleton<SDKProxy>.Instance.Login();
	}

	protected override bool IsSDKLogin()
	{
		return base.IsSDKLogin();
	}

	protected void FetchRoleList(int _1, string _1, string _1, Action _1 = null, Action _1 = null)
	{
		LoginUIServerInfo.AreaInfo areaInfo = m_loginUIServerInfo.GetAreaInfo(_1);
		if (areaInfo == null)
		{
			Debug.LogError("FetchRoleList Error: Can't Find Area ID" + _1);
			return;
		}
		string text = string.Format("{0}?{1}={2}&{3}={4}", areaInfo.m_roleListServerUrl, "platformUserId", WWW.EscapeURL(_1), "platformName", WWW.EscapeURL(_1));
		Debug.Log("FecthUserInfo Start: " + text);
		HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024Mob(text, 2);
		EnableUIInput(_1: false);
		LockUITask.ShowLockUI();
		MonoSingleton<HttpManager>.Instance._0024Nob(httpRequest, (UnityWebRequest unityWebRequest) =>
		{
			EnableUIInput(_1: true);
			LockUITask.HideLockUI();
			m_loginUIServerInfo.ParseRoleList(_1, unityWebRequest.downloadHandler.text);
			if (_1 != null)
			{
				_1();
			}
		}, (UnityWebRequest unityWebRequest) =>
		{
			Debug.LogError($"OnFetchUserInfoFail: {unityWebRequest.error}");
			EnableUIInput(_1: true);
			LockUITask.HideLockUI();
			CommonUtility.ShowErrorCodeStringInfo(-37);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	protected void FetchRoleList(List<int> _1, string _1, string _1, Action _1 = null, Action _1 = null)
	{
		int iSuccess = 0;
		int iCount = 0;
		LockUITask.ShowLockUI();
		for (int i = 0; i < _1.Count; i++)
		{
			int areaId = _1.get_Item(i);
			LoginUIServerInfo.AreaInfo areaInfo = m_loginUIServerInfo.GetAreaInfo(areaId);
			if (areaInfo == null)
			{
				Debug.LogError("FetchRoleList Error: Can't Find Area ID" + areaId);
				break;
			}
			string text = string.Format("{0}?{1}={2}&{3}={4}", areaInfo.m_roleListServerUrl, "platformUserId", WWW.EscapeURL(_1), "platformName", WWW.EscapeURL(_1));
			Debug.Log("FecthUserInfo Start: " + text);
			HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024Mob(text, 2);
			EnableUIInput(_1: false);
			MonoSingleton<HttpManager>.Instance._0024Nob(httpRequest, (UnityWebRequest unityWebRequest) =>
			{
				m_loginUIServerInfo.ParseRoleList(areaId, unityWebRequest.downloadHandler.text);
				int num = iCount;
				iCount = num + 1;
				num = iSuccess;
				iSuccess = num + 1;
				Debug.Log($"OnFetchUserInfoSuccess: AreaId:{areaId}, {unityWebRequest.downloadHandler.text}");
				if (iCount == _1.Count)
				{
					EnableUIInput(_1: true);
					LockUITask.HideLockUI();
					if (_1 != null)
					{
						_1();
					}
				}
			}, (UnityWebRequest unityWebRequest) =>
			{
				int num = iCount;
				iCount = num + 1;
				Debug.LogError($"OnFetchUserInfoFail: AreaId:{areaId}, {unityWebRequest.error}");
				if (iCount == _1.Count)
				{
					EnableUIInput(_1: true);
					LockUITask.HideLockUI();
					if (iSuccess == 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(-37);
					}
					if (_1 != null)
					{
						_1();
					}
				}
			});
		}
	}

	private void OnInitSuccess()
	{
		OnSDKInitEnd(true, false);
	}

	private void OnInitFail(string _1)
	{
		Debug.LogError("SDK Init Error" + _1);
		OnSDKInitEnd(false, false);
		MessageBox.Error(-38, () =>
		{
			Singleton<SDKProxy>.Instance.Init();
		});
	}

	private void OnLoginSuccess(List<string> _1)
	{
		OnSDKLoginEnd(_1: true);
		DownloadAnnounceFile(_1: true);
		Singleton<SDKProxy>.Instance.LoginAgent(Singleton<ServerSettingManager>.Instance.GetServerSettingInfoValue(Singleton<ServerSettingManager>.Instance.LoginAgentUrlKey));
		m_mainCtrl.UpdateQrButton();
	}

	private void OnLoginFail(string _1)
	{
		Debug.LogError("SDK Login Error" + _1);
		MessageBox.Error(-38, () =>
		{
			Singleton<SDKProxy>.Instance.Login();
		});
	}

	private void OnLoginAgentSuccess()
	{
		m_authtoken = Singleton<SDKProxy>.Instance.Token;
		m_gameUserId = Singleton<SDKProxy>.Instance.UserId;
		DownloadServerList(true, true);
	}

	private void OnLoginAgentFail(string _1)
	{
		Debug.LogError("SDK Login Agent Error" + _1);
		if (int.TryParse(_1, out var result))
		{
			result += 1000000;
			CommonUtility.ShowErrorCodeStringInfo(result);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(-23);
		}
		DownloadServerList(true, false);
	}

	private void OnLoginAgentSuccessWhenClickLogin()
	{
		m_authtoken = Singleton<SDKProxy>.Instance.Token;
		DownloadServerList(_1: true, _1: true, EnterGame);
	}

	private void OnLoginAgentFailWhenClickLogin(string _1)
	{
		Debug.LogError("SDK Login Agent When Click Login Error" + _1);
		if (int.TryParse(_1, out var result))
		{
			result += 1000000;
			CommonUtility.ShowErrorCodeStringInfo(result);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(-23);
		}
	}

	private void OnLoginQRSuccess()
	{
		Debug.Log("QR Login Success.");
	}

	private void OnLoginQRFail()
	{
		string arg = ConfigDataUtils._0024lGb(-39);
		MessageBox.Show($"{arg} {PDSDK.GetLastErrorMsg()}", null);
		Debug.LogError("QR Login Error." + PDSDK.GetLastErrorMsg());
	}

	private void OnDownloadServerListSuccess(UnityWebRequest _1)
	{
		ParseServerListText(_1.downloadHandler.text);
		if (m_downloadServerListCB != null)
		{
			m_downloadServerListCB(obj: true);
		}
	}

	private void OnDownloadServerListFail(UnityWebRequest _1)
	{
		Debug.LogError("Download server list failed:" + _1.error);
		if (m_downloadServerListCB != null)
		{
			m_downloadServerListCB(obj: false);
		}
		CommonUtility.ShowErrorCodeStringInfo(-21);
	}

	protected override void LaunchEnterGameUIWithGameSettingTokenAndServer()
	{
		GameClientSetting gameClientSetting = GameManager.Instance.GameClientSetting;
		if (string.IsNullOrEmpty(gameClientSetting.LoginSetting.GameServerAddress) || gameClientSetting.LoginSetting.GameServerPort == 0 || string.IsNullOrEmpty(gameClientSetting.LoginSetting.LoginAccount))
		{
			Debug.LogError("setting.GameServerAddress or setting.GameServerPort or setting.LoginAccount error");
			return;
		}
		m_authLoginServerAddress = gameClientSetting.LoginSetting.GameServerAddress;
		m_authLoginServerPort = gameClientSetting.LoginSetting.GameServerPort;
		m_gameUserId = gameClientSetting.LoginSetting.LoginAccount;
		m_authtoken = PlayerContextBase.CreateFakeAuthToken(m_gameUserId, "passwd");
		LaunchEnterGameUI();
	}

	protected override void LaunchEnterGameUIWithUIInputAccountAndServer()
	{
		InitAuthLoginServerInfo();
		LaunchEnterGameUI();
	}

	protected override IEnumerator DownloadGameServerLoginAnnouncement(Action<bool> _1)
	{
		yield return null;
		_1(obj: false);
	}

	protected override void ShowGameServerLoginAnnouncementUI(Action _1 = null)
	{
	}

	protected override void ShowEnterGameUI()
	{
		EnableUIInput(_1: true);
		m_loginTaskState = LoginState.ReadyForEnterGame;
	}

	protected override IEnumerator StartLoginAgentLogin(Action<int, string, string> _1)
	{
		if (_1 != null)
		{
			if (string.IsNullOrEmpty(m_authtoken))
			{
				Debug.LogError("LoginUITask.StartLoginAgentLogin m_authtoken is empty.");
				yield break;
			}
			m_loginTaskState = LoginState.StartLoginAgentLogin;
			_1(0, m_gameUserId, m_authtoken);
		}
	}

	protected override void StartAuthLogin()
	{
		Debug.Log("StartAuthLogin");
		base.StartAuthLogin();
	}

	protected override bool OnLoginByAuthTokenAck(int _1, string _1, bool _1)
	{
		bool flag = base.OnLoginByAuthTokenAck(_1, _1, _1);
		EnableUIInput(_1: true);
		LockUITask.HideLockUI();
		if (flag)
		{
			m_ignoreNetworkErrorOnce = true;
			return flag;
		}
		Debug.LogError("LoginUITask.OnLoginByAuthTokenAck error: " + _1);
		switch (_1)
		{
		case -6:
			CommonUtility.ShowErrorCodeMessageBox(-25, null);
			return flag;
		case -9:
			ShowBanMessageBox();
			return flag;
		case -10:
			CommonUtility.ShowErrorCodeMessageBox(-27, null);
			return flag;
		case -11:
			EnableUIInput(_1: false);
			Singleton<SDKProxy>.Instance.LoginAgentWithCB(Singleton<ServerSettingManager>.Instance.GetServerSettingInfoValue(Singleton<ServerSettingManager>.Instance.LoginAgentUrlKey), () =>
			{
				EnableUIInput(_1: true);
				m_authtoken = Singleton<SDKProxy>.Instance.Token;
				DownloadServerList(_1: true, _1: true, EnterGame);
			}, () =>
			{
				EnableUIInput(_1: true);
			});
			break;
		}
		return flag;
	}

	protected override bool OnLoginBySessionTokenAck(int _1)
	{
		bool flag = base.OnLoginBySessionTokenAck(_1);
		if (flag)
		{
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
			{
				SaveSessionTokenCache(projectUPlayerContext.GetSessionTokenWithOutLoginQueueAuth());
			}
			LocalConfig.Instance.AddRecentLoginServerId(m_serverId);
			SaveLoginInfo();
			GetHeartBeatTask()._0024Fob();
		}
		else
		{
			Debug.LogError("LoginUITask.OnLoginBySessionTokenAck error: " + _1);
			ClearSessionTokenCache();
			switch (_1)
			{
			case -6:
				CommonUtility.ShowErrorCodeMessageBox(-25, null);
				break;
			case -7:
				ShowBanMessageBox();
				break;
			case -10:
				CommonUtility.ShowErrorCodeMessageBox(-27, null);
				break;
			default:
				if (m_retryLoginBySessionTokenCount == 0)
				{
					m_retryLoginBySessionTokenCount++;
					m_corutineHelper.StartCorutine(LoginBySessionTokenAgain);
				}
				else if (m_retryLoginBySessionTokenCount == 1)
				{
					m_retryLoginBySessionTokenCount = 0;
				}
				break;
			}
		}
		LockUITask.HideLockUI();
		return flag;
	}

	private IEnumerator LoginBySessionTokenAgain()
	{
		yield return new WaitForSeconds(0.25f);
		Debug.LogWarning("LoginUITask.LoginBySessionTokenAgain");
		EnterGame();
	}

	private IEnumerator LoginByAuthTokenAgain()
	{
		yield return new WaitForSeconds(0.25f);
		Debug.LogWarning("LoginUITask.LoginByAuthTokenAgain");
		EnterGame();
	}

	protected override void OnConfigDataMd5InfoNtf(string _1, string _1, string _1)
	{
		base.OnConfigDataMd5InfoNtf(_1, _1, _1);
		_ = GameManager.Instance.GameClientSetting.ConfigDataSetting.ConfigDataAllowMD5NotMach;
	}

	protected override void OnDownloadGameServerLoginAnnouncementEnd(bool _1)
	{
	}

	protected override void OnPlayerInfoInitEnd()
	{
		Debug.Log("OnPlayerInfoInitEnd");
		m_loginTaskState = LoginState.ReadyForCharacterUI;
		if (Singleton<SDKProxy>.Instance.IsInit)
		{
			if (m_isNewRole)
			{
				Singleton<SDKProxy>.Instance.DoSetExtData(Singleton<SDKProxy>.Instance.GetStartGameOrCreateRoleJsonString(GetCurrentPlayerServerInfo(), 0), "CreateRole");
			}
			Singleton<SDKProxy>.Instance.StartGame(Singleton<SDKProxy>.Instance.GetStartGameOrCreateRoleJsonString(GetCurrentPlayerServerInfo(), 0));
			ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
			projectUPlayerContext.SendPushInfoInitReq(Singleton<SDKProxy>.Instance.SDKDeviceType(), Singleton<SDKProxy>.Instance.GetChannelID(), Singleton<SDKProxy>.Instance.GetPushToken());
			Singleton<SDKProxy>.Instance.DoBindPushAccount(projectUPlayerContext.GamePlayer._0024PeD());
			GameDoPay.PDSDKRequestGoods();
		}
		LauncheMainUI();
		AudioPlayUtility.PlaySoundIndependently("UI_Login_Succeed");
	}

	protected override void StartPlayerInfoInitReq()
	{
		Debug.Log("StartPlayerInfoInitReq");
		m_loginTaskState = LoginState.StartPlayerInfoInit;
		PlayerInfoInitReqNetTask playerInfoInitReqNetTask = new PlayerInfoInitReqNetTask();
		playerInfoInitReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is PlayerInfoInitReqNetTask { ReqResultState: var reqResultState })
			{
				switch (reqResultState)
				{
				case PlayerInfoInitReqNetTask.ResultState.CreateCharacter:
					m_loginTaskState = LoginState.ReadyForCharacterUI;
					SendCreateCharacterReq();
					break;
				case PlayerInfoInitReqNetTask.ResultState.InitEnd:
					OnPlayerInfoInitEnd();
					break;
				}
			}
		};
		playerInfoInitReqNetTask.Start();
	}

	protected override void LauncheMainUI()
	{
		m_corutineHelper.StartCorutine(LaunchMainUICoroutine);
	}

	private IEnumerator LaunchMainUICoroutine()
	{
		CommonUITask commonUITask = CommonUITask.StartTask();
		Singleton<GuideManager>.CreateInstance();
		Singleton<RedPointSystem>.CreateInstance();
		Singleton<RedPointListener>.CreateInstance();
		Singleton<UICameraManager>.CreateInstance();
		BattleLocalManager.Instance.UpdateUserId();
		LocalUserConfig.Instance.UpdateUserId();
		LocalUserConfig.Instance.Load();
		Singleton<LocalUserRuntimeDataManager>.Instance.Clear();
		if (LocalUserConfig.Instance.Data.SpeedUp == 0)
		{
			Singleton<TimeScaleManager>.Instance.ResetStaticTimeScale(ETimeScaleId.Global);
		}
		else
		{
			Singleton<TimeScaleManager>.Instance.SetStaticTimeScale(ETimeScaleId.Global, (float)ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_PlayerSettingGlobalSpeedUp) / 1000f);
		}
		yield return WaitUITask._0024atb(commonUITask, WaitUITaskNtfType.LoadComplete);
		LockUITask.HideLockUI();
		Stop();
		new TeamInfoGetNetTask().Start(EnterMap);
	}

	public void PreEnterMap()
	{
		Singleton<QualityManager>.Instance._0024YOb(Singleton<QualityManager>.Instance.CurrentQuality);
	}

	private void EnterMap()
	{
		PreEnterMap();
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		projectUPlayerContext.SendPeakArenaPlayOffInfoGetReq();
		Debug.Log("[Login] BattleType: " + projectUPlayerContext.GamePlayer._0024gfd());
		if (!projectUPlayerContext.GamePlayer._0024LrD(WorldMapUtil.GetFirstWayPointEventId()))
		{
			if (PlayerPrefs.GetInt($"NeedPlayOpening_{projectUPlayerContext.GamePlayer._0024PeD()}", 0) > 0)
			{
				Debug.Log("[Login]EnterOpenScene");
				Singleton<OpenSceneCreator>.Instance.EnterOpenScene(20100100);
			}
			else
			{
				Debug.Log("[Login]StartFirstWayPointEvent");
				CommonUITask.Instance.StartFirstWayPointEvent();
			}
		}
		else if (projectUPlayerContext.GamePlayer._0024Sfd())
		{
			CheckPVPReconnect();
		}
		else if (projectUPlayerContext.GamePlayer._0024gfd() != BattleType.BattleType_None)
		{
			bool flag = false;
			if (BattleLocalManager.Instance.NeedReconnectBattle())
			{
				BattleLocal battleLocal = BattleLocalManager.Instance.LoadFromLocal();
				if (projectUPlayerContext.GamePlayer._0024gfd() != battleLocal.m_battleType)
				{
					Debug.Log("[Login]Reconnect Battle Failed: Wrong BattleType");
				}
				else if (projectUPlayerContext.GamePlayer._0024ifd() != battleLocal.m_battleRecord.m_randomSeed)
				{
					Debug.Log("[Login]Reconnect Battle Failed: Wrong RandomSeed");
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				Debug.Log("[Login]Reconnect Battle Failed: NeedReconnectBattle is False");
			}
			if (flag)
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_AskReconnectBattle), OnReconnect, OnCancleReconnect);
			}
			else
			{
				OnCancleReconnect();
			}
		}
		else
		{
			EnterCamp();
		}
	}

	private void EnterCamp()
	{
		BattleStaticVar.achievementBattleSceneId = 0;
		if (GameStaticVar.gamePlayer._0024zXd() != null)
		{
			CommonUITask.Instance.EnterWorldMap(0, 0, _1: false, () =>
			{
				UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(new UIIntentReturnable(null, typeof(WorldMapUITask).Name), typeof(UnchartedUITask).Name);
				uIIntentReturnable.SetParam("topType", SecretsTopType.SecretsTopType_Daily);
				TeamReadyUITask.StartTask(uIIntentReturnable, GameStaticVar.gamePlayer._0024zXd());
			});
		}
		else
		{
			CommonUITask.Instance.EnterCamp();
		}
	}

	private void CheckPVPReconnect()
	{
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		if (!projectUPlayerContext.GamePlayer._0024Sfd())
		{
			return;
		}
		ulong num = projectUPlayerContext.GamePlayer._0024Rfd();
		Debug.Log("[Login] CheckPVPReconnect IsPVPFighting GameSessionId:" + num);
		SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask = new SendGameSessionInitInfoGetReqNetTask(num);
		sendGameSessionInitInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask2))
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask == null");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask.IsNetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.Result == 0)
			{
				Debug.Log("[Login]StartBattleByGameSession Of PVP");
				StartBattleByGameSession(_1: true);
			}
		};
		sendGameSessionInitInfoGetReqNetTask.Start();
	}

	private void OnReconnect()
	{
		BattleLocal battleLocal = BattleLocalManager.Instance.LoadFromLocal();
		BattleReplayContext battleReplayContext = new BattleReplayContext();
		battleReplayContext.battleRecord = battleLocal.m_battleRecord;
		battleReplayContext.skipDialog = false;
		battleReplayContext.skipPreCutScene = true;
		battleReplayContext.skipPostCutScene = false;
		battleReplayContext.battleSceneId = battleLocal.m_battleRecord.m_battleSceneId;
		battleReplayContext.battleType = battleLocal.m_battleType;
		if (battleLocal.m_arenaLocalParams != null)
		{
			battleReplayContext.isAutoBattle = battleLocal.m_arenaLocalParams.m_isAutoBattle;
			battleReplayContext.arenaBattleId = battleLocal.m_arenaLocalParams.m_arenaBattleId;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleReplayContext.battleSceneId);
		if (configDataBattleSceneInfo != null && configDataBattleSceneInfo.IsSkipBattle)
		{
			Debug.Log("[Login] StartBattle IsSkipBattle");
			StartBattleByBattleSceneId(battleReplayContext.battleSceneId);
		}
		else if (Singleton<GuideManager>.Instance.NeedRestartBattleSceneGuide(battleReplayContext.battleSceneId))
		{
			Debug.Log("[Login] StartBattle NeedRestartBattleSceneGuide");
			StartBattleByBattleSceneId(battleReplayContext.battleSceneId);
		}
		else if (battleReplayContext.battleType == BattleType.BattleType_ArenaAttack)
		{
			battleReplayContext.needRestart = battleReplayContext.battleRecord.m_playerFormationList.Count == 0 || battleReplayContext.battleRecord.m_battleState <= 4;
			HandleReconnect(battleReplayContext);
		}
		else
		{
			battleReplayContext.needRestart = battleReplayContext.battleRecord.m_battleState != 5;
			HandleReconnect(battleReplayContext);
		}
	}

	private void OnCancleReconnect()
	{
		Debug.Log("[Login] DelFromLocal By OnCancelReconnect");
		BattleLocalManager.Instance.DelFromLocal();
		HappeningManager.SetOncePerformanceEnable(_1: false);
		ProjectUPlayerContext obj = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		obj.SendBattleCancelReq();
		if (obj.GamePlayer._0024LrD(WorldMapUtil.GetFirstWayPointEventId()))
		{
			EnterCamp();
		}
		else
		{
			CommonUITask.Instance.StartFirstWayPointEvent();
		}
		CommonUtility.SetReconnectBattleId(0);
	}

	private void HandleReconnect(BattleReplayContext _1)
	{
		int reconnectBattleId = CommonUtility.GetReconnectBattleId();
		bool isNoneBefore = GameStaticVar.gamePlayer._0024gfd() == BattleType.BattleType_None;
		if (reconnectBattleId == _1.battleSceneId)
		{
			int reconnectBattleCount = CommonUtility.GetReconnectBattleCount();
			if (reconnectBattleCount >= 2)
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_QTryAgainReconnectAfterMultipleFailures), () =>
				{
					if (isNoneBefore || GameStaticVar.gamePlayer._0024gfd() != BattleType.BattleType_None)
					{
						Debug.Log("[Login] StartBattle HandleReconnect 1");
						StartBattleByReplayContext(_1, _1: true);
					}
					else
					{
						Debug.Log("[Login] Reconnect Battle Failed: BattleType Change to None During Handling Reconnect");
						OnCancleReconnect();
					}
				}, () =>
				{
					BattleLocalManager.Instance.DelFromLocal();
					LockUITask.ShowLockUI();
					Debug.Log("[Login]Reconnect Battle Failed: Cancel Reconnect Multiple");
					GameManager.Instance.StartCorutine(GameManager.Instance.UploadClientLogFile(delegate
					{
						LockUITask.HideLockUI();
						OnCancleReconnect();
					}));
				});
			}
			else
			{
				Debug.Log("[Login] StartBattle HandleReconnect 2");
				CommonUtility.SetReconnectBattleCount(reconnectBattleCount + 1);
				StartBattleByReplayContext(_1, _1: true);
			}
		}
		else
		{
			Debug.Log("[Login] StartBattle HandleReconnect 3");
			CommonUtility.SetReconnectBattleId(_1.battleSceneId);
			CommonUtility.SetReconnectBattleCount(1);
			StartBattleByReplayContext(_1, _1: true);
		}
	}

	private void StartBattleByBattleSceneId(int _1)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, _1, false))
		{
			Debug.Log("[Login] Reconnect Battle Failed: GMTClose");
			OnCancleReconnect();
		}
		else
		{
			Singleton<BattleManager>.Instance.StartBattle(_1);
		}
	}

	private void StartBattleByReplayContext(BattleReplayContext _1, bool _1)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, _1.battleSceneId, false))
		{
			Debug.Log("[Login] Reconnect Battle Failed: GMTClose");
			OnCancleReconnect();
		}
		else
		{
			Singleton<BattleManager>.Instance.StartBattle(_1, _1);
		}
	}

	private void StartBattleByGameSession(bool _1 = false)
	{
		Singleton<BattleManager>.Instance.StartBattleByGameSession(_1);
	}

	protected void LaunchCharacterUI(string _1)
	{
		Pause();
		UIIntentCustom uIIntentCustom = new UIIntentCustom("CharacterUITask", _1);
		uIIntentCustom.SetParam("UserID", m_gameUserId);
		if (UIManager.Instance.StartUITask(uIIntentCustom) == null)
		{
			Debug.Log("CharacterUITask start fail");
		}
	}

	protected override void OnWaitingMsgAckOutTime()
	{
		EnableUIInput(_1: true);
		CommonUtility.ShowErrorCodeMessageBox(-99, null);
		Debug.LogError("OnWaitingMsgAckOutTime:");
		RetryLoginForDynamicServer();
	}

	private void RetryLoginForDynamicServer()
	{
		if (m_currentServerInfo != null && m_currentServerInfo.IsDynamicServer() && m_loginTaskState == LoginState.StartSessionLogin)
		{
			ClearSessionTokenCache();
			Debug.Log("RetryLoginForDynamicServer");
			EnterGameInternal();
		}
	}

	public static LoginUITask StartLoginUITask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LoginUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LoginUITask;
	}

	public static List<LoginUIServerInfo.ServerInfo> GetRecentLoginServerList()
	{
		List<LoginUIServerInfo.ServerInfo> list = new List<LoginUIServerInfo.ServerInfo>();
		if (LocalConfig.Instance.Data.RecentLoginServerIDs == null)
		{
			return list;
		}
		m_isRecentLoginServerIDInServerlist = true;
		int[] recentLoginServerIDs = LocalConfig.Instance.Data.RecentLoginServerIDs;
		foreach (int num in recentLoginServerIDs)
		{
			LoginUIServerInfo.ServerInfo serverInfo = m_loginUIServerInfo.GetServerInfo(num);
			if (serverInfo == null)
			{
				m_isRecentLoginServerIDInServerlist = false;
			}
			else
			{
				list.Add(serverInfo);
			}
		}
		return list;
	}

	public static int RecommendServerIndex(List<LoginUIServerInfo.ServerInfo> _1)
	{
		if (_1.Count == 0)
		{
			m_recommendServerIndex = -1;
			Debug.LogError("LoginUITask.RecommendServerID m_serverList.Count==0");
			return -1;
		}
		if (m_recommendServerIndex >= 0 && m_recommendServerIndex < _1.Count)
		{
			return m_recommendServerIndex;
		}
		float num = UnityEngine.Random.Range(0f, m_totalRecommandWeight);
		for (int i = 0; i < _1.Count; i++)
		{
			LoginUIServerInfo.ServerInfo serverInfo = _1.get_Item(i);
			if (!((float)serverInfo.m_recommendWeight < 0.0001f))
			{
				num -= (float)serverInfo.m_recommendWeight;
				if (num < 0.0001f)
				{
					m_recommendServerIndex = i;
					return i;
				}
			}
		}
		m_recommendServerIndex = 0;
		return 0;
	}

	public static LoginUIServerInfo.ServerInfo GetCurrentSelectServerInfo()
	{
		if (m_serverId >= 0)
		{
			LoginUIServerInfo.ServerInfo serverInfo = m_loginUIServerInfo.GetServerInfo(m_serverId);
			if (serverInfo != null)
			{
				SetAreaId(serverInfo);
				Debug.Log($"[Login] Current Area Id:{m_areaId} Server id: {m_serverId}");
				return serverInfo;
			}
		}
		List<LoginUIServerInfo.ServerInfo> recentLoginServerList = GetRecentLoginServerList();
		if (recentLoginServerList.Count > 0)
		{
			m_serverId = recentLoginServerList.get_Item(0).GetServerId();
			SetAreaId(recentLoginServerList.get_Item(0));
			Debug.Log($"[Login] Current Area Id:{m_areaId} Server id: {m_serverId}");
			return recentLoginServerList.get_Item(0);
		}
		List<LoginUIServerInfo.ServerInfo> recommandServerList = m_loginUIServerInfo.GetRecommandServerList();
		if (recommandServerList.Count > 0)
		{
			m_totalRecommandWeight = 0f;
			foreach (LoginUIServerInfo.ServerInfo item in recommandServerList)
			{
				m_totalRecommandWeight += item.m_recommendWeight;
			}
			int num = RecommendServerIndex(recommandServerList);
			if (num >= 0)
			{
				LoginUIServerInfo.ServerInfo serverInfo2 = m_loginUIServerInfo.GetRecommandServerList().get_Item(num);
				m_serverId = serverInfo2.GetServerId();
				SetAreaId(serverInfo2);
				Debug.Log($"[Login] Current Area Id:{m_areaId} Server id: {m_serverId}");
				return serverInfo2;
			}
		}
		return null;
	}

	public static LoginUIServerInfo.ServerInfo GetCurrentServerInfo()
	{
		if (m_serverId >= 0)
		{
			LoginUIServerInfo.ServerInfo serverInfo = m_loginUIServerInfo.GetServerInfo(m_serverId);
			if (serverInfo != null)
			{
				SetAreaId(serverInfo);
				Debug.Log($"[Login] Current Area Id:{m_areaId} Server id: {m_serverId}");
				return serverInfo;
			}
		}
		return null;
	}

	public static LoginUIServerInfo.ServerInfo GetCurrentPlayerServerInfo()
	{
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext)
		{
			int result = 0;
			if (int.TryParse(projectUPlayerContext.ServerId, out result))
			{
				LoginUIServerInfo.ServerInfo serverInfo = m_loginUIServerInfo.GetServerInfo(result);
				if (serverInfo != null)
				{
					Debug.Log($"[Login] GetCurrentPlayerServerInfo Current  Server id: {result}");
					return serverInfo;
				}
			}
		}
		return null;
	}

	protected override void OnGameServerConnected()
	{
	}

	protected override void OnGameServerNetworkError()
	{
		if (m_retryLoginBySessionTokenCount <= 0)
		{
			if (m_ignoreNetworkErrorOnce)
			{
				m_ignoreNetworkErrorOnce = false;
				return;
			}
			CommonUtility.ShowErrorCodeStringInfo(-99);
			LockUITask.HideLockUI();
			EnableUIInput(_1: true);
		}
	}

	private void OnLoginButtonClick()
	{
		if (!IsUIInputEnable || !m_bFinishShowUI)
		{
			return;
		}
		if (SDKHelper.IsUseSdk() && !Singleton<SDKProxy>.Instance.IsLoginAgent)
		{
			EnableUIInput(_1: false);
			Singleton<SDKProxy>.Instance.LoginAgentWithCB(Singleton<ServerSettingManager>.Instance.GetServerSettingInfoValue(Singleton<ServerSettingManager>.Instance.LoginAgentUrlKey), () =>
			{
				EnableUIInput(_1: true);
				m_authtoken = Singleton<SDKProxy>.Instance.Token;
				DownloadServerList(_1: true, _1: true, EnterGame);
			}, () =>
			{
				EnableUIInput(_1: true);
			});
		}
		else if (m_currentServerInfo == null || m_currentServerInfo.GetState() == LoginUIServerInfo.ServerInfo.State.Maintain)
		{
			DownloadServerList(SDKHelper.IsUseSdk(), _1: false, null, EnterGame);
		}
		else if (!m_bAgreement)
		{
			CommonUtility.ShowErrorCodeStringInfo(-36);
		}
		else
		{
			EnterGame();
		}
	}

	private void SwitchUser()
	{
		if (Singleton<SDKProxy>.Instance.IsInit)
		{
			m_corutineHelper.StartCorutine(Singleton<SDKProxy>.Instance.SwitchUser());
		}
	}

	public static void ReturnToLoginAndSwitchUser()
	{
		TaskManager.Instance.FindTaskByName<HeartBeatTask>("HeartBeatTask")._0024gob();
		m_isReturnToLoginAndSwitchUser = true;
		GameManager.Instance.Return2Login(_1: true);
	}

	public void DelaySecondsToEnterGame(float _1)
	{
		Singleton<TimerManager>.Instance.Start(_1, EnterGame);
	}

	private void OnLoginImmediateButtonClick(UIControllerBase _1)
	{
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LoginTip1));
	}

	private void OnServerListConfirmButtonClick(int _1, int _1)
	{
		m_serverId = _1;
		m_areaId = _1;
		m_currentServerInfo = m_loginUIServerInfo.GetServerInfo(_1);
		m_mainCtrl.SetServerInfo(m_currentServerInfo, m_loginUIServerInfo.GetServerOpen(), m_loginUIServerInfo.GetServerOpenMsg1());
		LoginQueueTask._0024Jvb()._0024pvb(m_currentServerInfo.m_channelId.ToString());
	}

	private void OnLoginQueueCancelClick()
	{
		LoginQueueTask._0024Jvb()._0024Ovb();
	}

	private void OnLoginQueueServerClick()
	{
		OnClickOpenServerListUI();
	}

	private void OnMovieButtonClick(UIControllerBase _1)
	{
	}

	private void OnRetryConnectButtonClick(UIControllerBase _1)
	{
		Debug.Log("OnRetryConnectButtonClick(UIControllerBase controllerBase)");
	}

	private void EnterGame()
	{
		if (m_currentServerInfo == null)
		{
			CommonUtility.ShowErrorCodeStringInfo(-20);
			Debug.LogError("[UIInput]m_currentServerInfo is null!!");
			return;
		}
		LoginUIServerInfo.AreaInfo areaInfo = m_loginUIServerInfo.GetAreaInfo(m_currentServerInfo);
		if (LoginQueueTask._0024Jvb()._0024Nvb(areaInfo, m_currentServerInfo.GetServerId()))
		{
			LoginQueueTask._0024Jvb()._0024ovb(areaInfo.m_loginQueueServerUrl, m_currentServerInfo.m_channelId.ToString(), SDKHelper.IsUseSdk() ? Singleton<SDKProxy>.Instance.PlatformName : "Self", SDKHelper.IsUseSdk() ? Singleton<SDKProxy>.Instance.UserId : m_mainCtrl.GetUserName(), EnterGameInternal);
		}
		else
		{
			EnterGameInternal();
		}
	}

	private void EnterGameInternal()
	{
		Debug.LogWarningFormat("[Login] OnLoginButtonClick: Name: {0} IP: {1} port:{2} ChannelID:{3} dynamicServerName={4}", m_currentServerInfo.m_serverName, m_currentServerInfo.m_dispatchServerIp, m_currentServerInfo.GetPort(), m_currentServerInfo.m_channelId, m_currentServerInfo.m_dynamicServerName);
		Singleton<SDKProxy>.Instance.Event(25, $"{{\" serverid \":\"{m_currentServerInfo.m_channelId}\"}}");
		m_isNewRole = false;
		string sessionTokenCache = GetSessionTokenCache();
		m_loginChannelId = m_currentServerInfo.m_channelId;
		m_bornChannelId = m_currentServerInfo.m_bornChannelId;
		m_ecId = Singleton<SDKProxy>.Instance.GetOperatorData();
		m_authLoginServerDomain = m_currentServerInfo.m_serverDomain;
		if (m_currentServerInfo.IsDynamicServer())
		{
			TryFetchDynamicServerInfo(m_currentServerInfo);
			return;
		}
		m_authLoginServerAddress = m_currentServerInfo.m_dispatchServerIp;
		m_authLoginServerPort = m_currentServerInfo.GetPort();
		if (IsSessionTokenValid(sessionTokenCache) && !m_isClearSessionFailed)
		{
			m_lastSessionToken = sessionTokenCache;
			StartSessionLogin();
		}
		else
		{
			ClearSessionTokenCache();
			LoginInternal();
		}
	}

	private void TryFetchDynamicServerInfo(LoginUIServerInfo.ServerInfo _1)
	{
		if (_1 == null || string.IsNullOrEmpty(_1.m_dynamicServerName))
		{
			return;
		}
		LoginUIServerInfo.AreaInfo areaInfo = m_loginUIServerInfo.GetAreaInfo(_1);
		if (areaInfo == null || string.IsNullOrEmpty(areaInfo.m_dynamicServerFetchUrl))
		{
			return;
		}
		string fullUrl = areaInfo.m_dynamicServerFetchUrl + _1.m_dynamicServerName;
		Debug.Log($"LoginUITask.TryFetchDynamicServerInfo start, url={fullUrl}");
		HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024Mob(fullUrl, 10);
		EnableUIInput(false, false);
		MonoSingleton<HttpManager>.Instance._0024Nob(httpRequest, (UnityWebRequest unityWebRequest) =>
		{
			Debug.Log($"TryFetchDynamicServerInfo text={unityWebRequest.downloadHandler.text}");
			LoginUIServerInfo.DynamicServerInfo dynamicServerInfo = JsonConvert.DeserializeObject<LoginUIServerInfo.DynamicServerInfo>(unityWebRequest.downloadHandler.text);
			if (dynamicServerInfo != null && dynamicServerInfo.result > -1 && dynamicServerInfo.data != null)
			{
				m_currentServerInfo.m_dispatchServerIp = dynamicServerInfo.data.ip;
				m_currentServerInfo.m_dispatchServerPort = dynamicServerInfo.data.dispatchPort.ToString();
				m_currentServerInfo.m_serverDomain = "";
				m_authLoginServerAddress = m_currentServerInfo.m_dispatchServerIp;
				m_authLoginServerPort = m_currentServerInfo.GetPort();
				m_authLoginServerDomain = "";
				Debug.Log($"TryFetchDynamicServerInfo ServerName={_1.m_dynamicServerName}, ip={m_currentServerInfo.m_dispatchServerIp} port={m_currentServerInfo.m_dispatchServerPort}");
				string sessionTokenCache = GetSessionTokenCache();
				if (IsSessionTokenValid(sessionTokenCache) && !m_isClearSessionFailed)
				{
					m_lastSessionToken = sessionTokenCache;
					StartSessionLogin();
				}
				else
				{
					ClearSessionTokenCache();
					LoginInternal();
				}
			}
			else
			{
				string text = $"Not Available serverName: {_1.m_dynamicServerName}";
				Debug.LogError($"LoginUITask.TryFetchDynamicServerInfo: {text}");
				MessageBox.Show(text, null);
			}
			EnableUIInput(true, true);
		}, delegate
		{
			string text = $"Not Available url: {fullUrl}";
			Debug.LogError($"LoginUITask.TryFetchDynamicServerInfo: {text}");
			MessageBox.Show(text, null);
			EnableUIInput(true, true);
		});
	}

	protected override void StartSessionLogin()
	{
		if (!IsServerOpen() && !m_loginUIServerInfo.GetPrivilegeUserList().Contains(m_gameUserId))
		{
			MessageBox.Show(GetServerOpenMsg2(), null);
			return;
		}
		if (m_currentServerInfo.GetState() == LoginUIServerInfo.ServerInfo.State.Maintain && !m_loginUIServerInfo.GetPrivilegeUserList().Contains(m_gameUserId))
		{
			DownloadAnnounceFile(_1: true);
			CommonUtility.ShowErrorCodeStringInfo(-23);
			return;
		}
		Debug.Log("StartSessionLogin");
		EnableUIInput(_1: false);
		LockUITask.ShowLockUI();
		base.StartSessionLogin();
		ProjectUPlayerContext obj = ((ProjectUGameManager)GameManager.Instance).PlayerContext as ProjectUPlayerContext;
		obj.ServerId = m_currentServerInfo.m_serverId;
		obj.ChannelId = m_currentServerInfo.m_channelId;
		if (m_loginUIServerInfo != null)
		{
			LoginUIServerInfo.AreaInfo areaInfo = m_loginUIServerInfo.GetAreaInfo(m_currentServerInfo);
			if (areaInfo != null && areaInfo.m_areaId != m_areaId)
			{
				m_areaId = areaInfo.m_areaId;
				Debug.LogError("Area ID不匹配，有地方出错了.");
			}
		}
		obj.AreaId = m_areaId;
	}

	private void LoginInternal()
	{
		Debug.Log("LoginInternal");
		if (Singleton<SDKProxy>.Instance.IsInit)
		{
			m_gameUserId = Singleton<SDKProxy>.Instance.UserId;
			m_authtoken = Singleton<SDKProxy>.Instance.Token;
		}
		else if (!IsEditorTestLogin())
		{
			if (m_currentServerInfo == null)
			{
				Debug.LogError("[UIInput]请选择服务器");
				return;
			}
			m_gameUserId = m_mainCtrl.GetUserName();
			LoginSettings loginSetting = GameManager.Instance.GameClientSetting.LoginSetting;
			if (string.IsNullOrEmpty(m_gameUserId))
			{
				m_gameUserId = loginSetting.LoginAccount;
			}
			m_authtoken = PlayerContextBase.CreateFakeAuthToken(m_gameUserId, m_password);
		}
		if (string.IsNullOrEmpty(m_gameUserId) || string.IsNullOrEmpty(m_authtoken))
		{
			CommonUtility.ShowErrorCodeStringInfo(-9);
			return;
		}
		if (!IsServerOpen() && !m_loginUIServerInfo.GetPrivilegeUserList().Contains(m_gameUserId))
		{
			MessageBox.Show(GetServerOpenMsg2(), null);
			return;
		}
		if (m_currentServerInfo.GetState() == LoginUIServerInfo.ServerInfo.State.Maintain && !m_loginUIServerInfo.GetPrivilegeUserList().Contains(m_gameUserId))
		{
			DownloadAnnounceFile(_1: true);
			CommonUtility.ShowErrorCodeStringInfo(-23);
			return;
		}
		ProjectUPlayerContext obj = ((ProjectUGameManager)GameManager.Instance).PlayerContext as ProjectUPlayerContext;
		obj.ServerId = m_currentServerInfo.m_serverId;
		obj.ChannelId = m_currentServerInfo.m_channelId;
		if (m_loginUIServerInfo != null)
		{
			LoginUIServerInfo.AreaInfo areaInfo = m_loginUIServerInfo.GetAreaInfo(m_currentServerInfo);
			if (areaInfo != null && areaInfo.m_areaId != m_areaId)
			{
				m_areaId = areaInfo.m_areaId;
				Debug.LogError("Area ID不匹配，有地方出错了.");
			}
		}
		obj.AreaId = m_areaId;
		RecordUserLoginInfo();
		LockUITask.ShowLockUI();
		OnEnterGameConfirmed();
	}

	private void OnChangeAccountButtonClick()
	{
		ClearSessionTokenCache();
		SwitchUser();
	}

	protected void OnLoginAnnoucementButtonClick()
	{
		Singleton<SDKProxy>.Instance.Event(22);
		DownloadAnnounceFile(_1: true);
	}

	private void OpenAnnouncementPanel()
	{
		if (m_announcementUICtrl != null)
		{
			m_announcementUICtrl.SetActiveSafely(_1: true);
			m_announcementUICtrl.Open();
		}
	}

	protected void OnBackButtonClick()
	{
	}

	private void LoginUIController_OnSaveServerConfig()
	{
		SaveLoginInfo();
	}

	private void OnVideoSettingClick(UIControllerBase _1)
	{
		LoginVideoSelectUITask.StartTask();
	}

	private void ShowCreateCharacterUI()
	{
		CharacterCreateUITask.StartTask();
		Stop();
	}

	public void SendCreateCharacterReq()
	{
		Debug.Log("Press Create Character !!!");
		CreateCharacterReqNetTask createCharacterReqNetTask = new CreateCharacterReqNetTask("");
		createCharacterReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is CreateCharacterReqNetTask createCharacterReqNetTask2)
			{
				if (createCharacterReqNetTask2.Result == 0)
				{
					m_isNewRole = true;
					StartGame();
				}
				else
				{
					if (createCharacterReqNetTask2.Result != -99)
					{
						Debug.LogError("---显示创建失败---" + createCharacterReqNetTask2.Result);
					}
					CommonUtility.ShowErrorCodeStringInfo(createCharacterReqNetTask2.Result);
				}
			}
		};
		createCharacterReqNetTask.Start();
	}

	public void StartGame()
	{
		PlayerInfoInitReqNetTask playerInfoInitReqNetTask = new PlayerInfoInitReqNetTask();
		playerInfoInitReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is PlayerInfoInitReqNetTask { ReqResultState: PlayerInfoInitReqNetTask.ResultState.InitEnd })
			{
				if (Singleton<SDKProxy>.Instance.IsInit)
				{
					if (m_isNewRole)
					{
						Singleton<SDKProxy>.Instance.DoSetExtData(Singleton<SDKProxy>.Instance.GetStartGameOrCreateRoleJsonString(GetCurrentPlayerServerInfo(), 1), "CreateRole");
					}
					Singleton<SDKProxy>.Instance.StartGame(Singleton<SDKProxy>.Instance.GetStartGameOrCreateRoleJsonString(GetCurrentPlayerServerInfo(), 0));
					if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext)
					{
						projectUPlayerContext.SendPushInfoInitReq(Singleton<SDKProxy>.Instance.SDKDeviceType(), Singleton<SDKProxy>.Instance.GetChannelID(), Singleton<SDKProxy>.Instance.GetPushToken());
						Singleton<SDKProxy>.Instance.DoBindPushAccount(projectUPlayerContext.GamePlayer._0024PeD());
					}
					GameDoPay.PDSDKRequestGoods();
				}
				AudioPlayUtility.PlaySoundIndependently("UI_Login_Succeed");
				CommonUITask.StartTask();
				Singleton<GuideManager>.CreateInstance();
				Singleton<RedPointSystem>.CreateInstance();
				Singleton<RedPointListener>.CreateInstance();
				GuideUITask.StartTask(null);
				PlayerPrefs.SetInt($"NeedPlayOpening_{(PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024PeD()}", 1);
				PlayerPrefs.Save();
				Singleton<OpenSceneCreator>.Instance.EnterOpenScene(20100100);
			}
		};
		playerInfoInitReqNetTask.Start();
	}

	protected bool IsSessionTokenValid(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Debug.Log("[LoginUITask] IsSessionTokenValid session is null!");
			return false;
		}
		SessionToken sessionObject = SessionToken.GetSessionObject(_1);
		if (sessionObject == null)
		{
			Debug.Log("[LoginUITask] sessionTokenObject session is null!");
			return false;
		}
		if (sessionObject.TimeStamp <= BlackJack.BJFramework.Runtime.Timer.m_currTime || sessionObject.AuthId != m_gameUserId)
		{
			if (sessionObject.TimeStamp <= BlackJack.BJFramework.Runtime.Timer.m_currTime)
			{
				Debug.Log("[LoginUITask] IsSessionTokenValid Time expired.");
			}
			if (sessionObject.AuthId != m_gameUserId)
			{
				Debug.Log("[LoginUITask] IsSessionTokenValid different users.");
			}
			return false;
		}
		return true;
	}

	private void InitAuthLoginServerInfo()
	{
		if (PlayerPrefs.HasKey(m_prefKeyForLastLoginServerIP))
		{
			m_authLoginServerAddress = PlayerPrefs.GetString(m_prefKeyForLastLoginServerIP);
			m_authLoginServerPort = PlayerPrefs.GetInt(m_prefKeyForLastLoginServerPort);
			m_gameUserId = PlayerPrefs.GetString(m_prefKeyForAccountName);
		}
		else
		{
			m_authLoginServerAddress = "";
			m_authLoginServerPort = 0;
			m_gameUserId = "";
		}
	}

	private void RecordUserLoginInfo()
	{
		PlayerPrefs.SetString(m_prefKeyForAccountName, m_gameUserId);
		PlayerPrefs.SetString(m_prefKeyForLastLoginServerIP, m_authLoginServerAddress);
		PlayerPrefs.SetInt(m_prefKeyForLastLoginServerPort, m_authLoginServerPort);
		PlayerPrefs.Save();
	}

	private void DownloadAnnounceFile(bool _1)
	{
		m_mainCtrl.StartCoroutine(HttpUtil.DownloadFileFromHttp(Singleton<ServerSettingManager>.Instance.GetServerSettingInfoValue(Singleton<ServerSettingManager>.Instance.LoginAnnouncementUrlKey), (bool flag, WWW wWW) =>
		{
			if (flag)
			{
				if (m_announcementUICtrl != null)
				{
					m_announcementUICtrl.SetAnnouncement(wWW.text);
					if (_1)
					{
						OpenAnnouncementPanel();
					}
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(-19);
			}
			EnableUIInput(true, true);
		}));
	}

	private void RegisterConfigDataInfoEvent()
	{
		_ = GameManager.Instance.PlayerContext is ProjectUPlayerContext;
	}

	private void UnRegisterConfigDataInfoEvent()
	{
	}

	public void SaveSessionTokenCache(string _1)
	{
		if (!string.IsNullOrEmpty(SessionTokenCacheFileName))
		{
			FileUtility.WriteText(SessionTokenCacheFileName, _1);
		}
		else
		{
			Debug.LogError("SaveSessionTokenCache: Failed to save SessionToken, SessionTokenCacheFileName is null.");
		}
	}

	public void ClearSessionTokenCache()
	{
		m_lastSessionToken = string.Empty;
		m_isClearSessionFailed = false;
		if (FileUtility.IsFileExist(SessionTokenCacheFileName))
		{
			m_isClearSessionFailed = !FileUtility.DeleteFile(SessionTokenCacheFileName);
		}
	}

	public string GetSessionTokenCache()
	{
		string sessionTokenCacheFileName = SessionTokenCacheFileName;
		if (!string.IsNullOrEmpty(sessionTokenCacheFileName) && FileUtility.IsFileExist(sessionTokenCacheFileName))
		{
			Debug.Log("LoginUITask.GetSessionTokenCache: " + sessionTokenCacheFileName);
			return FileUtility.ReadText(sessionTokenCacheFileName);
		}
		Debug.Log("LoginUITask.GetSessionTokenCache File is not Exist: " + sessionTokenCacheFileName);
		return string.Empty;
	}

	private void ParseServerListText(string _1)
	{
		try
		{
			m_loginUIServerInfo.ParseServerList(_1);
		}
		catch (Exception ex)
		{
			Debug.LogError($"serverListText: Json parse error: {ex.Message}");
		}
	}

	private void SaveLoginInfo()
	{
		LocalConfigData data = LocalConfig.Instance.Data;
		data.AccountName = m_mainCtrl.GetUserName();
		data.Password = m_mainCtrl.GetPassword();
		LocalConfig.Instance.Save();
	}

	private void SendMD5List()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.SendConfigFileCompareReq(Singleton<ConfigDataMd5Statis>.Instance.GetFileName2Md5s() as IDictionary<string, string>);
		}
	}

	private static void SetAreaId(LoginUIServerInfo.ServerInfo _1)
	{
		if (_1 != null && m_loginUIServerInfo != null)
		{
			LoginUIServerInfo.AreaInfo areaInfo = m_loginUIServerInfo.GetAreaInfo(_1);
			if (areaInfo != null)
			{
				m_areaId = areaInfo.m_areaId;
				Debug.Log("[Login] Set AreaId: " + m_areaId);
			}
			else
			{
				Debug.LogError("Can't Find Area when server id is: " + m_serverId);
			}
		}
	}

	private HeartBeatTask GetHeartBeatTask()
	{
		if (m_heartBeatTask == null)
		{
			m_heartBeatTask = TaskManager.Instance.FindTaskByName<HeartBeatTask>("HeartBeatTask");
			if (m_heartBeatTask == null)
			{
				m_heartBeatTask = new HeartBeatTask();
				m_heartBeatTask.Start();
			}
		}
		return m_heartBeatTask;
	}

	public LoginUIServerInfo.ExistCharInfo FindExistCharWithChannel(int _1)
	{
		LoginUIServerInfo.AreaInfo areaInfo = m_loginUIServerInfo.GetAreaInfo(m_currentServerInfo);
		if (areaInfo != null)
		{
			int areaId = areaInfo.m_areaId;
			if (m_loginUIServerInfo.mExistCharaMap.ContainsKey(areaId))
			{
				foreach (LoginUIServerInfo.ExistCharInfo item in m_loginUIServerInfo.mExistCharaMap.get_Item(areaId))
				{
					if (item.ServerId == _1)
					{
						return item;
					}
				}
			}
		}
		return null;
	}

	private void ShowBanMessageBox()
	{
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ThisAccountHasBeenBanned);
		string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_XFormat_Reason_X);
		string text3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_YFormat_RemainingTime_Y_Minutes);
		string format = text + Environment.NewLine + text2 + Environment.NewLine + text3;
		LoginUIServerInfo.ServerInfo serverInfo = m_loginUIServerInfo.GetServerInfo(m_serverId);
		if (serverInfo != null)
		{
			LoginUIServerInfo.ExistCharInfo existCharInfo = FindExistCharWithChannel(serverInfo.m_bornChannelId);
			if (existCharInfo != null && existCharInfo.BanMinutes > 0)
			{
				MessageBox.Show(string.Format(format, existCharInfo.BanReason, existCharInfo.BanMinutes));
			}
			else
			{
				CommonUtility.ShowErrorCodeMessageBox(-26, null);
			}
		}
	}

	public bool IsServerOpen()
	{
		return m_loginUIServerInfo.GetServerOpen();
	}

	public string GetServerOpenMsg1()
	{
		return m_loginUIServerInfo.GetServerOpenMsg1();
	}

	public string GetServerOpenMsg2()
	{
		return m_loginUIServerInfo.GetServerOpenMsg2();
	}

	public static bool UseMovieOp()
	{
		if (LocalConfig.Instance.Data.LoginVideoId == 9999999)
		{
			return false;
		}
		return true;
	}

	public static void ReturnToLoginTask()
	{
		if (!(UIUtility.FindUITaskWithType(typeof(LoginUITask)) is LoginUITask))
		{
			WorldMapTask.StopTask();
			CampMapTask.StopTask();
			TeamCampSceneTask.StopTask();
			CaveRaidSceneTask.StopTask();
			XuanYuanSwordMainSceneTask.StopTask();
			WorldMapStrangeMapTask.StopTask();
			TaskManager.Instance.FindTaskByName<HeartBeatTask>("HeartBeatTask")._0024gob();
			GameManager.Instance.Return2Login(_1: true);
			DialogUITask.IsAutoPlayDialog = false;
			CommonUITask.CleanCacheSwitchUser();
		}
	}
}
