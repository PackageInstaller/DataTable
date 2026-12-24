namespace VGame.YIUI.Common
{
	public abstract class Item_CoreLogic_SmallBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CoreLogic_Small";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CoreLogic_Small.prefab";

		public Image u_ComImg_ItemRankImage { get; private set; }

		public Image u_ComPic_IconImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CoreLogic_SmallBase)(this)).u_ComImg_ItemRankImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemRankImage")));
			((Item_CoreLogic_SmallBase)(this)).u_ComPic_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_IconImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
