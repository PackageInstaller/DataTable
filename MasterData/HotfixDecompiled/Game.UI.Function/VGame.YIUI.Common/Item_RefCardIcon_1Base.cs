namespace VGame.YIUI.Common
{
	public abstract class Item_RefCardIcon_1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_RefCardIcon_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_RefCardIcon_1.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_RefCardIcon_1Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
