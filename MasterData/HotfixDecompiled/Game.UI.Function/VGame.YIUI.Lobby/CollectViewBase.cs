namespace VGame.YIUI.Lobby
{
	public abstract class CollectViewBase : BaseView
	{
		public const string PkgName = "Lobby";

		public const string ResName = "CollectView";

		public const string ResLoadPath = "VGameUI/Lobby/Prefabs/CollectView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComCollectViewUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public UIEventP0 u_EventClickBg { get; private set; }

		protected UIEventHandleP0 u_EventClickBgHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CollectViewBase)(this)).u_ComCollectViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCollectViewUIAnimationAdapter")));
			((CollectViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((CollectViewBase)(this)).u_EventClickBg = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickBg")));
			((CollectViewBase)(this)).u_EventClickBgHandle = (UIEventHandleP0)(((UIEventP0)(((CollectViewBase)(this)).u_EventClickBg)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickBgAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CollectViewBase)(this)).u_EventClickBg)).Remove((UIEventHandleP0)(((CollectViewBase)(this)).u_EventClickBgHandle));
		}

		protected virtual void OnEventClickBgAction()
		{
		}
	}
}
