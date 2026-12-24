namespace VGame.YIUI.Common
{
	public abstract class commonCircleDecoBgBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "commonCircleDecoBg";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/commonCircleDecoBg.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((commonCircleDecoBgBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
