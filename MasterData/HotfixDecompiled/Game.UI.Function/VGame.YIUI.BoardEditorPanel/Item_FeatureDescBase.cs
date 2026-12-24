namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class Item_FeatureDescBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "Item_FeatureDesc";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/Item_FeatureDesc.prefab";

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public Item_CoreLogic u_UIItem_CoreLogic { get; private set; }

		public Item_CoreLogic_Small u_UIItem_FeatureNameIcon { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_FeatureDescBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_FeatureDescBase)(this)).u_UIItem_CoreLogic = (Item_CoreLogic)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic>((string)("Item_CoreLogic")));
			((Item_FeatureDescBase)(this)).u_UIItem_FeatureNameIcon = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_FeatureNameIcon")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
