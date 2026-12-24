namespace VGame.YIUI.Common
{
	public abstract class Item_RefCardIcon_2Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_RefCardIcon_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_RefCardIcon_2.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComIconStyle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_RefCardIcon_2Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_RefCardIcon_2Base)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_RefCardIcon_2Base)(this)).u_ComIconStyle = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIconStyle")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
