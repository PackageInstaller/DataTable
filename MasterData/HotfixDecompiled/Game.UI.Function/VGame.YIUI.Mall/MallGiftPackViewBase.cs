namespace VGame.YIUI.Mall
{
	public abstract class MallGiftPackViewBase : BaseView
	{
		public const string PkgName = "Mall";

		public const string ResName = "MallGiftPackView";

		public const string ResLoadPath = "VGameUI/Mall/Prefabs/MallGiftPackView.prefab";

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
