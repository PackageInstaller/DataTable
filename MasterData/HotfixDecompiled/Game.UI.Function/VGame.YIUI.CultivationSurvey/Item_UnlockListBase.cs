namespace VGame.YIUI.CultivationSurvey
{
	public abstract class Item_UnlockListBase : BaseComponent
	{
		public const string PkgName = "CultivationSurvey";

		public const string ResName = "Item_UnlockList";

		public const string ResLoadPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_UnlockList.prefab";

		public Item_UnlockDetails u_UIItem_UnlockDetails { get; private set; }

		public Item_UnlockDetails u_UIItem_UnlockDetails_1 { get; private set; }

		public List<Item_UnlockDetails> Item_UnlockDetailsList { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_UnlockListBase)(this)).u_UIItem_UnlockDetails = (Item_UnlockDetails)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_UnlockDetails>((string)("Item_UnlockDetails")));
			((Item_UnlockListBase)(this)).u_UIItem_UnlockDetails_1 = (Item_UnlockDetails)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_UnlockDetails>((string)("Item_UnlockDetails_1")));
			((Item_UnlockListBase)(this)).Item_UnlockDetailsList = (List<Item_UnlockDetails>)(new List<Item_UnlockDetails>(2)
			{
				((Item_UnlockListBase)(this)).u_UIItem_UnlockDetails,
				((Item_UnlockListBase)(this)).u_UIItem_UnlockDetails_1
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
