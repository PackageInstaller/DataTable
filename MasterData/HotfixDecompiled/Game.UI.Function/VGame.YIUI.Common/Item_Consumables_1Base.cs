namespace VGame.YIUI.Common
{
	public abstract class Item_Consumables_1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Consumables_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Consumables_1.prefab";

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComImageYIUIPrefabSlot { get; private set; }

		public Item_CommonItem_1 u_UISlot_CommonItem_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Consumables_1Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Consumables_1Base)(this)).u_ComImageYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComImageYIUIPrefabSlot")));
			((Item_Consumables_1Base)(this)).u_UISlot_CommonItem_1 = (Item_CommonItem_1)(YIUIFactory.InstantiateResetToFullScreen<Item_CommonItem_1>((RectTransform)(((Item_Consumables_1Base)(this)).u_ComImageYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISlot_CommonItem_1"), (UIBase)(((Item_Consumables_1Base)(this)).u_UISlot_CommonItem_1));
			((Item_Consumables_1Base)(this)).u_ComImageYIUIPrefabSlot.rumTimeChildUIBase = ((Item_Consumables_1Base)(this)).u_UISlot_CommonItem_1;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
