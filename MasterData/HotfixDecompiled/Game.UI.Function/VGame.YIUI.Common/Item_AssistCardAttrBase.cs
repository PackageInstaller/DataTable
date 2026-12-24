namespace VGame.YIUI.Common
{
	public abstract class Item_AssistCardAttrBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_AssistCardAttr";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_AssistCardAttr.prefab";

		public TextMeshProUGUI u_ComTxtAttrDescTextMeshProUGUI { get; private set; }

		public Image u_ComIconImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_AssistCardAttrBase)(this)).u_ComTxtAttrDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtAttrDescTextMeshProUGUI")));
			((Item_AssistCardAttrBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
