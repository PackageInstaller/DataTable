namespace VGame.YIUI.Common
{
	public abstract class Item_StyleTxtContentBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_StyleTxtContent";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_StyleTxtContent.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_LineRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StyleTxtContentBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_StyleTxtContentBase)(this)).u_ComTxt_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DetailTextMeshProUGUI")));
			((Item_StyleTxtContentBase)(this)).u_ComImg_LineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LineRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
