namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class Item_Festival_ClickLikeBtnBase : BaseComponent
	{
		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "Item_Festival_ClickLikeBtn";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_ClickLikeBtn.prefab";

		public UIEventP0 u_EventClickLikeBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickLikeBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Festival_ClickLikeBtnBase)(this)).u_EventClickLikeBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickLikeBtn")));
			((Item_Festival_ClickLikeBtnBase)(this)).u_EventClickLikeBtnHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Festival_ClickLikeBtnBase)(this)).u_EventClickLikeBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickLikeBtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Festival_ClickLikeBtnBase)(this)).u_EventClickLikeBtn)).Remove((UIEventHandleP0)(((Item_Festival_ClickLikeBtnBase)(this)).u_EventClickLikeBtnHandle));
		}

		protected virtual void OnEventClickLikeBtnAction()
		{
		}
	}
}
