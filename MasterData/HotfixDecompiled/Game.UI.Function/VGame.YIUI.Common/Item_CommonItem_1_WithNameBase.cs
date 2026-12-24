namespace VGame.YIUI.Common
{
	public abstract class Item_CommonItem_1_WithNameBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CommonItem_1_WithName";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CommonItem_1_WithName.prefab";

		public YIUIPrefabSlot u_ComSlot_AwardYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Item_CommonItem_1 u_UIItem_CommonItem_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CommonItem_1_WithNameBase)(this)).u_ComSlot_AwardYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_AwardYIUIPrefabSlot")));
			((Item_CommonItem_1_WithNameBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_CommonItem_1_WithNameBase)(this)).u_UIItem_CommonItem_1 = (Item_CommonItem_1)(YIUIFactory.InstantiateResetToFullScreen<Item_CommonItem_1>((RectTransform)(((Item_CommonItem_1_WithNameBase)(this)).u_ComSlot_AwardYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CommonItem_1"), (UIBase)(((Item_CommonItem_1_WithNameBase)(this)).u_UIItem_CommonItem_1));
			((Item_CommonItem_1_WithNameBase)(this)).u_ComSlot_AwardYIUIPrefabSlot.rumTimeChildUIBase = ((Item_CommonItem_1_WithNameBase)(this)).u_UIItem_CommonItem_1;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
