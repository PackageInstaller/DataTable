namespace VGame.YIUI.Dorm
{
	public abstract class BattleViewBase : BaseView
	{
		public const string PkgName = "Dorm";

		public const string ResName = "BattleView";

		public const string ResLoadPath = "VGameUI/Dorm/Prefabs/BattleView.prefab";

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
