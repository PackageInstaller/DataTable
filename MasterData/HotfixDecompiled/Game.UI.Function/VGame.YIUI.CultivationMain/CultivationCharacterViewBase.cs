namespace VGame.YIUI.CultivationMain
{
	public abstract class CultivationCharacterViewBase : BaseView
	{
		public const string PkgName = "CultivationMain";

		public const string ResName = "CultivationCharacterView";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/CultivationCharacterView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		protected sealed override void UnUIBind()
		{
		}
	}
}
