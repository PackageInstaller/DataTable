namespace VGame.YIUI.CultivationDaySettlement
{
	public abstract class DaySettlementChipBoxItemBase : BaseComponent
	{
		public const string PkgName = "CultivationDaySettlement";

		public const string ResName = "DaySettlementChipBoxItem";

		public const string ResLoadPath = "VGameUI/CultivationDaySettlement/Prefabs/Item/DaySettlementChipBoxItem.prefab";

		public UIAnimationAdapter u_ComDaySettlementChipBoxItemUIAnimationAdapter_1 { get; private set; }

		public Item_ChipBoxLogic u_UIItem_ChipBoxLogic { get; private set; }

		protected sealed override void UIBind()
		{
			((DaySettlementChipBoxItemBase)(this)).u_ComDaySettlementChipBoxItemUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDaySettlementChipBoxItemUIAnimationAdapter_1")));
			((DaySettlementChipBoxItemBase)(this)).u_UIItem_ChipBoxLogic = (Item_ChipBoxLogic)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ChipBoxLogic>((string)("Item_ChipBoxLogic")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
