namespace VGame.YIUI.TeamInfoDetailEntrance
{
	public abstract class TeamInfoDetailEntrancePanelBase : BasePanel
	{
		public const string PkgName = "TeamInfoDetailEntrance";

		public const string ResName = "TeamInfoDetailEntrancePanel";

		public const string ResLoadPath = "VGameUI/TeamInfoDetailEntrance/Prefabs/TeamInfoDetailEntrancePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 10;

		protected override float CachePanelTime => -649406715;

		public Animator u_ComTeamInfoDetailEntrancePanelAnimator { get; private set; }

		public UIEventP0 u_EventClickMyDetial { get; private set; }

		protected UIEventHandleP0 u_EventClickMyDetialHandle { get; private set; }

		public UIEventP0 u_EventClickEnemyDetail { get; private set; }

		protected UIEventHandleP0 u_EventClickEnemyDetailHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamInfoDetailEntrancePanelBase)(this)).u_ComTeamInfoDetailEntrancePanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTeamInfoDetailEntrancePanelAnimator")));
			((TeamInfoDetailEntrancePanelBase)(this)).u_EventClickMyDetial = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickMyDetial")));
			((TeamInfoDetailEntrancePanelBase)(this)).u_EventClickMyDetialHandle = (UIEventHandleP0)(((UIEventP0)(((TeamInfoDetailEntrancePanelBase)(this)).u_EventClickMyDetial)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickMyDetialAction))));
			((TeamInfoDetailEntrancePanelBase)(this)).u_EventClickEnemyDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickEnemyDetail")));
			((TeamInfoDetailEntrancePanelBase)(this)).u_EventClickEnemyDetailHandle = (UIEventHandleP0)(((UIEventP0)(((TeamInfoDetailEntrancePanelBase)(this)).u_EventClickEnemyDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickEnemyDetailAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((TeamInfoDetailEntrancePanelBase)(this)).u_EventClickMyDetial)).Remove((UIEventHandleP0)(((TeamInfoDetailEntrancePanelBase)(this)).u_EventClickMyDetialHandle));
			((UIEventP0)(((TeamInfoDetailEntrancePanelBase)(this)).u_EventClickEnemyDetail)).Remove((UIEventHandleP0)(((TeamInfoDetailEntrancePanelBase)(this)).u_EventClickEnemyDetailHandle));
		}

		protected virtual void OnEventClickMyDetialAction()
		{
		}

		protected virtual void OnEventClickEnemyDetailAction()
		{
		}
	}
}
