namespace VGame.YIUI.MatchCommissionSettlement
{
	public abstract class Item_Reward_ItemBase : BaseComponent
	{
		public const string PkgName = "MatchCommissionSettlement";

		public const string ResName = "Item_Reward_Item";

		public const string ResLoadPath = "VGameUI/MatchCommissionSettlement/Prefabs/DependentRes/Item_Reward_Item.prefab";

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Item_CommonItem_1_Big u_UIItem_CommonItem_1_Big { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Reward_ItemBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_Reward_ItemBase)(this)).u_UIItem_CommonItem_1_Big = (Item_CommonItem_1_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1_Big>((string)("Item_CommonItem_1_Big")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
