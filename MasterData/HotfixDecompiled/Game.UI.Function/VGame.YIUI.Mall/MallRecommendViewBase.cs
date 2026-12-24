namespace VGame.YIUI.Mall
{
	public abstract class MallRecommendViewBase : BaseView
	{
		public const string PkgName = "Mall";

		public const string ResName = "MallRecommendView";

		public const string ResLoadPath = "VGameUI/Mall/Prefabs/MallRecommendView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		protected sealed override void UIBind()
		{
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
