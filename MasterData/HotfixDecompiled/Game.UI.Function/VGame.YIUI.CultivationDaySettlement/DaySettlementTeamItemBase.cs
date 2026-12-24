namespace VGame.YIUI.CultivationDaySettlement
{
	public abstract class DaySettlementTeamItemBase : BaseComponent
	{
		public enum EIconAndName
		{
			Fans,
			Points,
			Corebox,
			Stars
		}

		public enum EGrowth
		{
			Green,
			Red,
			None
		}

		public const string PkgName = "CultivationDaySettlement";

		public const string ResName = "DaySettlementTeamItem";

		public const string ResLoadPath = "VGameUI/CultivationDaySettlement/Prefabs/Item/DaySettlementTeamItem.prefab";

		public UIAnimationAdapter u_ComDaySettlementTeamItemUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComNode_VFXUIStateBinder_1 { get; private set; }

		public UIStateBinder u_ComGrowth { get; private set; }

		public TextMeshProUGUI u_ComFinalTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComNameTextMeshProUGUI { get; private set; }

		public UIDataValueString u_DataOriginNum { get; private set; }

		public UIDataValueString u_DataGrowthNum { get; private set; }

		protected sealed override void UIBind()
		{
			((DaySettlementTeamItemBase)(this)).u_ComDaySettlementTeamItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDaySettlementTeamItemUIAnimationAdapter")));
			((DaySettlementTeamItemBase)(this)).u_ComNode_VFXUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNode_VFXUIStateBinder_1")));
			((DaySettlementTeamItemBase)(this)).u_ComGrowth = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComGrowth")));
			((DaySettlementTeamItemBase)(this)).u_ComFinalTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComFinalTextMeshProUGUI")));
			((DaySettlementTeamItemBase)(this)).u_ComNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextMeshProUGUI")));
			((DaySettlementTeamItemBase)(this)).u_DataOriginNum = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataOriginNum")));
			((DaySettlementTeamItemBase)(this)).u_DataGrowthNum = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataGrowthNum")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIconAndName(EIconAndName stateEnum)
		{
			((UIStateBinder)(((DaySettlementTeamItemBase)(this)).u_ComNode_VFXUIStateBinder_1)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateGrowth(EGrowth stateEnum)
		{
			((UIStateBinder)(((DaySettlementTeamItemBase)(this)).u_ComGrowth)).ApplyState(((int)stateEnum));
		}
	}
}
