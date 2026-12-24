namespace VGame.YIUI.MyIdolMessage
{
	public abstract class MyIdolMessagePanelBase : BasePanel
	{
		public const string PkgName = "MyIdolMessage";

		public const string ResName = "MyIdolMessagePanel";

		public const string ResLoadPath = "VGameUI/MyIdolMessage/Prefabs/MyIdolMessagePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public TextMeshProUGUI u_ComTXt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComMessageTitleText { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComCloseBtnRectTransform { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public UIEventP0 u_EventClickCloseBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseBtnHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((MyIdolMessagePanelBase)(this)).u_ComTXt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTXt_NumTextMeshProUGUI")));
			((MyIdolMessagePanelBase)(this)).u_ComMessageTitleText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMessageTitleText")));
			((MyIdolMessagePanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((MyIdolMessagePanelBase)(this)).u_ComCloseBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCloseBtnRectTransform")));
			((MyIdolMessagePanelBase)(this)).u_EventClickCloseBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCloseBtn")));
			((MyIdolMessagePanelBase)(this)).u_EventClickCloseBtnHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolMessagePanelBase)(this)).u_EventClickCloseBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseBtnAction))));
			((MyIdolMessagePanelBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyIdolMessagePanelBase)(this)).u_EventClickCloseBtn)).Remove((UIEventHandleP0)(((MyIdolMessagePanelBase)(this)).u_EventClickCloseBtnHandle));
		}

		protected virtual void OnEventClickCloseBtnAction()
		{
		}
	}
}
