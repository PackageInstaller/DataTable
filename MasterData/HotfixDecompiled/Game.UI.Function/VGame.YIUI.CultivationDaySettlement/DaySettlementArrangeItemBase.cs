namespace VGame.YIUI.CultivationDaySettlement
{
	public abstract class DaySettlementArrangeItemBase : BaseComponent
	{
		public const string PkgName = "CultivationDaySettlement";

		public const string ResName = "DaySettlementArrangeItem";

		public const string ResLoadPath = "VGameUI/CultivationDaySettlement/Prefabs/Item/DaySettlementArrangeItem.prefab";

		public UIAnimationAdapter u_ComDaySettlementArrangeItemUIAnimationAdapter { get; private set; }

		public RectTransform u_ComLiveRectTransform { get; private set; }

		public RectTransform u_ComLiveGreatSuccessRectTransform { get; private set; }

		public RectTransform u_ComLiveNormalSuccessRectTransform { get; private set; }

		public TextMeshProUGUI u_ComLiveNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTrainingRectTransform { get; private set; }

		public RectTransform u_ComTrainingGreatSuccessRectTransform { get; private set; }

		public RectTransform u_ComTrainingNormalSuccessRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTrainingNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRestRectTransform { get; private set; }

		public TextMeshProUGUI u_ComRestTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComDateRectTransform { get; private set; }

		public TextMeshProUGUI u_ComDateTextTextMeshProUGUI { get; private set; }

		public DaySettlementStatusItem u_UIDaySettlementStatusItem { get; private set; }

		public DaySettlementSkillItem u_UIDaySettlementSkillItem { get; private set; }

		protected sealed override void UIBind()
		{
			((DaySettlementArrangeItemBase)(this)).u_ComDaySettlementArrangeItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDaySettlementArrangeItemUIAnimationAdapter")));
			((DaySettlementArrangeItemBase)(this)).u_ComLiveRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLiveRectTransform")));
			((DaySettlementArrangeItemBase)(this)).u_ComLiveGreatSuccessRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLiveGreatSuccessRectTransform")));
			((DaySettlementArrangeItemBase)(this)).u_ComLiveNormalSuccessRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLiveNormalSuccessRectTransform")));
			((DaySettlementArrangeItemBase)(this)).u_ComLiveNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLiveNameTextMeshProUGUI")));
			((DaySettlementArrangeItemBase)(this)).u_ComTrainingRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTrainingRectTransform")));
			((DaySettlementArrangeItemBase)(this)).u_ComTrainingGreatSuccessRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTrainingGreatSuccessRectTransform")));
			((DaySettlementArrangeItemBase)(this)).u_ComTrainingNormalSuccessRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTrainingNormalSuccessRectTransform")));
			((DaySettlementArrangeItemBase)(this)).u_ComTrainingNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTrainingNameTextMeshProUGUI")));
			((DaySettlementArrangeItemBase)(this)).u_ComRestRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRestRectTransform")));
			((DaySettlementArrangeItemBase)(this)).u_ComRestTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRestTextTextMeshProUGUI")));
			((DaySettlementArrangeItemBase)(this)).u_ComDateRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDateRectTransform")));
			((DaySettlementArrangeItemBase)(this)).u_ComDateTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDateTextTextMeshProUGUI")));
			((DaySettlementArrangeItemBase)(this)).u_UIDaySettlementStatusItem = (DaySettlementStatusItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<DaySettlementStatusItem>((string)("DaySettlementStatusItem")));
			((DaySettlementArrangeItemBase)(this)).u_UIDaySettlementSkillItem = (DaySettlementSkillItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<DaySettlementSkillItem>((string)("DaySettlementSkillItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
