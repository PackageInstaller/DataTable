namespace VGame.YIUI.BattleSettlementOutcome
{
	public abstract class BattleSettlementOutcomeRewardItemBase : BaseComponent
	{
		public enum ERewardType
		{
			Points,
			Fans,
			WinningPoints
		}

		public const string PkgName = "BattleSettlementOutcome";

		public const string ResName = "BattleSettlementOutcomeRewardItem";

		public const string ResLoadPath = "VGameUI/BattleSettlementOutcome/Prefabs/DependentRes/Item/BattleSettlementOutcomeRewardItem.prefab";

		public UIStateBinder u_ComRewardType { get; private set; }

		public UIAnimationAdapter u_ComBattleSettlementOutcomeRewardItemUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComText_RewardTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComText_ValueTextMeshProUGUI { get; private set; }

		public RectTransform u_ComArrowRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleSettlementOutcomeRewardItemBase)(this)).u_ComRewardType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRewardType")));
			((BattleSettlementOutcomeRewardItemBase)(this)).u_ComBattleSettlementOutcomeRewardItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleSettlementOutcomeRewardItemUIAnimationAdapter")));
			((BattleSettlementOutcomeRewardItemBase)(this)).u_ComText_RewardTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_RewardTextMeshProUGUI")));
			((BattleSettlementOutcomeRewardItemBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((BattleSettlementOutcomeRewardItemBase)(this)).u_ComText_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ValueTextMeshProUGUI")));
			((BattleSettlementOutcomeRewardItemBase)(this)).u_ComArrowRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComArrowRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateRewardType(ERewardType stateEnum)
		{
			((UIStateBinder)(((BattleSettlementOutcomeRewardItemBase)(this)).u_ComRewardType)).ApplyState(((int)stateEnum));
		}
	}
}
