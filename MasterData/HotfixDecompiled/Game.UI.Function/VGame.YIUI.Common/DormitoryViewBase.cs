namespace VGame.YIUI.Common
{
	public abstract class DormitoryViewBase : BaseView
	{
		public enum EDifferentUIheights
		{
			lobby,
			dormitory
		}

		public const string PkgName = "Common";

		public const string ResName = "DormitoryView";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/DormitoryView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIStateBinder u_ComDifferentUIheights { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public UIEventP0 u_EventClickBg { get; private set; }

		protected UIEventHandleP0 u_EventClickBgHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((DormitoryViewBase)(this)).u_ComDifferentUIheights = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDifferentUIheights")));
			((DormitoryViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((DormitoryViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((DormitoryViewBase)(this)).u_EventClickBg = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickBg")));
			((DormitoryViewBase)(this)).u_EventClickBgHandle = (UIEventHandleP0)(((UIEventP0)(((DormitoryViewBase)(this)).u_EventClickBg)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickBgAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DormitoryViewBase)(this)).u_EventClickBg)).Remove((UIEventHandleP0)(((DormitoryViewBase)(this)).u_EventClickBgHandle));
		}

		protected virtual void OnEventClickBgAction()
		{
		}

		public virtual void ApplyStateDifferentUIheights(EDifferentUIheights stateEnum)
		{
			((UIStateBinder)(((DormitoryViewBase)(this)).u_ComDifferentUIheights)).ApplyState(((int)stateEnum));
		}
	}
}
