namespace VGame.YIUI.Common
{
	public abstract class Item_Info_ContentBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Info_Content";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Info_Content.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public Image u_ComImg_LineImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Info_ContentBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_Info_ContentBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_Info_ContentBase)(this)).u_ComImg_LineImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_LineImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
