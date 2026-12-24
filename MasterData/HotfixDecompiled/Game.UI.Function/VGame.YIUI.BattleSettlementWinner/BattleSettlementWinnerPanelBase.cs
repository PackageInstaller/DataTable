namespace VGame.YIUI.BattleSettlementWinner
{
	public abstract class BattleSettlementWinnerPanelBase : BasePanel
	{
		public const string PkgName = "BattleSettlementWinner";

		public const string ResName = "BattleSettlementWinnerPanel";

		public const string ResLoadPath = "VGameUI/BattleSettlementWinner/Prefabs/BattleSettlementWinnerPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public TextMeshProUGUI u_ComTxt_NaneTextMeshProUGUI { get; private set; }

		public Animator u_ComUI_BattleSettlementWinnerAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_Nane_1TextMeshProUGUI { get; private set; }

		public RectTransform u_ComPanelWinnerNaneRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BattleSettlementWinnerPanelBase)(this)).u_ComTxt_NaneTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NaneTextMeshProUGUI")));
			((BattleSettlementWinnerPanelBase)(this)).u_ComUI_BattleSettlementWinnerAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComUI_BattleSettlementWinnerAnimator")));
			((BattleSettlementWinnerPanelBase)(this)).u_ComTxt_Nane_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Nane_1TextMeshProUGUI")));
			((BattleSettlementWinnerPanelBase)(this)).u_ComPanelWinnerNaneRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanelWinnerNaneRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
