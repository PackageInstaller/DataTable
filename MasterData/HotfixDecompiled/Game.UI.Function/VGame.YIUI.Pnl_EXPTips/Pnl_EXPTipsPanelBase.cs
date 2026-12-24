namespace VGame.YIUI.Pnl_EXPTips
{
	public abstract class Pnl_EXPTipsPanelBase : BasePanel
	{
		public const string PkgName = "Pnl_EXPTips";

		public const string ResName = "Pnl_EXPTipsPanel";

		public const string ResLoadPath = "VGameUI/Pnl_EXPTips/Prefabs/Pnl_EXPTipsPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(1);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)2;

		protected override float CachePanelTime => -649406715;

		public TextMeshProUGUI u_ComW_HoldOnDescTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComW_HoldOnTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComExtraContentRectTransform { get; private set; }

		public RectTransform u_ComImgRectTransform { get; private set; }

		public UIEventP0 u_EventClose_Btn { get; private set; }

		protected UIEventHandleP0 u_EventClose_BtnHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((Pnl_EXPTipsPanelBase)(this)).u_ComW_HoldOnDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_HoldOnDescTextMeshProUGUI")));
			((Pnl_EXPTipsPanelBase)(this)).u_ComW_HoldOnTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_HoldOnTitleTextMeshProUGUI")));
			((Pnl_EXPTipsPanelBase)(this)).u_ComExtraContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComExtraContentRectTransform")));
			((Pnl_EXPTipsPanelBase)(this)).u_ComImgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImgRectTransform")));
			((Pnl_EXPTipsPanelBase)(this)).u_EventClose_Btn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose_Btn")));
			((Pnl_EXPTipsPanelBase)(this)).u_EventClose_BtnHandle = (UIEventHandleP0)(((UIEventP0)(((Pnl_EXPTipsPanelBase)(this)).u_EventClose_Btn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClose_BtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Pnl_EXPTipsPanelBase)(this)).u_EventClose_Btn)).Remove((UIEventHandleP0)(((Pnl_EXPTipsPanelBase)(this)).u_EventClose_BtnHandle));
		}

		protected virtual void OnEventClose_BtnAction()
		{
		}
	}
}
