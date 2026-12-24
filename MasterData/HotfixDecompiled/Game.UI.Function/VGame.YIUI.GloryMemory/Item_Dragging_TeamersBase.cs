namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_Dragging_TeamersBase : BaseComponent
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_Dragging_Teamers";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_Dragging_Teamers.prefab";

		public Item_Dragging_Teamers_Cell u_UIItem_Dragging_Teamers_Cell_4 { get; private set; }

		public Item_Dragging_Teamers_Cell u_UIItem_Dragging_Teamers_Cell_3 { get; private set; }

		public Item_Dragging_Teamers_Cell u_UIItem_Dragging_Teamers_Cell_2 { get; private set; }

		public Item_Dragging_Teamers_Cell u_UIItem_Dragging_Teamers_Cell_1 { get; private set; }

		public List<Item_Dragging_Teamers_Cell> Item_Dragging_Teamers_CellList { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Dragging_TeamersBase)(this)).u_UIItem_Dragging_Teamers_Cell_4 = (Item_Dragging_Teamers_Cell)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Dragging_Teamers_Cell>((string)("Item_Dragging_Teamers_Cell_4")));
			((Item_Dragging_TeamersBase)(this)).u_UIItem_Dragging_Teamers_Cell_3 = (Item_Dragging_Teamers_Cell)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Dragging_Teamers_Cell>((string)("Item_Dragging_Teamers_Cell_3")));
			((Item_Dragging_TeamersBase)(this)).u_UIItem_Dragging_Teamers_Cell_2 = (Item_Dragging_Teamers_Cell)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Dragging_Teamers_Cell>((string)("Item_Dragging_Teamers_Cell_2")));
			((Item_Dragging_TeamersBase)(this)).u_UIItem_Dragging_Teamers_Cell_1 = (Item_Dragging_Teamers_Cell)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Dragging_Teamers_Cell>((string)("Item_Dragging_Teamers_Cell_1")));
			((Item_Dragging_TeamersBase)(this)).Item_Dragging_Teamers_CellList = (List<Item_Dragging_Teamers_Cell>)(new List<Item_Dragging_Teamers_Cell>(4)
			{
				((Item_Dragging_TeamersBase)(this)).u_UIItem_Dragging_Teamers_Cell_4,
				((Item_Dragging_TeamersBase)(this)).u_UIItem_Dragging_Teamers_Cell_3,
				((Item_Dragging_TeamersBase)(this)).u_UIItem_Dragging_Teamers_Cell_2,
				((Item_Dragging_TeamersBase)(this)).u_UIItem_Dragging_Teamers_Cell_1
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
