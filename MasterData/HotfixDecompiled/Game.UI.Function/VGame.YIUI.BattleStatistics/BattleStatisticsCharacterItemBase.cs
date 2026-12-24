namespace VGame.YIUI.BattleStatistics
{
	public abstract class BattleStatisticsCharacterItemBase : BaseComponent
	{
		public enum ERank
		{
			First,
			Other
		}

		public const string PkgName = "BattleStatistics";

		public const string ResName = "BattleStatisticsCharacterItem";

		public const string ResLoadPath = "VGameUI/BattleStatistics/Prefabs/DependentRes/Item/BattleStatisticsCharacterItem.prefab";

		public UIStateBinder u_ComRank { get; private set; }

		public Image u_ComImageCharacterIconImage { get; private set; }

		public RectTransform u_ComImg_MVPRectTransform { get; private set; }

		public RectTransform u_ComImg_SVPRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTextNumTextMeshProUGUI { get; private set; }

		public UIDataValueString u_DataName { get; private set; }

		public UIDataValueString u_DataIPName { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleStatisticsCharacterItemBase)(this)).u_ComRank = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRank")));
			((BattleStatisticsCharacterItemBase)(this)).u_ComImageCharacterIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageCharacterIconImage")));
			((BattleStatisticsCharacterItemBase)(this)).u_ComImg_MVPRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_MVPRectTransform")));
			((BattleStatisticsCharacterItemBase)(this)).u_ComImg_SVPRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SVPRectTransform")));
			((BattleStatisticsCharacterItemBase)(this)).u_ComTextNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextNumTextMeshProUGUI")));
			((BattleStatisticsCharacterItemBase)(this)).u_DataName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataName")));
			((BattleStatisticsCharacterItemBase)(this)).u_DataIPName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataIPName")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateRank(ERank stateEnum)
		{
			((UIStateBinder)(((BattleStatisticsCharacterItemBase)(this)).u_ComRank)).ApplyState(((int)stateEnum));
		}
	}
}
