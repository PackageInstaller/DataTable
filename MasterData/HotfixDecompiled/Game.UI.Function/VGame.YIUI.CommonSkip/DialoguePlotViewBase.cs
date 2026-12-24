namespace VGame.YIUI.CommonSkip
{
	public abstract class DialoguePlotViewBase : BaseView
	{
		public const string PkgName = "CommonSkip";

		public const string ResName = "DialoguePlotView";

		public const string ResLoadPath = "VGameUI/CommonSkip/Prefabs/DialoguePlotView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public UIEventP0 u_EventOnCloseBtnClick { get; private set; }

		protected UIEventHandleP0 u_EventOnCloseBtnClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((DialoguePlotViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((DialoguePlotViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((DialoguePlotViewBase)(this)).u_EventOnCloseBtnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnCloseBtnClick")));
			((DialoguePlotViewBase)(this)).u_EventOnCloseBtnClickHandle = (UIEventHandleP0)(((UIEventP0)(((DialoguePlotViewBase)(this)).u_EventOnCloseBtnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnCloseBtnClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DialoguePlotViewBase)(this)).u_EventOnCloseBtnClick)).Remove((UIEventHandleP0)(((DialoguePlotViewBase)(this)).u_EventOnCloseBtnClickHandle));
		}

		protected virtual void OnEventOnCloseBtnClickAction()
		{
		}
	}
}
