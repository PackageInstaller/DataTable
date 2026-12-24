namespace VGame.YIUI.Phone
{
	public abstract class FriendViewBase : BaseView
	{
		public const string PkgName = "Phone";

		public const string ResName = "FriendView";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/FriendView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		protected sealed override void UIBind()
		{
			((FriendViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
