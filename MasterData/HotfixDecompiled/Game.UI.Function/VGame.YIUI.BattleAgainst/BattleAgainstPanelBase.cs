namespace VGame.YIUI.BattleAgainst
{
	public abstract class BattleAgainstPanelBase : BasePanel
	{
		public const string PkgName = "BattleAgainst";

		public const string ResName = "BattleAgainstPanel";

		public const string ResLoadPath = "VGameUI/BattleAgainst/Prefabs/BattleAgainstPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public Animator u_ComBattleAgainstPanelAnimator { get; private set; }

		public Image u_ComImg_RedImage { get; private set; }

		public Image u_ComImg_BlueImage { get; private set; }

		public RectTransform u_ComItem_AgainstPrg_BlueRectTransform { get; private set; }

		public RectTransform u_ComItem_AgainstPrg_RedRectTransform { get; private set; }

		public TextMeshProUGUI u_ComSelfRankTxtTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComEnemyRankTxtTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComEnemyTxtTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_EnemyShadowTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComSelfTxtTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SelfShadowTextMeshProUGUI { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BattleAgainstPanelBase)(this)).u_ComBattleAgainstPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattleAgainstPanelAnimator")));
			((BattleAgainstPanelBase)(this)).u_ComImg_RedImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_RedImage")));
			((BattleAgainstPanelBase)(this)).u_ComImg_BlueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_BlueImage")));
			((BattleAgainstPanelBase)(this)).u_ComItem_AgainstPrg_BlueRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_AgainstPrg_BlueRectTransform")));
			((BattleAgainstPanelBase)(this)).u_ComItem_AgainstPrg_RedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_AgainstPrg_RedRectTransform")));
			((BattleAgainstPanelBase)(this)).u_ComSelfRankTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSelfRankTxtTextMeshProUGUI")));
			((BattleAgainstPanelBase)(this)).u_ComEnemyRankTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComEnemyRankTxtTextMeshProUGUI")));
			((BattleAgainstPanelBase)(this)).u_ComEnemyTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComEnemyTxtTextMeshProUGUI")));
			((BattleAgainstPanelBase)(this)).u_ComTxt_EnemyShadowTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_EnemyShadowTextMeshProUGUI")));
			((BattleAgainstPanelBase)(this)).u_ComSelfTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSelfTxtTextMeshProUGUI")));
			((BattleAgainstPanelBase)(this)).u_ComTxt_SelfShadowTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SelfShadowTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
