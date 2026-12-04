#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Setting;
using Google.Protobuf;
using Main.Client;
using Net;
using Newtonsoft.Json.Linq;
using ProtoCsmsg;
using UnityEngine;

namespace Model;

public class ModelLogin : ModelBase
{
	public class BindGuessData
	{
		public string ErrorMsg;

		public bool Suceess;

		public int ErrorCode;
	}

	private const string LOCAL_SERVER_ID_KEY = "LocalServerId";

	private const string LOCAL_USER_ID_KEY = "LocalUserId";

	private const string LOCAL_HTTP_INDEX_KEY = "LocalHttpIndex";

	private const string LOCAL_HTTP_ADRESS = "LocalHttpAdress";

	private const string KEY_FINISH_PROLOGUE = "Key_finishPrologue";

	private const string LOCAL_IP_COUNTRYCODE = "LocalIpCountryCode";

	private const string LOCAL_PLAYER_IP = "LocalPlayerIp";

	private const string LOCAL_ZONE_ID = "LocalZoneId";

	private const int TIMES_RECONNECT = 3;

	private const float TIME_WAITING_LOGIN = 10f;

	private ServerListResponse _serverDatas;

	private string _ip;

	private int _port;

	private Action<bool> _tcpConnectCallBack;

	private int _localServerId;

	private string _localUserId;

	private int _localHttpIndex;

	private string _localIpCountryCode;

	private string _localPlayerIp;

	private int _localzoneId;

	private bool _getServerSuccess;

	private bool _tcpCanReconnect;

	private bool _tcpConnectSuccess;

	private bool _tcpConnected;

	private bool _tcpDisconnected;

	private bool _isReconnecting;

	private bool _isLogining;

	private bool _isLogined;

	private bool _isFirstIn;

	private int cumulativeLoginDays;

	private string _annoUrl;

	private string _carouseImageUrl;

	private string _userEmail;

	private string _tmpUserOpenId;

	private long _createTime;

	private long _authenticationStart;

	private long _authenticationEnd;

	private Action _sdkSignInCallBack;

	private Action _sdkSignOutCallBack;

	private TcpTransporter.EDisconnectReason _disconnectReason;

	private UserStatus _userStatus;

	private List<GameSetting.HttpServer> _lst_httpServers;

	private bool _finishPrologue;

	private ModelBattle _modelBattle;

	private bool isLogined
	{
		get
		{
			return _isLogined;
		}
		set
		{
			_isLogined = value;
		}
	}

	public List<GameSetting.HttpServer> HttpServers => _lst_httpServers;

	public string AnnoUrl => _annoUrl;

	public string CarouseImageUrl => _carouseImageUrl;

	public bool PrologueVideoCompleted { get; set; }

	private ModelBattle modelBattle
	{
		get
		{
			if (_modelBattle == null)
			{
				_modelBattle = ModelFacade4All.GetModel<ModelBattle>();
			}
			return _modelBattle;
		}
	}

	public bool isAntiAddictionKick { get; private set; }

	public int localServerId
	{
		get
		{
			return _localServerId;
		}
		set
		{
			PlayerPrefs.SetInt("LocalServerId", value);
		}
	}

	public string localUserId
	{
		get
		{
			return _localUserId;
		}
		set
		{
			CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SetUserId(localUserId);
			PlayerPrefs.SetString("LocalUserId", value);
		}
	}

	public int LocalHttpIndex
	{
		get
		{
			return _localHttpIndex;
		}
		set
		{
			_localHttpIndex = value;
			PlayerPrefs.SetInt("LocalHttpIndex", value);
		}
	}

	public string LocalIpCountryCode
	{
		get
		{
			return _localIpCountryCode;
		}
		set
		{
			_localIpCountryCode = value;
			PlayerPrefs.SetString("LocalIpCountryCode", value);
		}
	}

	public string LocalPlayerIp
	{
		get
		{
			return _localPlayerIp;
		}
		set
		{
			_localPlayerIp = value;
			PlayerPrefs.SetString("LocalPlayerIp", value);
		}
	}

	public int LocalZoneId
	{
		get
		{
			return _localzoneId;
		}
		set
		{
			_localzoneId = value;
			PlayerPrefs.SetInt("LocalZoneId", value);
		}
	}

	public string UserEmail
	{
		get
		{
			return _userEmail;
		}
		set
		{
			_userEmail = value;
		}
	}

	public bool IsFinishedPrologue
	{
		get
		{
			if (!_finishPrologue)
			{
				return !RuntimeSetting<GameSetting>.inst.enablePrologue;
			}
			return true;
		}
		set
		{
			if (value)
			{
				PlayerPrefs.SetInt("Key_finishPrologue", 1);
				CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Guide_Mode_Mark(DataAnalyticsManager.DAGuideIndex.Prologue, 1);
			}
			else
			{
				PlayerPrefs.DeleteKey("Key_finishPrologue");
			}
			_finishPrologue = value;
		}
	}

	public int CumulativeLoginDays
	{
		get
		{
			return cumulativeLoginDays;
		}
		set
		{
			cumulativeLoginDays = value;
			Signals.Get<DailyResetSignal>().Dispatch();
		}
	}

	public bool GetServerSuccess => _getServerSuccess;

	public bool TcpDisconnected => _tcpDisconnected;

	private string OpenId
	{
		get
		{
			CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.GetUserData(out var _, out var UserId, out var _);
			return UserId;
		}
	}

	private string PlatformId
	{
		get
		{
			CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.GetUserData(out var _, out var _, out var PlatformId);
			return PlatformId;
		}
	}

	public bool TcpConnected => _tcpConnectSuccess;

	public bool TCPCanReconnect
	{
		get
		{
			return _tcpCanReconnect;
		}
		set
		{
			_tcpCanReconnect = value;
		}
	}

	public GameSetting.HttpServer CurHttpServer => _lst_httpServers.get_Item(_localHttpIndex);

	public static bool IsLogined => ModelFacade4All.GetModel<ModelLogin>().isLogined;

	public static bool IsFirstIn
	{
		get
		{
			return ModelFacade4All.GetModel<ModelLogin>()._isFirstIn;
		}
		set
		{
			ModelFacade4All.GetModel<ModelLogin>()._isFirstIn = value;
		}
	}

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_Register), On_SC_Register);
		BindServerMessage(typeof(SC_Login), On_SC_Login);
		BindServerMessage(typeof(SC_Logout), On_SC_LogOut);
		BindServerMessage(typeof(SC_AccountCheck), On_SC_AccountCheck);
		BindServerMessage(typeof(SC_GuestBind), On_SC_GuestBind);
		BindServerMessage(typeof(SC_HeartBeat), On_SC_HeartBeat);
		BindServerMessage(typeof(SC_NotifyDailyReset), On_SC_NotifyDailyReset);
		NetMsgLockView.Instance.OnInit();
		NetManager.Instance.AddDisconnectListener(OnDisconnected);
		NetManager.Instance.AddReconnectListener(OnReconnect);
		_tcpCanReconnect = false;
		_tcpConnectSuccess = false;
		_getServerSuccess = false;
		_tcpConnected = false;
		_tcpDisconnected = true;
		_isLogining = false;
		_isLogined = false;
		_userStatus = UserStatus.StatusNormal;
		Signals.Get<DSDisconnectSignal>().AddListener(OnDSDisconnect);
		Signals.Get<LoginStatusSignal>().AddListener(setLoginStatusToTA);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_Register), On_SC_Register);
		UnbindServerMessage(typeof(SC_Login), On_SC_Login);
		UnbindServerMessage(typeof(SC_Logout), On_SC_LogOut);
		UnbindServerMessage(typeof(SC_AccountCheck), On_SC_AccountCheck);
		UnbindServerMessage(typeof(SC_GuestBind), On_SC_GuestBind);
		UnbindServerMessage(typeof(SC_HeartBeat), On_SC_HeartBeat);
		UnbindServerMessage(typeof(SC_NotifyDailyReset), On_SC_NotifyDailyReset);
		NetMsgLockView.Instance.OnDestory();
		NetManager.Instance.RemoveDisconnectListener(OnDisconnected);
		NetManager.Instance.RemoveReconnectListener(OnReconnect);
		Signals.Get<DSDisconnectSignal>().RemoveListener(OnDSDisconnect);
		Signals.Get<LoginStatusSignal>().RemoveListener(setLoginStatusToTA);
	}

	protected override void OnReset()
	{
		_localServerId = PlayerPrefs.GetInt("LocalServerId", 0);
		_localUserId = PlayerPrefs.GetString("LocalUserId", "");
		_localHttpIndex = PlayerPrefs.GetInt("LocalHttpIndex", 0);
		_localIpCountryCode = PlayerPrefs.GetString("LocalIpCountryCode", "");
		_finishPrologue = PlayerPrefs.GetInt("Key_finishPrologue", 0) == 1;
		_lst_httpServers = RuntimeSetting<GameSetting>.inst.HttpServers.ToList();
		if (_localHttpIndex >= _lst_httpServers.Count)
		{
			_localHttpIndex = 0;
		}
		_tcpConnectCallBack = null;
		_tmpUserOpenId = string.Empty;
		_isFirstIn = true;
		SetLocalZoneId();
		isAntiAddictionKick = false;
	}

	private void SetLocalZoneId()
	{
		_localzoneId = PlayerPrefs.GetInt("LocalZoneId", 0);
		if (_localzoneId == 0)
		{
			GameSetting.HttpServer httpServer = _lst_httpServers.get_Item(_localHttpIndex);
			_localzoneId = httpServer.zoneId;
		}
	}

	public int GetZoneId(string countryCode)
	{
		if (_localzoneId != 0)
		{
			return _localzoneId;
		}
		return _lst_httpServers.get_Item(_localHttpIndex).zoneId;
	}

	public void GetIpApi()
	{
		if (!LocalIpCountryCode.Equals(string.Empty))
		{
			Signals.Get<GetIpApiSignal>().Dispatch();
			string ipApiUrl = RuntimeSetting<GameSetting>.inst.ipApiUrl;
			NetManager.Instance.HttpGet(ipApiUrl, OnGetIPApiSilent, 12);
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowScreenMask(WaitPanelType.Immediate);
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_GetIpApi();
			string ipApiUrl2 = RuntimeSetting<GameSetting>.inst.ipApiUrl;
			NetManager.Instance.HttpGet(ipApiUrl2, OnGetIPApi, 12);
		}
	}

	private void OnGetIPApi(bool success, string content)
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideScreenMask();
		if (!success)
		{
			CSnapLogInstance.Publish("<color=#FF5100>Get IP API Failed!!!</color>");
			string text = PlayerPrefs.GetString("LocalIpCountryCode");
			if (string.IsNullOrEmpty(text))
			{
				string message = string.Format(LocalizationManager.Instance.GetLanguage(9040uL), "(E101)");
				string language = LocalizationManager.Instance.GetLanguage(9033uL);
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(message, language, 1, ReGetIpApi, QuitApp);
			}
			else
			{
				CSnapLogInstance.Publish("<color=#FFDB00>Get Local Ip CountryCode Data!!!</color>");
				_localIpCountryCode = text;
			}
		}
		else
		{
			IpApiResponse ipApiResponse = JsonUtility.FromJson<IpApiResponse>(content);
			LocalIpCountryCode = ipApiResponse.countryCode;
			LocalPlayerIp = ipApiResponse.query;
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_GetIpApiSuccess();
			Signals.Get<GetIpApiSignal>().Dispatch();
		}
	}

	private void OnGetIPApiSilent(bool success, string content)
	{
		if (success)
		{
			IpApiResponse ipApiResponse = JsonUtility.FromJson<IpApiResponse>(content);
			LocalPlayerIp = ipApiResponse.query;
			CSnapLogInstance.Publish("<color=#FF5100>Silent Get IP:" + LocalPlayerIp + "!!!</color>");
		}
		else
		{
			CSnapLogInstance.Publish("<color=#FF5100>Silent Get IP API Failed!!!</color>");
		}
	}

	private void ReGetIpApi()
	{
		GetIpApi();
	}

	public void GetHttpLoginUrl(int index)
	{
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_GetLoginUrl();
		_tcpConnectSuccess = false;
		_getServerSuccess = false;
		_localHttpIndex = index;
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowScreenMask(WaitPanelType.Immediate);
		string ipCheckUrl = _lst_httpServers.get_Item(_localHttpIndex).ipCheckUrl;
		int zoneId = GetZoneId(_localIpCountryCode);
		string text = (PlatformId.Equals("0") ? "" : $"&platform_id={PlatformId}");
		string text2 = Util.GetLocalTimestampMs().ToString();
		string url = $"{ipCheckUrl}/global_center/user_login?open_id={OpenId}&region_code={_localIpCountryCode}&version={HotfixStart.GetResVersion()}&time_stamp={text2}&zone_id={zoneId}{text}";
		NetManager.Instance.HttpGet(url, OnGetHttpLoginUrl, 12);
	}

	private void OnGetHttpLoginUrl(bool success, string content)
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideScreenMask();
		if (!success)
		{
			CSnapLogInstance.Publish("<color=#FF5100>Get Http Login Url Failed:!!!</color>");
			string message = string.Format(LocalizationManager.Instance.GetLanguage(9040uL), "(E201)");
			string language = LocalizationManager.Instance.GetLanguage(9033uL);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(message, language, 1, ReGetHttpLoginUrl, QuitApp);
			return;
		}
		HttpLoginUrlResponse httpLoginUrlResponse = JsonUtility.FromJson<HttpLoginUrlResponse>(content);
		if (!string.IsNullOrEmpty(httpLoginUrlResponse.ErrorMsg))
		{
			CSnapLogInstance.Publish("<color=#FF5100>Get Http Login Url Error:{0}!</color>", httpLoginUrlResponse.ErrorMsg);
			string arg = $"(E202:{httpLoginUrlResponse.ErrorMsg})";
			string message2 = string.Format(LocalizationManager.Instance.GetLanguage(9040uL), arg);
			string language2 = LocalizationManager.Instance.GetLanguage(9033uL);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(message2, language2, 1, ReGetHttpLoginUrl, QuitApp);
			return;
		}
		_getServerSuccess = true;
		if (httpLoginUrlResponse.ZoneId != 0)
		{
			if (_localzoneId != 0 && httpLoginUrlResponse.ZoneId != _localzoneId)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(572uL, 711uL, 2, ReSwitchSDKZone);
				LocalZoneId = httpLoginUrlResponse.ZoneId;
				CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_ZoneIdInvalid();
				return;
			}
			LocalZoneId = httpLoginUrlResponse.ZoneId;
		}
		else
		{
			int zoneId = GetZoneId(_localIpCountryCode);
			LocalZoneId = zoneId;
		}
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_GetLoginUrlSuccess();
		PbConfigManager.SetGameRegion(LocalZoneId);
		LocalHttpIndex = _localHttpIndex;
		GetHttpServerList(httpLoginUrlResponse.LoginAddr);
	}

	public void ReGetHttpLoginUrl()
	{
		GetHttpLoginUrl(_localHttpIndex);
	}

	public void GetHttpServerList(string httpUrl)
	{
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_GetServerList();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowScreenMask(WaitPanelType.Immediate);
		string text = Util.GetLocalTimestampMs().ToString();
		string arg = Util.ReturnMd5(text);
		string url = $"{httpUrl}?time_stamp={text}&&key={arg}";
		NetManager.Instance.HttpGet(url, OnServerListGet, 12);
	}

	private void OnServerListGet(bool success, string content)
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideScreenMask();
		if (!success)
		{
			CSnapLogInstance.Publish("<color=#FF5100>Get Http Failed!!!</color>");
			string text = PlayerPrefs.GetString("LocalHttpAdress");
			if (string.IsNullOrEmpty(text))
			{
				string message = string.Format(LocalizationManager.Instance.GetLanguage(9040uL), "(E301)");
				string language = LocalizationManager.Instance.GetLanguage(9033uL);
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(message, language, 1, ReGetHttpLoginUrl, QuitApp);
				return;
			}
			CSnapLogInstance.Publish("<color=#FFDB00>Get Local Http Data!!!</color>");
			content = text;
		}
		PlayerPrefs.SetString("LocalHttpAdress", content);
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_GetServerListSuccess();
		_serverDatas = JsonUtility.FromJson<ServerListResponse>(content);
		_serverDatas.server_list = _serverDatas.server_list.OrderBy((ServerInfo serverInfo) => serverInfo.server_info.server_id).ToList();
		Signals.Get<LoginWindowGetServerListDatasSignal>().Dispatch();
		_annoUrl = _serverDatas.announce_addr;
		_carouseImageUrl = _serverDatas.carouse_image_addr;
		ModelFacade4Lobby.GetModel<ModelAnnouncement>().SetUrl(_serverDatas.announce_addr);
		ModelFacade4Lobby.GetModel<ModelFacePicture>().SetUrl(_serverDatas.face_image_addr);
		ModelFacade4Lobby.GetModel<ModelCarouselPicture>().SetUrl(_serverDatas.carouse_image_addr);
	}

	public void TcpContent(string ip, int port, Action<bool> callback = null)
	{
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_TcpConnect();
		_ip = ip;
		_port = port;
		_tcpConnectCallBack = callback;
		TcpContent();
	}

	public void TcpContent()
	{
		TcpReContent(OnTcpConnect, "ChangeServer");
	}

	private void TcpReContent(Action<bool> callback = null, string msg = null)
	{
		_tcpConnectSuccess = false;
		_tcpConnected = false;
		_isLogining = false;
		isLogined = false;
		NetManager.Instance.TcpDisconnect(msg);
		NetManager.Instance.TcpConnect(_ip, _port, callback);
	}

	private void OnTcpConnect(bool isConnect)
	{
		_tcpConnected = true;
		if (isConnect)
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_TcpConnectSuccess();
			_tcpDisconnected = false;
			CSnapLogInstance.Publish("**** Tcp Connected!");
			if (_tcpConnectCallBack != null)
			{
				_tcpConnectCallBack(isConnect);
				_tcpConnectCallBack = null;
			}
			_tcpConnectSuccess = true;
		}
		else
		{
			CSnapLogInstance.Publish("**** Tcp Connect Failed!!!");
			_tcpConnectSuccess = false;
			_tcpConnectCallBack?.Invoke(isConnect);
			string message = string.Format(LocalizationManager.Instance.GetLanguage(9040uL), "(E401)");
			string language = LocalizationManager.Instance.GetLanguage(9033uL);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(message, language, 1, TcpContent, QuitApp);
		}
	}

	private void OnTcpReConnect(bool isConnect)
	{
		_tcpConnected = true;
		if (isConnect)
		{
			_tcpDisconnected = false;
			CSnapLogInstance.Publish("**** Tcp Re Connected!");
			_tcpConnectSuccess = true;
			ModelFacade4All.Reset();
			ModelFacade4Lobby.Reset();
			ModelFacade4Battle.Reset();
			_isLogining = true;
			CS_Login(_localUserId, (uint)_localServerId);
		}
		else
		{
			CSnapLogInstance.Publish("**** Tcp Re Connect Failed!!!");
			_tcpConnectSuccess = false;
		}
	}

	private void OnDisconnected(TcpTransporter.EDisconnectReason reason)
	{
		CSnapLogInstance.Publish("******  Tcp 断开连接!！{0}", reason.ToString());
		if (isLogined)
		{
			reason = TcpTransporter.EDisconnectReason.Exception;
			CSnapLogInstance.Publish("****** 未收到 sc_logout，仍未退出，需要重连设置为{0}", reason.ToString());
		}
		_tcpDisconnected = true;
		_tcpConnectSuccess = false;
		_tcpConnected = false;
		_isLogining = false;
		isLogined = false;
		if (!_isReconnecting)
		{
			if (reason == TcpTransporter.EDisconnectReason.ByServer)
			{
				NetManager.Instance.TryReceive();
			}
			_disconnectReason = reason;
			RecontentTcp();
		}
	}

	private void OnReconnect()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9112uL);
		}
	}

	public void RecontentTcp()
	{
		NetManager.Instance.Reconnect(_disconnectReason);
	}

	public IEnumerator<bool> DoReconnect()
	{
		_isReconnecting = true;
		for (int times = 0; times < 3; times++)
		{
			if (_tcpConnectSuccess)
			{
				break;
			}
			TcpReContent(OnTcpReConnect, "ReConnectTcp");
			while (!_tcpConnected)
			{
				yield return false;
			}
			while (_isLogining)
			{
				yield return false;
			}
			float t = Time.time;
			while (!_tcpConnectSuccess && Time.time - t < 10f)
			{
				yield return false;
			}
		}
		if (!_tcpConnectSuccess)
		{
			NetManager.Instance.TcpDisconnect("ReContentTcpFailed");
		}
		_isReconnecting = false;
		Debug.Log("******  重连完成");
		yield return _tcpConnectSuccess;
	}

	public void CheckTCPReconnect()
	{
		if (_tcpDisconnected && _tcpCanReconnect)
		{
			if (_userStatus != UserStatus.StatusNormal)
			{
				LocalizationManager.Instance.GetLanguage(9110uL);
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalicationUserStatus.GetUserStatusStr(_userStatus), "", 2, ReturnToLoginState);
			}
			else
			{
				RecontentTcp();
			}
		}
	}

	public void DoLogin(string openId, uint serverId, bool guestLogin = false)
	{
		if (guestLogin)
		{
			CS_GuessLogin(GetServerDataById((uint)localServerId).server_info.server_id);
		}
		else
		{
			CS_Login(openId, serverId);
		}
	}

	public ServerListResponse GetServerDatas()
	{
		return _serverDatas;
	}

	public void ReturnToLoginState()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 2)
		{
			TcpContent();
			return;
		}
		isLogined = false;
		NetManager.Instance.TcpDisconnect("Return To LoginState");
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_Login>();
	}

	public ServerInfo GetServerDataById(uint id)
	{
		foreach (ServerInfo item in _serverDatas.server_list)
		{
			if (item.server_info.server_id == id)
			{
				return item;
			}
		}
		return _serverDatas.server_list.get_Item(0);
	}

	public void ChangeServerId(int serverId)
	{
		if (serverId != _localServerId)
		{
			_localServerId = serverId;
			Signals.Get<LoginWindowGetServerListDatasSignal>().Dispatch();
		}
	}

	public long GetCreateTime()
	{
		return _createTime;
	}

	public void ForceLogoutGame()
	{
		isLogined = false;
	}

	private void RestartApp()
	{
		PlatformAPI.Restart();
	}

	private void QuitApp()
	{
		PlatformAPI.QuitApp();
	}

	private void ExitDSBattle()
	{
		if (RuntimeSetting<GameSetting>.inst.EnterLocalDS)
		{
			PlatformAPI.Restart();
		}
		else
		{
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_ExitGameLoading>();
		}
	}

	private void OnDSDisconnect()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(9113uL, 711uL, 2, ExitDSBattle);
	}

	private int GetDSVersion()
	{
		if (int.TryParse(AssetFacadeAdapter.LoadAsset<TextAsset>("Assets/GameRes/Configs/Server/DsVersion.txt").text, out var result))
		{
			return result;
		}
		return 0;
	}

	public void CS_Login(string openId, uint serverId)
	{
		string UserId = openId;
		CS_Login cS_Login = GenericPool<ProtoCsmsg.CS_Login>.Get();
		cS_Login.Login = new LoginInfo();
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.GetUserData(out var IdToken, out UserId, out var PlatformId);
		cS_Login.Login.Token = IdToken;
		string userEmail = CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.GetUserEmail();
		cS_Login.Login.Mail = userEmail;
		cS_Login.Login.PlatformId = (PlatformId.Equals("0") ? UserId : PlatformId);
		cS_Login.Login.OpenID = UserId;
		cS_Login.Login.ServerId = serverId;
		cS_Login.Login.DsVersion = GetDSVersion();
		long result = 0L;
		long.TryParse(HotfixStart.GetResVersion(), out result);
		cS_Login.Login.ClientVersion = result;
		cS_Login.Login.ClientLanguage = LocalizationManager.TransSelectedLanToSys(RuntimeSetting<LocalizationSetting>.inst.languageSelectType).ToString();
		cS_Login.Login.RegionInfo = AssemblyRegionData(isGuess: false);
		NetManager.Instance.Send(cS_Login);
		GenericPool<ProtoCsmsg.CS_Login>.Release(cS_Login, collectionCheck: false);
		_localServerId = (int)serverId;
		_localUserId = UserId;
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_EnterGameAttempt();
	}

	public void CS_DevLogin(uint serverId)
	{
		CS_DevLogin cS_DevLogin = GenericPool<ProtoCsmsg.CS_DevLogin>.Get();
		cS_DevLogin.Login = new LoginInfo();
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.GetUserData(out var IdToken, out var UserId, out var PlatformId);
		cS_DevLogin.Login.Token = IdToken;
		string userEmail = CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.GetUserEmail();
		cS_DevLogin.Login.Mail = userEmail;
		cS_DevLogin.Login.PlatformId = (PlatformId.Equals("0") ? UserId : PlatformId);
		cS_DevLogin.Login.OpenID = "10031";
		cS_DevLogin.Login.Mail = "15736818863@163.com";
		cS_DevLogin.Login.ServerId = serverId;
		cS_DevLogin.Login.DsVersion = GetDSVersion();
		cS_DevLogin.Login.RegionInfo = AssemblyRegionData(isGuess: false);
		NetManager.Instance.Send(cS_DevLogin);
		GenericPool<ProtoCsmsg.CS_DevLogin>.Release(cS_DevLogin, collectionCheck: false);
		_localServerId = (int)serverId;
		_localUserId = "10031";
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_EnterGameAttempt();
	}

	public void CS_GuessLogin(uint serverId)
	{
		CS_GuessLogin cS_GuessLogin = GenericPool<ProtoCsmsg.CS_GuessLogin>.Get();
		cS_GuessLogin.Login = new LoginInfo();
		string deviceId = PlatformTool.Instance.GetDeviceId();
		cS_GuessLogin.Login.OpenID = deviceId;
		cS_GuessLogin.Login.ServerId = serverId;
		cS_GuessLogin.Login.DsVersion = GetDSVersion();
		cS_GuessLogin.Login.RegionInfo = AssemblyRegionData(isGuess: true);
		NetManager.Instance.Send(cS_GuessLogin);
		GenericPool<ProtoCsmsg.CS_GuessLogin>.Release(cS_GuessLogin, collectionCheck: false);
		_localServerId = (int)serverId;
		_localUserId = deviceId;
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_EnterGameAttempt();
	}

	public void CS_AccountCheck(string newOpenId)
	{
		CS_AccountCheck cS_AccountCheck = GenericPool<ProtoCsmsg.CS_AccountCheck>.Get();
		cS_AccountCheck.OpenId = newOpenId;
		NetManager.Instance.Send(cS_AccountCheck);
		GenericPool<ProtoCsmsg.CS_AccountCheck>.Release(cS_AccountCheck, collectionCheck: false);
	}

	public void CS_GuestBind(string newOpenId, string newPlatformId)
	{
		CS_GuestBind cS_GuestBind = GenericPool<ProtoCsmsg.CS_GuestBind>.Get();
		cS_GuestBind.NewOpenId = newOpenId;
		cS_GuestBind.Mail = CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.GetUserEmail();
		NetManager.Instance.Send(cS_GuestBind);
		GenericPool<ProtoCsmsg.CS_GuestBind>.Release(cS_GuestBind, collectionCheck: false);
	}

	private void On_SC_Register(IMessage iMsg)
	{
		if (((SC_Register)iMsg).ErrorCode == 0)
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Register();
		}
	}

	private void On_SC_Login(IMessage iMsg)
	{
		SC_Login sC_Login = (SC_Login)iMsg;
		_isLogining = false;
		if (sC_Login.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_ScLoginFailure();
			CSnapLogInstance.Error("SC_Login Error:{0}", sC_Login.ErrorCode.ToString());
			isLogined = false;
			return;
		}
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_ScLoginSuccess();
		ChatDataManager.SetOwnerUserId(sC_Login.Id);
		_tcpDisconnected = false;
		isLogined = true;
		_userEmail = CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.GetUserEmail();
		localServerId = _localServerId;
		localUserId = _localUserId;
		GameSettingManager.RefreshQualitySettingWithUserId();
		CumulativeLoginDays = sC_Login.StatisticData.CumulativeLoginDays;
		Util.SetServerTime(sC_Login.ServerInfo.Timestamp);
		Util.SetServerTimeZone(sC_Login.ServerInfo.TimezoneOffset);
		Util.SetServerOpenTime(sC_Login.ServerInfo.OpenStamp);
		CSnap.Core.MonoSingleton<GMESDKManager>.Instance.InitLoginGameMediaEngine(sC_Login.Id.ToString());
		ModelFacade4All.GetModel<ModelGME>()?.OnLogin();
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.SetServerData(sC_Login.ServerInfo.ServerId, sC_Login.ServerInfo.ServerName, sC_Login.ServerInfo.OpenStamp, sC_Login.ServerInfo.Timestamp);
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.SetPrepareLoginLobbyTimeStamp();
		if (CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Guide_Mode_Get_Mark(DataAnalyticsManager.DAGuideIndex.Prologue) == 1)
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Guide_Mode_Compete(DataAnalyticsManager.DAGuideIndex.Prologue);
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Guide_Mode_Mark(DataAnalyticsManager.DAGuideIndex.Prologue, 0);
		}
		if (CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Hotfix_Start_Get_Mark() == 1)
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Hotfix_Start();
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Hotfix_Start_Mark(0);
		}
		if (CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Hotfix_End_Get_Mark() == 1)
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Hotfix_End();
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Hotfix_End_Mark(0);
		}
		CSnap.Core.MonoSingleton<YiDunSDKManager>.Instance.Login(sC_Login.Id, sC_Login.AccountId);
		ModelFacade4All.GetModel<ModelSecurity>().SendTokenOnLogin();
		CSnap.Core.MonoSingleton<TimerManager>.Instance.SetTimeListenStart();
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.AfterLogin();
		ModelSetting model = ModelFacade4All.GetModel<ModelSetting>();
		model.AllConfigInit();
		model.InitOperation();
		model.RepairOnlineData();
		switch (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState())
		{
		case 5:
		case 6:
		case 7:
		case 10:
			break;
		case 3:
			if (modelBattle.IsInBattle)
			{
				CSnapLogInstance.Publish("[ModelLogin] ModelBattle is InBattle, Return!");
				break;
			}
			if (ModelFacade4Lobby.GetModel<ModelBanPick>().IsInBattleBanPick)
			{
				CSnapLogInstance.Publish("[ModelLogin] ModelBanPick is IsInBattleBanPick, Return!");
				break;
			}
			ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
			ModelFacade4Lobby.GetModel<ModelAnnouncement>().RefreshRedDot();
			Signals.Get<ReLoginSignal>().Dispatch(isLogined);
			break;
		case 2:
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_Lobby>();
			SubpackageDownloadUnitManager.Instance.SendWaitingDownloadMap();
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.SetUserData(sC_Login.Id, sC_Login.AccountId, sC_Login.CreateTime, LocalIpCountryCode);
			_createTime = sC_Login.CreateTime;
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.SetUserGetNameFuncData(() => ModelFacade4All.GetModel<ModelPlayer>().RoleName);
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.SetUserGetLevelFunc(() => ModelFacade4All.GetModel<ModelPlayer>().UserData.GetDataAnalyticsUserLevel());
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.AlreadyLogin = false;
			ModelFacade4Lobby.GetModel<ModelAnnouncement>().RefreshRedDot();
			ModelFacade4Lobby.GetModel<ModelFacePicture>().GetHttp();
			ModelFacade4Lobby.GetModel<ModelActivity>().SetLoginShowDirty(showDirty: true);
			break;
		default:
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_Login>();
			break;
		}
	}

	private void On_SC_LogOut(IMessage iMsg)
	{
		CSnapLogInstance.Publish("******  接收到服务器消息SC_Logout 角色登出!!!");
		isLogined = false;
		SC_Logout sC_Logout = (SC_Logout)iMsg;
		string language = LocalizationManager.Instance.GetLanguage(9110uL);
		switch (sC_Logout.Reason)
		{
		case UserStatus.StatusClientNeedUpdate:
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalicationUserStatus.GetUserStatusStr(sC_Logout.Reason), language, 7, RestartApp);
			break;
		case UserStatus.StatusBanTime:
		{
			string arg2 = string.Empty;
			if (long.TryParse(sC_Logout.Params, out var result))
			{
				arg2 = Util.TimeStampSecond2FullDateStr(result);
			}
			string message2 = string.Format(LocalicationUserStatus.GetUserStatusStr(sC_Logout.Reason), arg2);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(message2, language, 7, ReturnToLoginState);
			break;
		}
		case UserStatus.StatusServerMaintain:
			language = LocalizationManager.Instance.GetLanguage(9152uL);
			if (string.IsNullOrEmpty(sC_Logout.Params))
			{
				string language2 = LocalizationManager.Instance.GetLanguage(30182uL);
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(language2, language, 8, ReturnToLoginState);
				break;
			}
			try
			{
				string arg = Util.TimeStampSecond2FullDateStr((long)JObject.Parse(sC_Logout.Params).get_Item("maintain_end_time"));
				string message = string.Format(LocalicationUserStatus.GetUserStatusStr(sC_Logout.Reason), arg);
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(message, language, 8, ReturnToLoginState);
				break;
			}
			catch (Exception ex)
			{
				Log.Error(ex.Message);
				string language3 = LocalizationManager.Instance.GetLanguage(30182uL);
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(language3, language, 8, ReturnToLoginState);
				break;
			}
		case UserStatus.StatusServerHasBeenClosed:
			break;
		default:
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalicationUserStatus.GetUserStatusStr(sC_Logout.Reason), language, 8, ReturnToLoginState);
			CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SDKSignOutCallback();
			CSnap.Core.MonoSingleton<YiDunSDKManager>.Instance.Logout();
			break;
		}
	}

	private void On_SC_AccountCheck(IMessage iMsg)
	{
		if (((SC_AccountCheck)iMsg).IsExist)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(30087uL, 104uL, 2, DoSignOutSDK);
		}
	}

	private void On_SC_GuestBind(IMessage iMsg)
	{
		SC_GuestBind sC_GuestBind = (SC_GuestBind)iMsg;
		if (sC_GuestBind.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_GuestBind Error:{0}", sC_GuestBind.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GuestBind.ErrorCode);
		}
		else
		{
			localUserId = _tmpUserOpenId;
			ModelFacade4All.GetModel<ModelPlayer>().On_CS_UserBase();
		}
	}

	private void On_SC_HeartBeat(IMessage iMsg)
	{
	}

	private void On_SC_NotifyDailyReset(IMessage iMsg)
	{
		CumulativeLoginDays++;
	}

	public void StartUpSDK()
	{
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.Startup();
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetSignInCallBack(OnSDKSignIn);
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetSignOutCallBack(OnSDKSignOut);
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetAntiAddictionOutCallBack(OnAntiAddictionOut);
		BindSDKCallBack();
		if (Social.localUser.authenticated)
		{
			CSnapLogInstance.Publish("cache authenticated. user Name:" + Social.localUser.userName + ",user Id:" + Social.localUser.id);
		}
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.LogoutType = (Social.localUser.authenticated ? "auto" : "manual");
		_authenticationStart = DateTime.Now.Ticks;
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.AuthenticationMethod = "email";
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.Platform = "google";
		GetIpApi();
	}

	public void InitSDK()
	{
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.InitByZoneId(LocalZoneId);
	}

	private void OnSDKSignIn(bool success)
	{
		if (success)
		{
			CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetSignInCallBack(null);
			ModelFacade4All.GetModel<ModelPlayer>().IsGuest = false;
			_authenticationEnd = DateTime.Now.Ticks;
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.AuthenticationDuration = (float)(_authenticationEnd - _authenticationStart) / 1000f;
			setLoginStatusToTA("Success");
			CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.IsGuest = false;
		}
		Signals.Get<SDKSignEventSignal>().Dispatch(E_SDK_EVENT.SignIn, success);
	}

	public void BindSDKCallBack()
	{
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetAccountInfoRefreshCallBack(AccountInfoRefresh);
	}

	private void OnGuessBind(string newOpenId, string newPlatformId)
	{
		CSnapLogInstance.Publish("[SDK] OnGuessBind NewOpenId:" + newOpenId + ",NewPlatformId:" + newPlatformId + ".");
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.PlayerGuestRed);
	}

	public void BindGuset()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowScreenMask(WaitPanelType.Delayed);
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetSignInCallBack(OnSDKSignInBindGuest);
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.ChannelSignIn();
	}

	private void DoSignOutSDK()
	{
		SignOutSDK();
	}

	public void SignOutSDK(Action callBack = null)
	{
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.ClearAllData();
		_sdkSignOutCallBack = callBack;
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetSignOutCallBack(OnSDKSignOut);
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.ChannelSignOut();
	}

	public void StartListenOnSDKSignOut()
	{
		_sdkSignOutCallBack = OnSDKSignOutHandled;
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetSignOutCallBack(OnSDKSignOut);
	}

	private void OnSDKSignOutHandled()
	{
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.ClearAllData();
		ReturnToLoginState();
	}

	private void OnSDKSignInBindGuest(bool success)
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideScreenMask();
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetSignInCallBack(null);
		if (!success)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(9039uL, 104uL, 2);
		}
	}

	private void OnSDKSignOut()
	{
		_sdkSignOutCallBack?.Invoke();
		_sdkSignOutCallBack = null;
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetSignOutCallBack(null);
	}

	private void ReSwitchSDKZone()
	{
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.SetSignInCallBack(OnSDKSignIn);
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.ChangeSDKServer(LocalZoneId);
	}

	private void setLoginStatusToTA(string status)
	{
		switch (status)
		{
		case "Success":
		case "SuccessCached":
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.LoginSuccess = true;
			break;
		case "Canceled":
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.LoginFailureReason = "user_cancel";
			break;
		case "Interrupted":
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.LoginFailureReason = "interrupted";
			break;
		case "InvalidAccount":
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.LoginFailureReason = "invalid_account";
			break;
		case "Timeout":
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.LoginFailureReason = "time_out";
			break;
		case "NetworkError":
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.LoginFailureReason = "network_error";
			break;
		case "DeveloperError":
		case "InternalError":
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.UserLoginData.LoginFailureReason = "app_error";
			break;
		}
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_User_Login();
	}

	private void AccountInfoRefresh(MicaUserInfo userData)
	{
		if (userData != null)
		{
			if (userData.UNFREEZE_TIME != 0)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(LocalicationUserStatus.GetUserStatusStr(UserStatus.StatusUserBanned), "", 2, ReturnToLoginState);
				return;
			}
			string ipCheckUrl = _lst_httpServers.get_Item(_localHttpIndex).ipCheckUrl;
			string format = "{0}/global_center/guess_bind?open_id={1}&platform_id={2}&time_stamp={3}&sign={4}";
			string text = Util.GetLocalTimestampMs().ToString();
			string text2 = "px_houduan12345_ommhegsdoqx";
			string text3 = Util.ReturnMd5($"open_id={userData.OPEN_ID}&platform_id={userData.SUNBORN_PLATFORM_ID}&time_stamp={text}&key={text2}");
			string url = string.Format(format, ipCheckUrl, userData.OPEN_ID, userData.SUNBORN_PLATFORM_ID, text, text3);
			NetManager.Instance.HttpGet(url, OnMicaSDKBindGuest, 12);
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.PlayerGuestRed);
		ModelFacade4All.GetModel<ModelSetting>().ConfigurePageAccountData();
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
	}

	private void OnMicaSDKBindGuest(bool success, string content)
	{
		if (success)
		{
			BindGuessData bindGuessData = JsonUtility.FromJson<BindGuessData>(content);
			if (bindGuessData.Suceess)
			{
				CSnapLogInstance.Publish("<color=#FF5100>Guess Bind Success!!!</color>");
			}
			else
			{
				CSnapLogInstance.Publish($"<color=#FF5100>Guess Bind Error code {bindGuessData.ErrorCode}:{bindGuessData.ErrorMsg}!!!</color>");
			}
		}
		else
		{
			CSnapLogInstance.Publish("<color=#FF5100>Guess Bind Failed!!!</color>");
		}
	}

	public void GMAntiAddictionOut()
	{
		OnAntiAddictionOut(null);
	}

	private void OnAntiAddictionOut(string accessToken)
	{
		int currentState = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState();
		if (currentState == 2)
		{
			return;
		}
		isAntiAddictionKick = true;
		if (currentState == 6)
		{
			CommonClientEntryBase.ForceLogoutGame();
			return;
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(11532uL, 711uL, 8, () =>
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.ClearAllData();
			ReturnToLoginState();
		});
	}

	private ProtoCsmsg.RegionInfo AssemblyRegionData(bool isGuess)
	{
		ProtoCsmsg.RegionInfo regionInfo = new ProtoCsmsg.RegionInfo();
		regionInfo.DeviceId = NotNull(PlatformTool.Instance.GetDeviceId());
		regionInfo.RgCode = NotNull(LocalIpCountryCode);
		regionInfo.Os = NotNull(PathUtil.GetPlatformName());
		regionInfo.Ip = NotNull(LocalPlayerIp);
		regionInfo.OpId = "";
		regionInfo.OpName = "";
		regionInfo.DeviceMode = SystemInfo.deviceModel;
		regionInfo.BundleId = Application.identifier;
		regionInfo.SystemLanguage = Application.systemLanguage.ToString();
		regionInfo.DeviceType = SystemInfo.deviceType.ToString();
		regionInfo.ScreenHeight = Screen.height.ToString();
		regionInfo.ScreenWidth = Screen.width.ToString();
		try
		{
			regionInfo.SystemCountry = System.Globalization.RegionInfo.CurrentRegion.TwoLetterISORegionName;
		}
		catch (Exception arg)
		{
			CSnapLogInstance.Error($"Error in AssemblyRegionData SystemCountry: {arg}");
			regionInfo.SystemCountry = "US";
		}
		try
		{
			regionInfo.NetworkType = CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.GetNetWorkType();
			regionInfo.Manufacturer = CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.GetManufacturer();
		}
		catch (Exception arg2)
		{
			CSnapLogInstance.Error($"Error in AssemblyRegionData NetworkType: {arg2}");
			regionInfo.NetworkType = "MobileData";
			regionInfo.Manufacturer = SystemInfo.deviceModel;
		}
		return regionInfo;
	}

	private static string NotNull(string val)
	{
		return val ?? "";
	}
}
