namespace VGame.YIUI.CommonBigTips
{
	public abstract class CommonBigTipsPanelBase : BasePanel
	{
		public const string PkgName = "CommonBigTips";

		public const string ResName = "CommonBigTipsPanel";

		public const string ResLoadPath = "VGameUI/CommonBigTips/Prefabs/CommonBigTipsPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)2;

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComLockRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_GoUIButton { get; private set; }

		public UIButton u_ComUIBlockBGUIButton { get; private set; }

		public UIEventP0 u_EventBtnGo { get; private set; }

		protected UIEventHandleP0 u_EventBtnGoHandle { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((CommonBigTipsPanelBase)(this)).u_ComLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform")));
			((CommonBigTipsPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((CommonBigTipsPanelBase)(this)).u_ComBtn_GoUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_GoUIButton")));
			((CommonBigTipsPanelBase)(this)).u_ComUIBlockBGUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComUIBlockBGUIButton")));
			((CommonBigTipsPanelBase)(this)).u_EventBtnGo = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnGo")));
			((CommonBigTipsPanelBase)(this)).u_EventBtnGoHandle = (UIEventHandleP0)(((UIEventP0)(((CommonBigTipsPanelBase)(this)).u_EventBtnGo)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnGoAction))));
			((CommonBigTipsPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((CommonBigTipsPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((CommonBigTipsPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CommonBigTipsPanelBase)(this)).u_EventBtnGo)).Remove((UIEventHandleP0)(((CommonBigTipsPanelBase)(this)).u_EventBtnGoHandle));
			((UIEventP0)(((CommonBigTipsPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((CommonBigTipsPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventBtnGoAction()
		{
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
