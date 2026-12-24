namespace VGame.YIUI.ForumRoom
{
	public abstract class ForumRoomPanelBase : BasePanel
	{
		public const string PkgName = "ForumRoom";

		public const string ResName = "ForumRoomPanel";

		public const string ResLoadPath = "VGameUI/ForumRoom/Prefabs/ForumRoomPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComPanel_ListCardRectTransform { get; private set; }

		public RectTransform u_ComPanel_ListDetailRectTransform { get; private set; }

		public Animator u_ComForumViewAnimator { get; private set; }

		public Animator u_ComPanel_ListDetailAnimator { get; private set; }

		public Animator u_ComPanel_ListCardAnimator { get; private set; }

		public UIEventP0 u_EventClickPopular { get; private set; }

		protected UIEventHandleP0 u_EventClickPopularHandle { get; private set; }

		public UIEventP0 u_EventTurnBackPopular { get; private set; }

		protected UIEventHandleP0 u_EventTurnBackPopularHandle { get; private set; }

		public UIEventP0 u_EventCloseForum { get; private set; }

		protected UIEventHandleP0 u_EventCloseForumHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((ForumRoomPanelBase)(this)).u_ComPanel_ListCardRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_ListCardRectTransform")));
			((ForumRoomPanelBase)(this)).u_ComPanel_ListDetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_ListDetailRectTransform")));
			((ForumRoomPanelBase)(this)).u_ComForumViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComForumViewAnimator")));
			((ForumRoomPanelBase)(this)).u_ComPanel_ListDetailAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanel_ListDetailAnimator")));
			((ForumRoomPanelBase)(this)).u_ComPanel_ListCardAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanel_ListCardAnimator")));
			((ForumRoomPanelBase)(this)).u_EventClickPopular = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickPopular")));
			((ForumRoomPanelBase)(this)).u_EventClickPopularHandle = (UIEventHandleP0)(((UIEventP0)(((ForumRoomPanelBase)(this)).u_EventClickPopular)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickPopularAction))));
			((ForumRoomPanelBase)(this)).u_EventTurnBackPopular = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventTurnBackPopular")));
			((ForumRoomPanelBase)(this)).u_EventTurnBackPopularHandle = (UIEventHandleP0)(((UIEventP0)(((ForumRoomPanelBase)(this)).u_EventTurnBackPopular)).Add((UIEventDelegate)(new UIEventDelegate(OnEventTurnBackPopularAction))));
			((ForumRoomPanelBase)(this)).u_EventCloseForum = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseForum")));
			((ForumRoomPanelBase)(this)).u_EventCloseForumHandle = (UIEventHandleP0)(((UIEventP0)(((ForumRoomPanelBase)(this)).u_EventCloseForum)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseForumAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ForumRoomPanelBase)(this)).u_EventClickPopular)).Remove((UIEventHandleP0)(((ForumRoomPanelBase)(this)).u_EventClickPopularHandle));
			((UIEventP0)(((ForumRoomPanelBase)(this)).u_EventTurnBackPopular)).Remove((UIEventHandleP0)(((ForumRoomPanelBase)(this)).u_EventTurnBackPopularHandle));
			((UIEventP0)(((ForumRoomPanelBase)(this)).u_EventCloseForum)).Remove((UIEventHandleP0)(((ForumRoomPanelBase)(this)).u_EventCloseForumHandle));
		}

		protected virtual void OnEventClickPopularAction()
		{
		}

		protected virtual void OnEventTurnBackPopularAction()
		{
		}

		protected virtual void OnEventCloseForumAction()
		{
		}
	}
}
