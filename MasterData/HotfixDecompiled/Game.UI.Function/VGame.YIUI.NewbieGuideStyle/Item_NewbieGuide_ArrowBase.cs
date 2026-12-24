namespace VGame.YIUI.NewbieGuideStyle
{
	public abstract class Item_NewbieGuide_ArrowBase : BaseComponent
	{
		public const string PkgName = "NewbieGuideStyle";

		public const string ResName = "Item_NewbieGuide_Arrow";

		public const string ResLoadPath = "VGameUI/NewbieGuideStyle/Prefabs/DependentRes/Item_NewbieGuide_Arrow.prefab";

		public UIAnimationAdapter u_ComItem_NewbieGuide_ArrowUIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_NewbieGuide_ArrowBase)(this)).u_ComItem_NewbieGuide_ArrowUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_NewbieGuide_ArrowUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
