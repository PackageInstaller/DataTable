namespace VGame.YIUI.Common
{
	public abstract class Item_PVPPeak_HeadBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_PVPPeak_Head";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_PVPPeak_Head.prefab";

		public Image u_ComImg_HeadImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PVPPeak_HeadBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
