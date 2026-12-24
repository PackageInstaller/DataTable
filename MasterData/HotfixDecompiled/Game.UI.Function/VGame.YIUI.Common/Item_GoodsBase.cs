namespace VGame.YIUI.Common
{
	public abstract class Item_GoodsBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Goods";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Goods.prefab";

		public Image u_ComIconImage { get; private set; }

		public RectTransform u_ComClaimedRectTransform { get; private set; }

		public UIDataValueString u_DataName { get; private set; }

		public UIDataValueInt u_DataNum { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_GoodsBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((Item_GoodsBase)(this)).u_ComClaimedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClaimedRectTransform")));
			((Item_GoodsBase)(this)).u_DataName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataName")));
			((Item_GoodsBase)(this)).u_DataNum = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataNum")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
