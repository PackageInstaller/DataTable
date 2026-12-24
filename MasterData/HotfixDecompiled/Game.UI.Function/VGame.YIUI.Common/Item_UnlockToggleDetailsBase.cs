namespace VGame.YIUI.Common
{
	public abstract class Item_UnlockToggleDetailsBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_UnlockToggleDetails";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_UnlockToggleDetails.prefab";

		public TextMeshProUGUI u_ComDetails_textTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_PrgTextMeshProUGUI { get; private set; }

		public Item_Section u_UIItem_Section { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_UnlockToggleDetailsBase)(this)).u_ComDetails_textTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDetails_textTextMeshProUGUI")));
			((Item_UnlockToggleDetailsBase)(this)).u_ComTxt_PrgTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PrgTextMeshProUGUI")));
			((Item_UnlockToggleDetailsBase)(this)).u_UIItem_Section = (Item_Section)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Section>((string)("Item_Section")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
