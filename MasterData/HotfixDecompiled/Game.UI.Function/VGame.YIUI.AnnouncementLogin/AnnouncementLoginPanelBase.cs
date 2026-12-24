namespace VGame.YIUI.AnnouncementLogin
{
	public abstract class AnnouncementLoginPanelBase : BasePanel
	{
		public const string PkgName = "AnnouncementLogin";

		public const string ResName = "AnnouncementLoginPanel";

		public const string ResLoadPath = "VGameUI/AnnouncementLogin/Prefabs/AnnouncementLoginPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Xor((-2097817526), (-2097817525));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComPanel_EmptyRectTransform { get; private set; }

		public RectTransform u_ComPanel_AnnouncementRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public Animator u_ComAnnouncementLoginPanelAnimator { get; private set; }

		public UIButton u_ComBtn_linkUIButton { get; private set; }

		public UIButton u_ComBtn_CancelButton { get; private set; }

		public UIEventP0 u_EventU_closPanel { get; private set; }

		protected UIEventHandleP0 u_EventU_closPanelHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((AnnouncementLoginPanelBase)(this)).u_ComPanel_EmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_EmptyRectTransform")));
			((AnnouncementLoginPanelBase)(this)).u_ComPanel_AnnouncementRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_AnnouncementRectTransform")));
			((AnnouncementLoginPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((AnnouncementLoginPanelBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((AnnouncementLoginPanelBase)(this)).u_ComAnnouncementLoginPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComAnnouncementLoginPanelAnimator")));
			((AnnouncementLoginPanelBase)(this)).u_ComBtn_linkUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_linkUIButton")));
			((AnnouncementLoginPanelBase)(this)).u_ComBtn_CancelButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CancelButton")));
			((AnnouncementLoginPanelBase)(this)).u_EventU_closPanel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_closPanel")));
			((AnnouncementLoginPanelBase)(this)).u_EventU_closPanelHandle = (UIEventHandleP0)(((UIEventP0)(((AnnouncementLoginPanelBase)(this)).u_EventU_closPanel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_closPanelAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((AnnouncementLoginPanelBase)(this)).u_EventU_closPanel)).Remove((UIEventHandleP0)(((AnnouncementLoginPanelBase)(this)).u_EventU_closPanelHandle));
		}

		protected virtual void OnEventU_closPanelAction()
		{
		}
	}
}
