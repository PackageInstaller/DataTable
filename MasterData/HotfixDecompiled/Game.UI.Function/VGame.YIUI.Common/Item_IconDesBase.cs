namespace VGame.YIUI.Common
{
	public abstract class Item_IconDesBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_IconDes";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_IconDes.prefab";

		public Image u_ComBg_BPBuffImage { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComDesTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_IconDesBase)(this)).u_ComBg_BPBuffImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_BPBuffImage")));
			((Item_IconDesBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_IconDesBase)(this)).u_ComDesTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDesTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
