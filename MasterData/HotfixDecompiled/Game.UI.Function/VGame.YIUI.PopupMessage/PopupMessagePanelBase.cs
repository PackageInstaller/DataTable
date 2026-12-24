namespace VGame.YIUI.PopupMessage
{
	public abstract class PopupMessagePanelBase : BasePanel
	{
		public const string PkgName = "PopupMessage";

		public const string ResName = "PopupMessagePanel";

		public const string ResLoadPath = "VGameUI/PopupMessage/Prefabs/PopupMessagePanel.prefab";

		public static string ItemGroup = "VGameUI/PopupMessage/Prefabs/DependentRes/ItemGroup.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public RectTransform u_ComBtn_ConfirmRectTransform { get; private set; }

		public RectTransform u_ComBtn_CancelRectTransform { get; private set; }

		public RectTransform u_ComBtn_CloseRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CancelTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ConfirmTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public UIButton u_ComBtn_CancelUIButton { get; private set; }

		public UIButton u_ComBtn_ConfirmUIButton { get; private set; }

		public Image u_ComImageBlurImage { get; private set; }

		public UIEventP0 u_EventCancel { get; private set; }

		protected UIEventHandleP0 u_EventCancelHandle { get; private set; }

		public UIEventP0 u_EventConfirm { get; private set; }

		protected UIEventHandleP0 u_EventConfirmHandle { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(ItemGroup);
		}

		protected sealed override void UIBind()
		{
			((PopupMessagePanelBase)(this)).u_ComBtn_ConfirmRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ConfirmRectTransform")));
			((PopupMessagePanelBase)(this)).u_ComBtn_CancelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_CancelRectTransform")));
			((PopupMessagePanelBase)(this)).u_ComBtn_CloseRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_CloseRectTransform")));
			((PopupMessagePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((PopupMessagePanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((PopupMessagePanelBase)(this)).u_ComTxt_CancelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CancelTextMeshProUGUI")));
			((PopupMessagePanelBase)(this)).u_ComTxt_ConfirmTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ConfirmTextMeshProUGUI")));
			((PopupMessagePanelBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((PopupMessagePanelBase)(this)).u_ComBtn_CancelUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CancelUIButton")));
			((PopupMessagePanelBase)(this)).u_ComBtn_ConfirmUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ConfirmUIButton")));
			((PopupMessagePanelBase)(this)).u_ComImageBlurImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageBlurImage")));
			((PopupMessagePanelBase)(this)).u_EventCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCancel")));
			((PopupMessagePanelBase)(this)).u_EventCancelHandle = (UIEventHandleP0)(((UIEventP0)(((PopupMessagePanelBase)(this)).u_EventCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCancelAction))));
			((PopupMessagePanelBase)(this)).u_EventConfirm = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventConfirm")));
			((PopupMessagePanelBase)(this)).u_EventConfirmHandle = (UIEventHandleP0)(((UIEventP0)(((PopupMessagePanelBase)(this)).u_EventConfirm)).Add((UIEventDelegate)(new UIEventDelegate(OnEventConfirmAction))));
			((PopupMessagePanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((PopupMessagePanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((PopupMessagePanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PopupMessagePanelBase)(this)).u_EventCancel)).Remove((UIEventHandleP0)(((PopupMessagePanelBase)(this)).u_EventCancelHandle));
			((UIEventP0)(((PopupMessagePanelBase)(this)).u_EventConfirm)).Remove((UIEventHandleP0)(((PopupMessagePanelBase)(this)).u_EventConfirmHandle));
			((UIEventP0)(((PopupMessagePanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((PopupMessagePanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCancelAction()
		{
		}

		protected virtual void OnEventConfirmAction()
		{
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
