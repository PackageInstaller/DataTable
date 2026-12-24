namespace VGame.YIUI.CultivationDaySettlement
{
	public abstract class DaySettlementStatusItemBase : BaseComponent
	{
		public const string PkgName = "CultivationDaySettlement";

		public const string ResName = "DaySettlementStatusItem";

		public const string ResLoadPath = "VGameUI/CultivationDaySettlement/Prefabs/Item/DaySettlementStatusItem.prefab";

		public TextMeshProUGUI u_ComStateNameTextMeshProUGUI { get; private set; }

		public Image u_ComStateIconImage { get; private set; }

		public RectTransform u_ComStateIconRectTransform { get; private set; }

		public UIEventP0 u_EventU_StateClick { get; private set; }

		protected UIEventHandleP0 u_EventU_StateClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((DaySettlementStatusItemBase)(this)).u_ComStateNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStateNameTextMeshProUGUI")));
			((DaySettlementStatusItemBase)(this)).u_ComStateIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComStateIconImage")));
			((DaySettlementStatusItemBase)(this)).u_ComStateIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStateIconRectTransform")));
			((DaySettlementStatusItemBase)(this)).u_EventU_StateClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_StateClick")));
			((DaySettlementStatusItemBase)(this)).u_EventU_StateClickHandle = (UIEventHandleP0)(((UIEventP0)(((DaySettlementStatusItemBase)(this)).u_EventU_StateClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_StateClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DaySettlementStatusItemBase)(this)).u_EventU_StateClick)).Remove((UIEventHandleP0)(((DaySettlementStatusItemBase)(this)).u_EventU_StateClickHandle));
		}

		protected virtual void OnEventU_StateClickAction()
		{
		}
	}
}
