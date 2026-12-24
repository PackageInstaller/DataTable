namespace VGame.YIUI.Common
{
	public abstract class Item_CardEffect_NoBgBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CardEffect_NoBg";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CardEffect_NoBg.prefab";

		public RectTransform u_ComBg_IconRectTransform { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_UpTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLineRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CardEffect_NoBgBase)(this)).u_ComBg_IconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_IconRectTransform")));
			((Item_CardEffect_NoBgBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_CardEffect_NoBgBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_CardEffect_NoBgBase)(this)).u_ComTxt_UpTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_UpTextMeshProUGUI")));
			((Item_CardEffect_NoBgBase)(this)).u_ComLineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLineRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
