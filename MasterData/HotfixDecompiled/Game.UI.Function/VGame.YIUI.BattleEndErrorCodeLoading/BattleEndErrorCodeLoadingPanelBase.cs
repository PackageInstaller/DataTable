namespace VGame.YIUI.BattleEndErrorCodeLoading
{
	public abstract class BattleEndErrorCodeLoadingPanelBase : BasePanel
	{
		public const string PkgName = "BattleEndErrorCodeLoading";

		public const string ResName = "BattleEndErrorCodeLoadingPanel";

		public const string ResLoadPath = "VGameUI/BattleEndErrorCodeLoading/Prefabs/BattleEndErrorCodeLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public Animator u_ComPanel_CommonLoadingAnimator { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BattleEndErrorCodeLoadingPanelBase)(this)).u_ComPanel_CommonLoadingAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanel_CommonLoadingAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
