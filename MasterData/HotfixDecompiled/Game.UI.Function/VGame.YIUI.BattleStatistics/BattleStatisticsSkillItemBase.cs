namespace VGame.YIUI.BattleStatistics
{
	public abstract class BattleStatisticsSkillItemBase : BaseComponent
	{
		public const string PkgName = "BattleStatistics";

		public const string ResName = "BattleStatisticsSkillItem";

		public const string ResLoadPath = "VGameUI/BattleStatistics/Prefabs/DependentRes/Item/BattleStatisticsSkillItem.prefab";

		public Image u_ComImageBGImage { get; private set; }

		public Image u_ComImageIconImage { get; private set; }

		public TextMeshProUGUI u_ComTextNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTextCountTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComState { get; private set; }

		public RectTransform u_ComPlus_IconRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleStatisticsSkillItemBase)(this)).u_ComImageBGImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageBGImage")));
			((BattleStatisticsSkillItemBase)(this)).u_ComImageIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageIconImage")));
			((BattleStatisticsSkillItemBase)(this)).u_ComTextNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextNameTextMeshProUGUI")));
			((BattleStatisticsSkillItemBase)(this)).u_ComTextCountTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextCountTextMeshProUGUI")));
			((BattleStatisticsSkillItemBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((BattleStatisticsSkillItemBase)(this)).u_ComPlus_IconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPlus_IconRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
