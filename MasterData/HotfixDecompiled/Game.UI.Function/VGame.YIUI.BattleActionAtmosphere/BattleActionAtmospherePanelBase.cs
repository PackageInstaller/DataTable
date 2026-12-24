namespace VGame.YIUI.BattleActionAtmosphere
{
	public abstract class BattleActionAtmospherePanelBase : BasePanel
	{
		public const string PkgName = "BattleActionAtmosphere";

		public const string ResName = "BattleActionAtmospherePanel";

		public const string ResLoadPath = "VGameUI/BattleActionAtmosphere/Prefabs/BattleActionAtmospherePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(4);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public Animator u_ComActionAtmosphereAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_RoleIDTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComActionColor { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BattleActionAtmospherePanelBase)(this)).u_ComActionAtmosphereAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComActionAtmosphereAnimator")));
			((BattleActionAtmospherePanelBase)(this)).u_ComTxt_RoleIDTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RoleIDTextMeshProUGUI")));
			((BattleActionAtmospherePanelBase)(this)).u_ComActionColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComActionColor")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
