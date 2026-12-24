namespace VGame.YIUI.Login
{
	public abstract class LoginPanelBase : BasePanel
	{
		public const string PkgName = "Login";

		public const string ResName = "LoginPanel";

		public const string ResLoadPath = "VGameUI/Login/Prefabs/LoginPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		public Animator u_ComLoginPanelAnimator { get; private set; }

		public UIButton u_ComBtnNoticeButton { get; private set; }

		public UIButton u_ComBtnLogOutButton { get; private set; }

		public UIButton u_ComBtnQrcodeLoginButton { get; private set; }

		public RectTransform u_ComBtn_ExitGameBtnTransform { get; private set; }

		public RectTransform u_ComContainer_ServerRectTransform { get; private set; }

		public RectTransform u_ComBtn_ServerListRectTransform { get; private set; }

		public UIButton u_ComBtn_ServerListButton { get; private set; }

		public TextMeshProUGUI u_ComText_ServerNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtnEnterGameUIButton { get; private set; }

		public RectTransform u_ComBottomRectTransform { get; private set; }

		public UIButton u_ComWeChatLoginButton { get; private set; }

		public UIButton u_ComQQLoginButton { get; private set; }

		public TextMeshProUGUI u_ComTxtGameVerTextMeshProUGUI { get; private set; }

		public RectTransform u_ComQRCodeViewRectTransform { get; private set; }

		public UIButton u_ComBtnQrcodeLoginWechatButton { get; private set; }

		public UIButton u_ComBtnQrcodeLoginQQButton { get; private set; }

		public UIEventP0 u_EventUi_WeChatClick { get; private set; }

		protected UIEventHandleP0 u_EventUi_WeChatClickHandle { get; private set; }

		public UIEventP0 u_EventUi_QQClick { get; private set; }

		protected UIEventHandleP0 u_EventUi_QQClickHandle { get; private set; }

		public UIEventP0 u_EventUi_ServerClick { get; private set; }

		protected UIEventHandleP0 u_EventUi_ServerClickHandle { get; private set; }

		public UIEventP0 u_EventAgePrompt { get; private set; }

		protected UIEventHandleP0 u_EventAgePromptHandle { get; private set; }

		public UIEventP0 u_EventUI_NoticeClick { get; private set; }

		protected UIEventHandleP0 u_EventUI_NoticeClickHandle { get; private set; }

		public UIEventP0 u_EventUI_QrcodeLoginClick { get; private set; }

		protected UIEventHandleP0 u_EventUI_QrcodeLoginClickHandle { get; private set; }

		public UIEventP0 u_EventUi_QQQrcodeClick { get; private set; }

		protected UIEventHandleP0 u_EventUi_QQQrcodeClickHandle { get; private set; }

		public UIEventP0 u_EventUi_WechatQrcodeClick { get; private set; }

		protected UIEventHandleP0 u_EventUi_WechatQrcodeClickHandle { get; private set; }

		public UIEventP0 u_EventU_EnterGameClick { get; private set; }

		protected UIEventHandleP0 u_EventU_EnterGameClickHandle { get; private set; }

		public UIEventP0 u_EventLogOut { get; private set; }

		protected UIEventHandleP0 u_EventLogOutHandle { get; private set; }

		public UIEventP0 u_EventExitGame { get; private set; }

		protected UIEventHandleP0 u_EventExitGameHandle { get; private set; }

		public UIEventP0 u_EventUI_ResRepairClick { get; private set; }

		protected UIEventHandleP0 u_EventUI_ResRepairClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((LoginPanelBase)(this)).u_ComLoginPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComLoginPanelAnimator")));
			((LoginPanelBase)(this)).u_ComBtnNoticeButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnNoticeButton")));
			((LoginPanelBase)(this)).u_ComBtnLogOutButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnLogOutButton")));
			((LoginPanelBase)(this)).u_ComBtnQrcodeLoginButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnQrcodeLoginButton")));
			((LoginPanelBase)(this)).u_ComBtn_ExitGameBtnTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ExitGameBtnTransform")));
			((LoginPanelBase)(this)).u_ComContainer_ServerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_ServerRectTransform")));
			((LoginPanelBase)(this)).u_ComBtn_ServerListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ServerListRectTransform")));
			((LoginPanelBase)(this)).u_ComBtn_ServerListButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ServerListButton")));
			((LoginPanelBase)(this)).u_ComText_ServerNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ServerNameTextMeshProUGUI")));
			((LoginPanelBase)(this)).u_ComBtnEnterGameUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnEnterGameUIButton")));
			((LoginPanelBase)(this)).u_ComBottomRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBottomRectTransform")));
			((LoginPanelBase)(this)).u_ComWeChatLoginButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComWeChatLoginButton")));
			((LoginPanelBase)(this)).u_ComQQLoginButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComQQLoginButton")));
			((LoginPanelBase)(this)).u_ComTxtGameVerTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtGameVerTextMeshProUGUI")));
			((LoginPanelBase)(this)).u_ComQRCodeViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComQRCodeViewRectTransform")));
			((LoginPanelBase)(this)).u_ComBtnQrcodeLoginWechatButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnQrcodeLoginWechatButton")));
			((LoginPanelBase)(this)).u_ComBtnQrcodeLoginQQButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnQrcodeLoginQQButton")));
			((LoginPanelBase)(this)).u_EventUi_WeChatClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUi_WeChatClick")));
			((LoginPanelBase)(this)).u_EventUi_WeChatClickHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventUi_WeChatClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUi_WeChatClickAction))));
			((LoginPanelBase)(this)).u_EventUi_QQClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUi_QQClick")));
			((LoginPanelBase)(this)).u_EventUi_QQClickHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventUi_QQClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUi_QQClickAction))));
			((LoginPanelBase)(this)).u_EventUi_ServerClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUi_ServerClick")));
			((LoginPanelBase)(this)).u_EventUi_ServerClickHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventUi_ServerClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUi_ServerClickAction))));
			((LoginPanelBase)(this)).u_EventAgePrompt = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventAgePrompt")));
			((LoginPanelBase)(this)).u_EventAgePromptHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventAgePrompt)).Add((UIEventDelegate)(new UIEventDelegate(OnEventAgePromptAction))));
			((LoginPanelBase)(this)).u_EventUI_NoticeClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUI_NoticeClick")));
			((LoginPanelBase)(this)).u_EventUI_NoticeClickHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventUI_NoticeClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUI_NoticeClickAction))));
			((LoginPanelBase)(this)).u_EventUI_QrcodeLoginClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUI_QrcodeLoginClick")));
			((LoginPanelBase)(this)).u_EventUI_QrcodeLoginClickHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventUI_QrcodeLoginClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUI_QrcodeLoginClickAction))));
			((LoginPanelBase)(this)).u_EventUi_QQQrcodeClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUi_QQQrcodeClick")));
			((LoginPanelBase)(this)).u_EventUi_QQQrcodeClickHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventUi_QQQrcodeClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUi_QQQrcodeClickAction))));
			((LoginPanelBase)(this)).u_EventUi_WechatQrcodeClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUi_WechatQrcodeClick")));
			((LoginPanelBase)(this)).u_EventUi_WechatQrcodeClickHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventUi_WechatQrcodeClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUi_WechatQrcodeClickAction))));
			((LoginPanelBase)(this)).u_EventU_EnterGameClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_EnterGameClick")));
			((LoginPanelBase)(this)).u_EventU_EnterGameClickHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventU_EnterGameClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_EnterGameClickAction))));
			((LoginPanelBase)(this)).u_EventLogOut = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventLogOut")));
			((LoginPanelBase)(this)).u_EventLogOutHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventLogOut)).Add((UIEventDelegate)(new UIEventDelegate(OnEventLogOutAction))));
			((LoginPanelBase)(this)).u_EventExitGame = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventExitGame")));
			((LoginPanelBase)(this)).u_EventExitGameHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventExitGame)).Add((UIEventDelegate)(new UIEventDelegate(OnEventExitGameAction))));
			((LoginPanelBase)(this)).u_EventUI_ResRepairClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUI_ResRepairClick")));
			((LoginPanelBase)(this)).u_EventUI_ResRepairClickHandle = (UIEventHandleP0)(((UIEventP0)(((LoginPanelBase)(this)).u_EventUI_ResRepairClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUI_ResRepairClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((LoginPanelBase)(this)).u_EventUi_WeChatClick)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventUi_WeChatClickHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventUi_QQClick)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventUi_QQClickHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventUi_ServerClick)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventUi_ServerClickHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventAgePrompt)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventAgePromptHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventUI_NoticeClick)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventUI_NoticeClickHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventUI_QrcodeLoginClick)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventUI_QrcodeLoginClickHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventUi_QQQrcodeClick)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventUi_QQQrcodeClickHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventUi_WechatQrcodeClick)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventUi_WechatQrcodeClickHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventU_EnterGameClick)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventU_EnterGameClickHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventLogOut)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventLogOutHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventExitGame)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventExitGameHandle));
			((UIEventP0)(((LoginPanelBase)(this)).u_EventUI_ResRepairClick)).Remove((UIEventHandleP0)(((LoginPanelBase)(this)).u_EventUI_ResRepairClickHandle));
		}

		protected virtual void OnEventUi_WeChatClickAction()
		{
		}

		protected virtual void OnEventUi_QQClickAction()
		{
		}

		protected virtual void OnEventUi_ServerClickAction()
		{
		}

		protected virtual void OnEventAgePromptAction()
		{
		}

		protected virtual void OnEventUI_NoticeClickAction()
		{
		}

		protected virtual void OnEventUI_QrcodeLoginClickAction()
		{
		}

		protected virtual void OnEventUi_QQQrcodeClickAction()
		{
		}

		protected virtual void OnEventUi_WechatQrcodeClickAction()
		{
		}

		protected virtual void OnEventU_EnterGameClickAction()
		{
		}

		protected virtual void OnEventLogOutAction()
		{
		}

		protected virtual void OnEventExitGameAction()
		{
		}

		protected virtual void OnEventUI_ResRepairClickAction()
		{
		}
	}
}
