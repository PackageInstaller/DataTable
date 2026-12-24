namespace VGame.YIUI.PopupDialog
{
	public abstract class PopupDialogPanelBase : BasePanel
	{
		public const string PkgName = "PopupDialog";

		public const string ResName = "PopupDialogPanel";

		public const string ResLoadPath = "VGameUI/PopupDialog/Prefabs/PopupDialogPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 1;

		protected override float CachePanelTime => -649406715;

		public Toggle u_ComToggleToggle { get; private set; }

		public TextMeshProUGUI u_ComText_InfoTextMeshProUGUI { get; private set; }

		public UIButton u_ComButton_LaterButton { get; private set; }

		public UIButton u_ComButton_UpdateButton { get; private set; }

		public TextMeshProUGUI u_ComText_LaterTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_UpdateTextMeshProUGUI { get; private set; }

		public Animator u_ComPopupDialogPanelAnimator { get; private set; }

		public Image u_ComImageBlurImage { get; private set; }

		public RectTransform u_ComGouxuanRectTransform { get; private set; }

		public UIEventP0 u_EventClickOk { get; private set; }

		protected UIEventHandleP0 u_EventClickOkHandle { get; private set; }

		public UIEventP0 u_EventClickCancel { get; private set; }

		protected UIEventHandleP0 u_EventClickCancelHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((PopupDialogPanelBase)(this)).u_ComToggleToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComToggleToggle")));
			((PopupDialogPanelBase)(this)).u_ComText_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_InfoTextMeshProUGUI")));
			((PopupDialogPanelBase)(this)).u_ComButton_LaterButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_LaterButton")));
			((PopupDialogPanelBase)(this)).u_ComButton_UpdateButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_UpdateButton")));
			((PopupDialogPanelBase)(this)).u_ComText_LaterTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LaterTextMeshProUGUI")));
			((PopupDialogPanelBase)(this)).u_ComText_UpdateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_UpdateTextMeshProUGUI")));
			((PopupDialogPanelBase)(this)).u_ComPopupDialogPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPopupDialogPanelAnimator")));
			((PopupDialogPanelBase)(this)).u_ComImageBlurImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageBlurImage")));
			((PopupDialogPanelBase)(this)).u_ComGouxuanRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGouxuanRectTransform")));
			((PopupDialogPanelBase)(this)).u_EventClickOk = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickOk")));
			((PopupDialogPanelBase)(this)).u_EventClickOkHandle = (UIEventHandleP0)(((UIEventP0)(((PopupDialogPanelBase)(this)).u_EventClickOk)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickOkAction))));
			((PopupDialogPanelBase)(this)).u_EventClickCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCancel")));
			((PopupDialogPanelBase)(this)).u_EventClickCancelHandle = (UIEventHandleP0)(((UIEventP0)(((PopupDialogPanelBase)(this)).u_EventClickCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCancelAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PopupDialogPanelBase)(this)).u_EventClickOk)).Remove((UIEventHandleP0)(((PopupDialogPanelBase)(this)).u_EventClickOkHandle));
			((UIEventP0)(((PopupDialogPanelBase)(this)).u_EventClickCancel)).Remove((UIEventHandleP0)(((PopupDialogPanelBase)(this)).u_EventClickCancelHandle));
		}

		protected virtual void OnEventClickOkAction()
		{
		}

		protected virtual void OnEventClickCancelAction()
		{
		}
	}
}
