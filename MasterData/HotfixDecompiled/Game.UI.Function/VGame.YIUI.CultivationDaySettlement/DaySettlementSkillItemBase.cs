namespace VGame.YIUI.CultivationDaySettlement
{
	public abstract class DaySettlementSkillItemBase : BaseComponent
	{
		public enum ERank
		{
			grey,
			green,
			blue,
			purple,
			gold
		}

		public const string PkgName = "CultivationDaySettlement";

		public const string ResName = "DaySettlementSkillItem";

		public const string ResLoadPath = "VGameUI/CultivationDaySettlement/Prefabs/Item/DaySettlementSkillItem.prefab";

		public UIStateBinder u_ComRank { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public Item_SkillCard_2 u_UIItem_SkillCard_2 { get; private set; }

		protected sealed override void UIBind()
		{
			((DaySettlementSkillItemBase)(this)).u_ComRank = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRank")));
			((DaySettlementSkillItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((DaySettlementSkillItemBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((DaySettlementSkillItemBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((DaySettlementSkillItemBase)(this)).u_UIItem_SkillCard_2 = (Item_SkillCard_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SkillCard_2>((string)("Item_SkillCard_2")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateRank(ERank stateEnum)
		{
			((UIStateBinder)(((DaySettlementSkillItemBase)(this)).u_ComRank)).ApplyState(((int)stateEnum));
		}
	}
}
