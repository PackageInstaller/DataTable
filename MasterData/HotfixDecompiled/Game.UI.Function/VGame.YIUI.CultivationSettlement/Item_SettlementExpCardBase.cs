namespace VGame.YIUI.CultivationSettlement
{
	public abstract class Item_SettlementExpCardBase : BaseComponent
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "Item_SettlementExpCard";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/DependentRes/Item_SettlementExpCard.prefab";

		public Item_ExpCard_Origin u_UIItem_ExpCard_Origin { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SettlementExpCardBase)(this)).u_UIItem_ExpCard_Origin = (Item_ExpCard_Origin)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_Origin>((string)("Item_ExpCard_Origin")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
