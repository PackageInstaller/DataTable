namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class DailyBlessingsViewBase : BaseView
	{
		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "DailyBlessingsView";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/DailyBlessingsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComDailyBlessingsViewUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComScroll_DailyRankLoopVerticalScrollRect { get; private set; }

		public VerticalLayoutGroup u_ComContentVerticalLayoutGroup { get; private set; }

		public RectTransform u_ComEmptyRectTransform { get; private set; }

		public Item_EmptyState u_UIItem_EmptyState { get; private set; }

		protected sealed override void UIBind()
		{
			((DailyBlessingsViewBase)(this)).u_ComDailyBlessingsViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDailyBlessingsViewUIAnimationAdapter")));
			((DailyBlessingsViewBase)(this)).u_ComScroll_DailyRankLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComScroll_DailyRankLoopVerticalScrollRect")));
			((DailyBlessingsViewBase)(this)).u_ComContentVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComContentVerticalLayoutGroup")));
			((DailyBlessingsViewBase)(this)).u_ComEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyRectTransform")));
			((DailyBlessingsViewBase)(this)).u_UIItem_EmptyState = (Item_EmptyState)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_EmptyState>((string)("Item_EmptyState")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
