using System;
using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Login : UIBase
{
	private static readonly string CHANNEL_LOGO_PREFIX = "channel_";

	[Header("SDK")]
	public GameObject uiObj_sdk;

	public BoxCollider uiCollider_sdk;

	[Header("Download")]
	public GameObject uiObj_download;

	public UI2DSprite uiSprite_prog;

	public UILabel uiLabel_oprationTitle;

	public UILabel uiLabel_oprationContext;

	[Header("Login")]
	public GameObject uiObj_login;

	public GameObject uiObj_tip;

	public BoxCollider uiCol_mask;

	public GameObject uiObj_version;

	public GameObject uiObj_bundle;

	public UILabel uiLabel_version;

	public UILabel uiLabel_bundle;

	public GameObject uiObj_16plus;

	public GameObject uiObj_zh_cn;

	public GameObject uiObj_zh_tw;

	[Header("Server")]
	public GameObject uiObj_server;

	public UILabel uiLabel_server;

	public UIInput uiInput;

	public UIInput uiInput_Ip;

	public UICtrl_ServerList UICtrlServerList;

	public GameObject uiObj_serverList;

	public GameObject uiObj_logout;

	private Ctrl_Login _ctrl_login;

	private StringBuilder _sb;

	private bool _isShowServerList;

	private ProtoData_ServerStatus _select;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__SelectSdkChannel>(CallBack_SelectSdk);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__LoginSdkStart>(CallBack_LoginSdkStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__LoginSdkComplete>(CallBack_LoginSdkComplete);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__SetCurrentServer>(CallBack_SetCurrentServer);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__LoadDataStart>(CallBack_StartLoadDataProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__LoadDataUpdate>(CallBack_RefreshLoadDataProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__LoadDataComplete>(CallBack_CompleteLoadDataProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_AssetBundleDownloadStart>(CallBack_StartDownloadProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_AssetBundleDownload>(CallBack_UpdateDownloadProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_AssetBundleDownloadComplete>(CallBack_CompleteDownloadProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__SelectServer>(CallBack_SelectServer);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__LoginOutSdk>(Callback_LoginOutSdk);
		Singleton<SignalManager>.Get().Subscribe<Signal_ShaderWarmStart>(sig_ShaderWarmStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_ShaderWarmProcess>(sig_ShaderWarmProcess);
		Singleton<SignalManager>.Get().Subscribe<Signal_ShaderWarmComplete>(sig_ShaderWarmComplete);
		_ctrl_login = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Login>();
		GLMisc.SetActive(uiObj_sdk, in_enable: false);
		GLMisc.SetActive(uiObj_login, in_enable: false);
		GLMisc.SetActive(uiObj_download, in_enable: false);
		uiCollider_sdk.enabled = true;
		_sb = new StringBuilder();
		uiCol_mask.enabled = false;
		if (uiObj_logout != null)
		{
			GLMisc.SetActive(uiObj_logout, in_enable: false);
		}
		GLMisc.SetActive(uiObj_16plus, in_enable: true);
		GLMisc.SetActive(uiObj_zh_cn, in_enable: true);
		GLMisc.SetActive(uiObj_zh_tw, in_enable: false);
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		MonoSingleton<WwiseAudioMgr>.Get().PlayBGM("Music/Music_Login");
	}

	public override void RequestData()
	{
		base.RequestData();
		string bundleGameVersion = Singleton<AssetsManager>.Get().GetBundleGameVersion();
		if (string.IsNullOrEmpty(bundleGameVersion))
		{
			GLMisc.SetActive(uiObj_version, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_version, in_enable: true);
			uiLabel_version.text = bundleGameVersion;
		}
		RefreshBundleInfo();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__SelectSdkChannel>(CallBack_SelectSdk);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__LoginSdkStart>(CallBack_LoginSdkStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__LoginSdkComplete>(CallBack_LoginSdkComplete);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__SetCurrentServer>(CallBack_SetCurrentServer);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__LoadDataStart>(CallBack_StartLoadDataProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__LoadDataUpdate>(CallBack_RefreshLoadDataProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__LoadDataComplete>(CallBack_CompleteLoadDataProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_AssetBundleDownloadStart>(CallBack_StartDownloadProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_AssetBundleDownload>(CallBack_UpdateDownloadProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_AssetBundleDownloadComplete>(CallBack_CompleteDownloadProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__SelectServer>(CallBack_SelectServer);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__LoginOutSdk>(Callback_LoginOutSdk);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ShaderWarmStart>(sig_ShaderWarmStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ShaderWarmProcess>(sig_ShaderWarmProcess);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ShaderWarmComplete>(sig_ShaderWarmComplete);
		_sb?.Clear();
		_sb = null;
	}

	public void CB_GoogleChannel()
	{
		_ctrl_login.RP_GoogleChannel();
	}

	public void CB_FacebookChannel()
	{
		_ctrl_login.RP_FacebookChannel();
	}

	public void CB_QuickChannel()
	{
		_ctrl_login.RP_QuickGame();
	}

	public void CB_SdkLogin()
	{
		_ctrl_login.RP_SdkLogin();
	}

	public void CB_Login()
	{
		GLMisc.SetActive(uiObj_tip, in_enable: false);
		GLMisc.SetActive(uiObj_sdk, in_enable: false);
		GLMisc.SetActive(uiObj_login, in_enable: false);
		uiCol_mask.enabled = true;
		Singleton<SignalManager>.Get().Find<Signal_Login__LoginGame>()?.Invoke(_select);
	}

	public void CB_Enter()
	{
	}

	public void CB_CleanUp()
	{
		_ctrl_login.RP_CleanUp();
	}

	public void CB_LoginOut()
	{
		_ctrl_login.RP_LoginOut();
	}

	public void CB_Quit()
	{
	}

	public void CB_Setting()
	{
		_ctrl_login.RP_Setting();
	}

	public void CB_Show12Plus()
	{
		_ctrl_login.RP_Show12Plus();
	}

	public void CB_ShowProtocol()
	{
		_ctrl_login.RP_ShowProto();
	}

	public void CB_ShowNotice()
	{
		MonoSingleton<ChannelSDKBridge>.Get().openNotice();
	}

	public void CB_ShowServerList()
	{
	}

	private void CallBack_SelectSdk()
	{
		uiCol_mask.enabled = false;
		GLMisc.SetActive(uiObj_sdk, in_enable: true);
		GLMisc.SetActive(uiObj_download, in_enable: false);
		GLMisc.SetActive(uiObj_login, in_enable: false);
	}

	private void Callback_LoginOutSdk()
	{
		uiCol_mask.enabled = false;
		GLMisc.SetActive(uiObj_sdk, in_enable: false);
		GLMisc.SetActive(uiObj_download, in_enable: false);
		GLMisc.SetActive(uiObj_login, in_enable: false);
		uiCollider_sdk.enabled = true;
	}

	private void CallBack_LoginSdkStart()
	{
		uiCollider_sdk.enabled = false;
	}

	private void CallBack_LoginSdkComplete(AccountInfo accountInfo)
	{
		if (accountInfo != null)
		{
			GLMisc.SetActive(uiObj_sdk, in_enable: false);
			GLMisc.SetActive(uiObj_download, in_enable: false);
			GLMisc.SetActive(uiObj_server, in_enable: false);
		}
	}

	private void CallBack_SetCurrentServer(List<ProtoData_ServerStatus> listSS, ProtoData_ServerStatus current)
	{
		uiLabel_server.text = ((current != null) ? current.server_name : string.Empty);
		_select = current;
		RefreshBundleInfo();
		UICtrlServerList.RefreshData(listSS.Count);
		UICtrlServerList.SetDatas(listSS);
		GLMisc.SetActive(uiObj_serverList, _isShowServerList);
		uiCol_mask.enabled = false;
		GLMisc.SetActive(uiObj_login, in_enable: true);
		if (checkIfNoticeNeedAutoShow())
		{
			CB_ShowNotice();
		}
		string key = "AUTO_FIGHT_FOR_OLD_PLAYER";
		if (!PlayerPrefs.HasKey(key))
		{
			PlayerPrefs.SetInt(key, 1);
			Singleton<SignalManager>.Get().Find<Signal_Setting__AutoMissSet>()?.Invoke(isAuto: true);
			Singleton<GameSettingManager>.Get().Save();
		}
	}

	private bool checkIfNoticeNeedAutoShow()
	{
		bool result = false;
		string text = "";
		List<ProtoData_NoticeData> commonData = Singleton<NoticeManager>.Get().GetCommonData();
		for (int i = 0; i < commonData.Count; i++)
		{
			if (commonData.get_Item(i) != null && commonData.get_Item(i).classify == 2)
			{
				text = text + "_" + commonData.get_Item(i).ID;
			}
		}
		if (text.IsNullOrEmpty())
		{
			return false;
		}
		if (GLMisc.CheckTodayFirstTimeAndSet("TODAY_NOTICE"))
		{
			result = true;
		}
		string key = "NOTICE_ID_STR";
		if (!PlayerPrefs.HasKey(key) || PlayerPrefs.GetString(key) != text)
		{
			PlayerPrefs.SetString(key, text);
			result = true;
		}
		return result;
	}

	private void CallBack_SelectServer(ProtoData_ServerStatus select)
	{
		uiLabel_server.text = ((select != null) ? select.server_name : string.Empty);
		_select = select;
		RefreshBundleInfo();
	}

	private void CallBack_StartLoadDataProg(int max)
	{
		SSReport.login_begin();
		GLMisc.SetActive(uiObj_download, in_enable: true);
		GLMisc.SetActive(uiObj_login, in_enable: false);
		GLMisc.SetActive(uiObj_sdk, in_enable: false);
		uiSprite_prog.fillAmount = 0f;
		uiSprite_prog.color = CommonColor.C_Load;
		uiLabel_oprationTitle.text = Localization.Get("Code_System_Tips__Content08");
		_sb.Clear();
		_sb.Append("0/");
		_sb.Append(max);
		uiLabel_oprationContext.text = _sb.ToString();
	}

	private void CallBack_RefreshLoadDataProg(int prog, int max, string context)
	{
		uiSprite_prog.fillAmount = (float)prog / (float)max;
		_sb.Clear();
		_sb.Append(prog);
		_sb.Append('/');
		_sb.Append(max);
		uiLabel_oprationContext.text = _sb.ToString();
	}

	private void CallBack_CompleteLoadDataProg()
	{
		uiSprite_prog.fillAmount = 0f;
		GLMisc.SetActive(uiObj_download, in_enable: false);
	}

	private void CallBack_StartDownloadProg()
	{
		GLMisc.SetActive(uiObj_download, in_enable: true);
		GLMisc.SetActive(uiObj_login, in_enable: false);
		GLMisc.SetActive(uiObj_sdk, in_enable: false);
		uiSprite_prog.fillAmount = 0f;
		uiSprite_prog.color = CommonColor.C_DownLoad;
		uiLabel_oprationTitle.text = Localization.Get("Code_System_Tips__Content09");
		uiLabel_oprationContext.text = "--";
	}

	private void CallBack_UpdateDownloadProg(string bundleName, long processed, long total)
	{
		string value = (processed / 1048576).ToString("f2");
		string value2 = (total / 1048576).ToString("f2");
		uiSprite_prog.fillAmount = (float)processed / (float)total;
		_sb.Clear();
		_sb.Append(value);
		_sb.Append('/');
		_sb.Append(value2);
		_sb.Append("MB");
		uiLabel_oprationContext.text = _sb.ToString();
	}

	private void CallBack_CompleteDownloadProg()
	{
		uiSprite_prog.fillAmount = 1f;
		GLMisc.SetActive(uiObj_download, in_enable: false);
	}

	private void sig_ShaderWarmStart()
	{
		SSReport.data_prepare();
		GLMisc.SetActive(uiObj_download, in_enable: true);
		GLMisc.SetActive(uiObj_login, in_enable: false);
		GLMisc.SetActive(uiObj_sdk, in_enable: false);
		uiSprite_prog.fillAmount = 0f;
		uiSprite_prog.color = CommonColor.C_Load;
		if (!PlayerPrefs.HasKey("first_time_data_init"))
		{
			PlayerPrefs.SetInt("first_time_data_init", 1);
			uiLabel_oprationTitle.text = Localization.Get("Code_System_Tips__Content16");
		}
		else
		{
			uiLabel_oprationTitle.text = Localization.Get("Code_System_Tips__Content15");
		}
		uiLabel_oprationContext.text = "";
	}

	private void sig_ShaderWarmProcess(float ratio)
	{
		uiSprite_prog.fillAmount = ratio;
	}

	private void sig_ShaderWarmComplete()
	{
		uiSprite_prog.fillAmount = 1f;
		GLMisc.SetActive(uiObj_download, in_enable: false);
	}

	private void RefreshBundleInfo()
	{
		string text = ((_select != null) ? _select.id.ToString() : string.Empty);
		if (string.IsNullOrEmpty(Singleton<AssetsManager>.Get().GetBundleVersion()))
		{
			GLMisc.SetActive(uiObj_bundle, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_bundle, in_enable: true);
		uiLabel_bundle.text = text + "-" + Singleton<AssetsManager>.Get().GetBundleVersion();
	}
}
