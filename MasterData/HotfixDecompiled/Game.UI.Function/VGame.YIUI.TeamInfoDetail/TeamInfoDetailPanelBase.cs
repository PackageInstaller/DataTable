namespace VGame.YIUI.TeamInfoDetail
{
	public abstract class TeamInfoDetailPanelBase : BasePanel
	{
		public const string PkgName = "TeamInfoDetail";

		public const string ResName = "TeamInfoDetailPanel";

		public const string ResLoadPath = "VGameUI/TeamInfoDetail/Prefabs/TeamInfoDetailPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public BattleDetailsPopup u_UIBattleDetailsPopup { get; private set; }

		public BattleDetailsPopup u_UIBattleDetailsPopupEnemy { get; private set; }

		public VGame.YIUI.Common.Pnl_EXPTips u_UIPnl_EXPTips { get; private set; }

		public List<BattleDetailsPopup> BattleDetailsPopupList { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopup = (BattleDetailsPopup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleDetailsPopup>((string)("BattleDetailsPopup")));
			((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopupEnemy = (BattleDetailsPopup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleDetailsPopup>((string)("BattleDetailsPopupEnemy")));
			((TeamInfoDetailPanelBase)(this)).u_UIPnl_EXPTips = (Pnl_EXPTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Pnl_EXPTips>((string)("Pnl_EXPTips")));
			((TeamInfoDetailPanelBase)(this)).BattleDetailsPopupList = (List<BattleDetailsPopup>)(new List<BattleDetailsPopup>(2)
			{
				((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopup,
				((TeamInfoDetailPanelBase)(this)).u_UIBattleDetailsPopupEnemy
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
