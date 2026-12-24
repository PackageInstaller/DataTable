namespace VGame.YIUI.Common
{
	public abstract class Item_IndicatorBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Indicator";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Effect/Item_Indicator.prefab";

		public Animator u_ComItem_IndicatorAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_IndicatorBase)(this)).u_ComItem_IndicatorAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_IndicatorAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
