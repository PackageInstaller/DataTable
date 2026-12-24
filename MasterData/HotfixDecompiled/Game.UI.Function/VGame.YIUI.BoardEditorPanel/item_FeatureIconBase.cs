namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class item_FeatureIconBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "item_FeatureIcon";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/item_FeatureIcon.prefab";

		public Image u_ComPic_IconImage { get; private set; }

		public Image u_ComImg_ItemRankImage { get; private set; }

		public Item_RefCardIcon_1 u_UIItem_RefCardIcon_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((item_FeatureIconBase)(this)).u_ComPic_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_IconImage")));
			((item_FeatureIconBase)(this)).u_ComImg_ItemRankImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemRankImage")));
			((item_FeatureIconBase)(this)).u_UIItem_RefCardIcon_1 = (Item_RefCardIcon_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_RefCardIcon_1>((string)("Item_RefCardIcon_1")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
