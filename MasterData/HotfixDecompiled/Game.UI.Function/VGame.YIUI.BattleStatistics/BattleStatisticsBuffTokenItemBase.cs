namespace VGame.YIUI.BattleStatistics
{
	public abstract class BattleStatisticsBuffTokenItemBase : BaseComponent
	{
		public enum EColor
		{
			Focus,
			Dodge,
			Crush,
			Block
		}

		public const string PkgName = "BattleStatistics";

		public const string ResName = "BattleStatisticsBuffTokenItem";

		public const string ResLoadPath = "VGameUI/BattleStatistics/Prefabs/DependentRes/Item/BattleStatisticsBuffTokenItem.prefab";

		public UIStateBinder u_ComColor { get; private set; }

		public UIAnimationAdapter u_ComBattleStatisticsBuffTokenItemUIAnimationAdapter { get; private set; }

		public Image u_ComBuffTokenIconImage { get; private set; }

		public TextMeshProUGUI u_ComTextCountTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleStatisticsBuffTokenItemBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((BattleStatisticsBuffTokenItemBase)(this)).u_ComBattleStatisticsBuffTokenItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleStatisticsBuffTokenItemUIAnimationAdapter")));
			((BattleStatisticsBuffTokenItemBase)(this)).u_ComBuffTokenIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBuffTokenIconImage")));
			((BattleStatisticsBuffTokenItemBase)(this)).u_ComTextCountTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextCountTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((BattleStatisticsBuffTokenItemBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}
	}
}
