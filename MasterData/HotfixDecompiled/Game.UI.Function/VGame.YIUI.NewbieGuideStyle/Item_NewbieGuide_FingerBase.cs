namespace VGame.YIUI.NewbieGuideStyle
{
	public abstract class Item_NewbieGuide_FingerBase : BaseComponent
	{
		public const string PkgName = "NewbieGuideStyle";

		public const string ResName = "Item_NewbieGuide_Finger";

		public const string ResLoadPath = "VGameUI/NewbieGuideStyle/Prefabs/DependentRes/Item_NewbieGuide_Finger.prefab";

		public UIAnimationAdapter u_ComItem_NewbieGuide_FingerUIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_NewbieGuide_FingerBase)(this)).u_ComItem_NewbieGuide_FingerUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_NewbieGuide_FingerUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
