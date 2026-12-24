namespace VGame.YIUI.NewbieGuideStyle
{
	public abstract class Item_NewbieGuide_PointBase : BaseComponent
	{
		public const string PkgName = "NewbieGuideStyle";

		public const string ResName = "Item_NewbieGuide_Point";

		public const string ResLoadPath = "VGameUI/NewbieGuideStyle/Prefabs/DependentRes/Item_NewbieGuide_Point.prefab";

		public UIAnimationAdapter u_ComItem_NewbieGuide_PointUIAnimationAdapter_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_NewbieGuide_PointBase)(this)).u_ComItem_NewbieGuide_PointUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_NewbieGuide_PointUIAnimationAdapter_1")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
