namespace VGame.YIUI.Common
{
	public abstract class Item_CoreBox_Features_1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CoreBox_Features_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CoreBox_Features_1.prefab";

		public YIUIPrefabSlot u_ComSlot_Item_CoreLogicYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public Item_CoreLogic u_UISlot_Item_CoreLogic { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CoreBox_Features_1Base)(this)).u_ComSlot_Item_CoreLogicYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_CoreLogicYIUIPrefabSlot")));
			((Item_CoreBox_Features_1Base)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_CoreBox_Features_1Base)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_CoreBox_Features_1Base)(this)).u_UISlot_Item_CoreLogic = (Item_CoreLogic)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic>((RectTransform)(((Item_CoreBox_Features_1Base)(this)).u_ComSlot_Item_CoreLogicYIUIPrefabSlot.rectTransform)));
			((Item_CoreBox_Features_1Base)(this)).u_ComSlot_Item_CoreLogicYIUIPrefabSlot.rumTimeChildUIBase = ((Item_CoreBox_Features_1Base)(this)).u_UISlot_Item_CoreLogic;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
