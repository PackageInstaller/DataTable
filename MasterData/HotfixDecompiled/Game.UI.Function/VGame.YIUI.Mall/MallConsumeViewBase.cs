namespace VGame.YIUI.Mall
{
	public abstract class MallConsumeViewBase : BaseView
	{
		public const string PkgName = "Mall";

		public const string ResName = "MallConsumeView";

		public const string ResLoadPath = "VGameUI/Mall/Prefabs/MallConsumeView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		protected sealed override void UIBind()
		{
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
