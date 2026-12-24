namespace VGame.YIUI.Common
{
	public abstract class Item_RefCardIcon_3Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_RefCardIcon_3";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_RefCardIcon_3.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComLableRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_RefCardIcon_3Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_RefCardIcon_3Base)(this)).u_ComLableRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLableRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
