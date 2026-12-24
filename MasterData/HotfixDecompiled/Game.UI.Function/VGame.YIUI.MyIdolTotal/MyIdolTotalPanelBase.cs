namespace VGame.YIUI.MyIdolTotal
{
	public abstract class MyIdolTotalPanelBase : BasePanel
	{
		public const string PkgName = "MyIdolTotal";

		public const string ResName = "MyIdolTotalPanel";

		public const string ResLoadPath = "VGameUI/MyIdolTotal/Prefabs/MyIdolTotalPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComBgRectTransform { get; private set; }

		public RectTransform u_ComBg_RewardRectTransform { get; private set; }

		public RectTransform u_ComMessageInfoRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTXt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRewardTipsRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComCloseBtnRectTransform { get; private set; }

		public commonCircleDecoBg u_UICommonCircleDecoBg { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((MyIdolTotalPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((MyIdolTotalPanelBase)(this)).u_ComBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBgRectTransform")));
			((MyIdolTotalPanelBase)(this)).u_ComBg_RewardRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_RewardRectTransform")));
			((MyIdolTotalPanelBase)(this)).u_ComMessageInfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMessageInfoRectTransform")));
			((MyIdolTotalPanelBase)(this)).u_ComTXt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTXt_NumTextMeshProUGUI")));
			((MyIdolTotalPanelBase)(this)).u_ComRewardTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRewardTipsRectTransform")));
			((MyIdolTotalPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((MyIdolTotalPanelBase)(this)).u_ComCloseBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCloseBtnRectTransform")));
			((MyIdolTotalPanelBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((MyIdolTotalPanelBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolTotalPanelBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
			((MyIdolTotalPanelBase)(this)).u_UICommonCircleDecoBg = (commonCircleDecoBg)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<commonCircleDecoBg>((string)("commonCircleDecoBg")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyIdolTotalPanelBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((MyIdolTotalPanelBase)(this)).u_EventClickCloseHandle));
		}

		protected virtual void OnEventClickCloseAction()
		{
		}
	}
}
