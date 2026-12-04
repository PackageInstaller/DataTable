using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Onigao.HotUpdate;
using IQIGame.USDK;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILogin : UIBaseWindow
{
	protected class UIB_UILogin
	{
		public GameObject loginInput { get; protected set; }

		public GameObject serverList { get; protected set; }

		public ExButton btn_Login { get; protected set; }

		public ExInputField input_Username { get; protected set; }

		public ExInputField input_Password { get; protected set; }

		public GameObject serverNode { get; protected set; }

		public ExButton btn_Connect { get; protected set; }

		public RectTransform img_SelectServer { get; protected set; }

		public GameObject debugBlock { get; protected set; }

		public ExText versionInfo { get; protected set; }

		public ExButton btn_SwitchAccount { get; protected set; }

		public ExButton button_Ege { get; protected set; }

		public GameObject panel { get; protected set; }

		public ExButton btn_Fullscreen { get; protected set; }

		public ExButton btn_Bulletins { get; protected set; }

		public ExButton btn_ResCheck { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("loginInput", out var value);
			loginInput = value;
			__binding.TryGetVariableValue<GameObject>("serverList", out var value2);
			serverList = value2;
			__binding.TryGetVariableValue<ExButton>("btn_Login", out var value3);
			btn_Login = value3;
			__binding.TryGetVariableValue<ExInputField>("input_Username", out var value4);
			input_Username = value4;
			__binding.TryGetVariableValue<ExInputField>("input_Password", out var value5);
			input_Password = value5;
			__binding.TryGetVariableValue<GameObject>("serverNode", out var value6);
			serverNode = value6;
			__binding.TryGetVariableValue<ExButton>("btn_Connect", out var value7);
			btn_Connect = value7;
			__binding.TryGetVariableValue<RectTransform>("img_SelectServer", out var value8);
			img_SelectServer = value8;
			__binding.TryGetVariableValue<GameObject>("debugBlock", out var value9);
			debugBlock = value9;
			__binding.TryGetVariableValue<ExText>("versionInfo", out var value10);
			versionInfo = value10;
			__binding.TryGetVariableValue<ExButton>("btn_SwitchAccount", out var value11);
			btn_SwitchAccount = value11;
			__binding.TryGetVariableValue<ExButton>("button_Ege", out var value12);
			button_Ege = value12;
			__binding.TryGetVariableValue<GameObject>("panel", out var value13);
			panel = value13;
			__binding.TryGetVariableValue<ExButton>("btn_Fullscreen", out var value14);
			btn_Fullscreen = value14;
			__binding.TryGetVariableValue<ExButton>("btn_Bulletins", out var value15);
			btn_Bulletins = value15;
			__binding.TryGetVariableValue<ExButton>("btn_ResCheck", out var value16);
			btn_ResCheck = value16;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILogin",
		layer = EUILayer.Main,
		businessType = 2
	};

	private UIN_LoginEge _loginEge;

	private bool _requestingResourceCheck;

	private bool _requestingBulletins;

	private PlayerPreferenceString gameUserName;

	private PlayerPreferenceString gamePassword;

	private UIN_OutDebugBlock outDebugBlock;

	private UIItemPool<UINServerNode> _poolServerNode;

	private Action<UINServerNode> _onSelectServerChanged;

	private LoginResponseServerInfo selectServer;

	private bool isUseSdk;

	private LoginResponseUserLogin mUserLoginResponse;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILogin ui { get; set; }

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILogin();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		Singleton<DevelopSettingModule>.Instance.Initialize();
		isUseSdk = Singleton<SDKModule>.Instance.IsSDKMode();
		_poolServerNode = InitPool<UINServerNode>(ui.serverNode);
		InitChildNode<UIN_OutDebugBlock>(ui.debugBlock, showFollowParent: true);
		_loginEge = InitChildNode<UIN_LoginEge>(ui.panel);
		_onSelectServerChanged = OnSelectServerChanged;
		ui.btn_Login.AddClickEvent(OnBtnLogin);
		ui.btn_Connect.AddClickEvent(OnBtnConnectGame);
		ui.btn_SwitchAccount.onClick.AddListener(OnBtnSwitchAccount);
		ui.btn_Fullscreen.onClick.AddListener(OnBtnFullScreen);
		ui.button_Ege.onClick.AddListener(OnButtonEge);
		ui.btn_Bulletins.AddClickEvent(OnBtnBulletins);
		ui.btn_ResCheck.AddClickEvent(OnBtnResCheck);
		ui.btn_ResCheck.SetActive(HotUpdateEntry.CanCheckResourceIntegrity);
	}

	protected override void OnShow(UIBaseData data)
	{
		InitLoginState();
		string text = ((PatchLogicUtility.CurrResVersion == null) ? "0" : PatchLogicUtility.CurrResVersion.Revision.ToString());
		ui.versionInfo.text = Application.version + "(" + text + ")";
	}

	protected override void OnHide()
	{
		if (_requestingResourceCheck)
		{
			UpdateUIMgr.CloseUI();
		}
	}

	protected override void AddMsgListeners()
	{
		if (isUseSdk)
		{
			currMsgDispatcher.AddListener<UserInfo>(MsgEventType.SDK_LOGIN_SUCCESS, OnSDKLoginSuccess);
		}
	}

	public UILogin InitLoginState()
	{
		ui.loginInput.SetActive(!isUseSdk);
		ui.serverList.SetActive(value: false);
		ui.btn_SwitchAccount.SetActive(isUseSdk && IQIUSDK.Instance.isIQICSDK());
		ui.btn_Fullscreen.SetActive(isUseSdk);
		if (!isUseSdk)
		{
			gameUserName = new PlayerPreferenceString("Game_LoginUserName", string.Empty);
			gamePassword = new PlayerPreferenceString("Game_LoginPassword", string.Empty);
			ui.input_Username.text = gameUserName;
			ui.input_Password.text = gamePassword;
		}
		return this;
	}

	public UILogin InitSelectServerList(List<LoginResponseServerInfo> serverDataLists, string lastLoginServerId)
	{
		ui.loginInput.SetActive(value: false);
		ui.serverList.SetActive(value: true);
		bool flag = !string.IsNullOrEmpty(lastLoginServerId);
		_poolServerNode.HideAll();
		if (serverDataLists == null)
		{
			LogGame.LogError("empty serverList");
			return this;
		}
		UINServerNode uINServerNode = null;
		foreach (LoginResponseServerInfo serverDataList in serverDataLists)
		{
			UINServerNode one = _poolServerNode.GetOne();
			one.InitServerInfo(serverDataList, _onSelectServerChanged);
			if (flag && serverDataList.serverId.Equals(lastLoginServerId))
			{
				uINServerNode = one;
			}
		}
		if (uINServerNode == null)
		{
			uINServerNode = ((_poolServerNode.listItems.Count > 0) ? _poolServerNode.listItems.get_Item(0) : null);
		}
		OnSelectServerChanged(uINServerNode);
		return this;
	}

	private void OnBtnLogin()
	{
		string text = ui.input_Username.text;
		string text2 = ui.input_Password.text;
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			if (!isUseSdk)
			{
				gameUserName.Value = text;
				gamePassword.Value = text2;
			}
			LoginRequestBuiltinUserLoginData loginRequestBaseData = new LoginRequestBuiltinUserLoginData
			{
				uName = text,
				pwd = text2
			};
			DoLoginUserAsync(loginRequestBaseData).Forget();
		}
	}

	private void OnSelectServerChanged(UINServerNode selectNode)
	{
		if (ui != null)
		{
			ui.img_SelectServer.SetParent(selectNode.transform);
			ui.img_SelectServer.anchoredPosition = Vector2.zero;
			ui.img_SelectServer.SetAsFirstSibling();
			selectServer = selectNode.serverInfo;
		}
	}

	private void OnBtnConnectGame()
	{
		if (mUserLoginResponse == null || selectServer == null)
		{
			return;
		}
		if (selectServer.state == 0)
		{
			NoticeModule.ShowNotice(NoticeConstant.ID_CommonConfirmBtn2, () =>
			{
				Singleton<LoginModule>.Instance.LoginGameAsync(selectServer, mUserLoginResponse).Forget();
			}, null, null, selectServer.downTimeInfo);
		}
		else
		{
			Singleton<LoginModule>.Instance.LoginGameAsync(selectServer, mUserLoginResponse).Forget();
		}
	}

	protected override void OnDispose()
	{
		mUserLoginResponse = null;
	}

	public async UniTaskVoid DoLoginUserAsync(LoginRequestBaseData loginRequestBaseData)
	{
		mUserLoginResponse = null;
		LoginResponseUserLogin loginResponseUserLogin = await Singleton<LoginModule>.Instance.LoginUserAsync(loginRequestBaseData);
		if (loginResponseUserLogin == null)
		{
			NoticeModule.ShowNoticeNoCall(NoticeConstant.ID_NET_ERROR_ON_LOGIN);
		}
		else if (loginResponseUserLogin.code != 0)
		{
			if (loginResponseUserLogin.code == 120005)
			{
				NoticeModule.ShowNotice(NoticeConstant.ID_CLIENT_VERSION_LOW, Application.Quit);
			}
			else
			{
				NoticeModule.ShowErrorNotice(loginResponseUserLogin.code);
			}
		}
		else
		{
			BuglyAgent.SetUserId(loginResponseUserLogin.data.uid);
			mUserLoginResponse = loginResponseUserLogin;
			InitSelectServerList(mUserLoginResponse.data.districts, mUserLoginResponse.data.lastLoginServerId);
		}
	}

	private void OnSDKLoginSuccess(UserInfo userInfo)
	{
		LoginRequestSDKUserLoginData loginRequestBaseData = new LoginRequestSDKUserLoginData
		{
			channelUid = userInfo.channelUid,
			channelId = userInfo.channelId,
			token = userInfo.token
		};
		DoLoginUserAsync(loginRequestBaseData).Forget();
	}

	private void OnBtnSwitchAccount()
	{
		if (Singleton<SDKModule>.Instance.IsSDKMode() && IQIUSDK.Instance.isIQICSDK())
		{
			IQIUSDK.Instance.extraFunc(ExtraFuncType.USER_CENTER);
		}
	}

	private void OnBtnFullScreen()
	{
		if (isUseSdk)
		{
			IQIUSDK.Instance.login();
		}
	}

	private void OnButtonEge()
	{
		_loginEge.Show();
	}

	private void OnBtnBulletins()
	{
		if (!_requestingBulletins && isActive)
		{
			RefreshBulletinsAndOpenAsync().Forget();
		}
	}

	private async UniTask RefreshBulletinsAndOpenAsync()
	{
		_requestingBulletins = true;
		try
		{
			await Singleton<LoginModule>.Instance.LoadLoginBulletinsAsync();
			if (isActive)
			{
				OpenUI<UIBulletins>();
			}
		}
		finally
		{
			_requestingBulletins = false;
		}
	}

	private void OnBtnResCheck()
	{
		if (_requestingResourceCheck || !isActive)
		{
			return;
		}
		NoticeModule.ShowNotice(NoticeConstant.ID_RES_CHECK, async () =>
		{
			try
			{
				_requestingResourceCheck = true;
				ui.btn_ResCheck.interactable = false;
				await ResourceRepair.RequestAsync();
			}
			finally
			{
				_requestingResourceCheck = false;
				if (ui.btn_ResCheck != null)
				{
					ui.btn_ResCheck.interactable = true;
				}
			}
		});
	}
}
