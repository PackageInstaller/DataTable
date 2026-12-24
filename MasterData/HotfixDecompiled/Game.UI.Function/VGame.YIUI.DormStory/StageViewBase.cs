namespace VGame.YIUI.DormStory
{
	public abstract class StageViewBase : BaseView
	{
		public const string PkgName = "DormStory";

		public const string ResName = "StageView";

		public const string ResLoadPath = "VGameUI/DormStory/Prefabs/StageView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public SnapLoopHorizontalScrollRect u_ComSnapLoopScrollHorizontalSnapLoopHorizontalScrollRect { get; private set; }

		protected sealed override void UIBind()
		{
			((StageViewBase)(this)).u_ComSnapLoopScrollHorizontalSnapLoopHorizontalScrollRect = (SnapLoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<SnapLoopHorizontalScrollRect>((string)("u_ComSnapLoopScrollHorizontalSnapLoopHorizontalScrollRect")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
