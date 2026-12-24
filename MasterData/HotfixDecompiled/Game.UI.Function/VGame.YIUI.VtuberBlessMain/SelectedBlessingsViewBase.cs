namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class SelectedBlessingsViewBase : BaseView
	{
		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "SelectedBlessingsView";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/SelectedBlessingsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComSelectedBlessingsViewUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComScroll_TopRankLoopVerticalScrollRect { get; private set; }

		public VerticalLayoutGroup u_ComContentVerticalLayoutGroup { get; private set; }

		protected sealed override void UIBind()
		{
			((SelectedBlessingsViewBase)(this)).u_ComSelectedBlessingsViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComSelectedBlessingsViewUIAnimationAdapter")));
			((SelectedBlessingsViewBase)(this)).u_ComScroll_TopRankLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComScroll_TopRankLoopVerticalScrollRect")));
			((SelectedBlessingsViewBase)(this)).u_ComContentVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComContentVerticalLayoutGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
