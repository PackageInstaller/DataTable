namespace VGame.YIUI.ScheduleTransition
{
	public abstract class ScheduleTransitionPanelBase : BasePanel
	{
		public const string PkgName = "ScheduleTransition";

		public const string ResName = "ScheduleTransitionPanel";

		public const string ResLoadPath = "VGameUI/ScheduleTransition/Prefabs/DependentRes/ScheduleTransitionPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public Animator u_ComScheduleTransitionPanelAnimator { get; private set; }

		public RawImage u_ComBG1RawImage { get; private set; }

		public UIButton u_ComButtonButton { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((ScheduleTransitionPanelBase)(this)).u_ComScheduleTransitionPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComScheduleTransitionPanelAnimator")));
			((ScheduleTransitionPanelBase)(this)).u_ComBG1RawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComBG1RawImage")));
			((ScheduleTransitionPanelBase)(this)).u_ComButtonButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButtonButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
