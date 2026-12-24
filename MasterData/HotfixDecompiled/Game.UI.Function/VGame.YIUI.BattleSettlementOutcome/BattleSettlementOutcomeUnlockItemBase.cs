namespace VGame.YIUI.BattleSettlementOutcome
{
	public abstract class BattleSettlementOutcomeUnlockItemBase : BaseComponent
	{
		public const string PkgName = "BattleSettlementOutcome";

		public const string ResName = "BattleSettlementOutcomeUnlockItem";

		public const string ResLoadPath = "VGameUI/BattleSettlementOutcome/Prefabs/DependentRes/Item/BattleSettlementOutcomeUnlockItem.prefab";

		public UIAnimationAdapter u_ComBattleSettlementOutcomeUnlockItemUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComText_UnlockNameTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleSettlementOutcomeUnlockItemBase)(this)).u_ComBattleSettlementOutcomeUnlockItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleSettlementOutcomeUnlockItemUIAnimationAdapter")));
			((BattleSettlementOutcomeUnlockItemBase)(this)).u_ComText_UnlockNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_UnlockNameTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
