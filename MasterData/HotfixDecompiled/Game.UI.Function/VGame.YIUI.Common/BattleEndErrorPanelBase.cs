namespace VGame.YIUI.Common
{
	public abstract class BattleEndErrorPanelBase : BasePanel
	{
		public const string PkgName = "Common";

		public const string ResName = "BattleEndErrorPanel";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/BattleEndErrorPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public Animator u_ComPanel_CommonLoadingAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleEndErrorPanelBase)(this)).u_ComPanel_CommonLoadingAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanel_CommonLoadingAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
