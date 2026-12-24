namespace VGame.YIUI.CultivationSettlement
{
	public abstract class Item_SettlementCoreBoxBase : BaseComponent
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "Item_SettlementCoreBox";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/DependentRes/Item_SettlementCoreBox.prefab";

		public Item_CoreBox u_UIItem_CoreBox { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SettlementCoreBoxBase)(this)).u_UIItem_CoreBox = (Item_CoreBox)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreBox>((string)("Item_CoreBox")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
