namespace VGame.YIUI.CultivationDaySettlement
{
	public abstract class DaySettlementItemBase : BaseComponent
	{
		public const string PkgName = "CultivationDaySettlement";

		public const string ResName = "DaySettlementItem";

		public const string ResLoadPath = "VGameUI/CultivationDaySettlement/Prefabs/Item/DaySettlementItem.prefab";

		public CanvasGroup u_ComDaySettlementItemCanvasGroup { get; private set; }

		public UIAnimationAdapter u_ComDaySettlementItemUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComText_CharacterNameTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComArrangeLoopVerticalScrollRect { get; private set; }

		public CultivationPressure u_UICultivationPressure { get; private set; }

		public CultivationAttribute u_UIAttribute_0 { get; private set; }

		public CultivationAttribute u_UIAttribute_1 { get; private set; }

		public CultivationAttribute u_UIAttribute_2 { get; private set; }

		public HeadItem u_UIHeadItem { get; private set; }

		public List<CultivationAttribute> CultivationAttributeList { get; private set; }

		protected sealed override void UIBind()
		{
			((DaySettlementItemBase)(this)).u_ComDaySettlementItemCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComDaySettlementItemCanvasGroup")));
			((DaySettlementItemBase)(this)).u_ComDaySettlementItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDaySettlementItemUIAnimationAdapter")));
			((DaySettlementItemBase)(this)).u_ComText_CharacterNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_CharacterNameTextMeshProUGUI")));
			((DaySettlementItemBase)(this)).u_ComArrangeLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComArrangeLoopVerticalScrollRect")));
			((DaySettlementItemBase)(this)).u_UICultivationPressure = (CultivationPressure)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationPressure>((string)("CultivationPressure")));
			((DaySettlementItemBase)(this)).u_UIAttribute_0 = (CultivationAttribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAttribute>((string)("Attribute_0")));
			((DaySettlementItemBase)(this)).u_UIAttribute_1 = (CultivationAttribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAttribute>((string)("Attribute_1")));
			((DaySettlementItemBase)(this)).u_UIAttribute_2 = (CultivationAttribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAttribute>((string)("Attribute_2")));
			((DaySettlementItemBase)(this)).u_UIHeadItem = (HeadItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<HeadItem>((string)("HeadItem")));
			((DaySettlementItemBase)(this)).CultivationAttributeList = (List<CultivationAttribute>)(new List<CultivationAttribute>(3)
			{
				((DaySettlementItemBase)(this)).u_UIAttribute_0,
				((DaySettlementItemBase)(this)).u_UIAttribute_1,
				((DaySettlementItemBase)(this)).u_UIAttribute_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
