namespace VGame.YIUI.PlotRecap
{
	public abstract class StoryDetailViewBase : BaseView
	{
		public const string PkgName = "PlotRecap";

		public const string ResName = "StoryDetailView";

		public const string ResLoadPath = "VGameUI/PlotRecap/Prefabs/StoryDetailView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public YIUIPrefabSlot u_ComNode_TopRightYIUIPrefabSlot { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComStoryTitle { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Item_DropdownMenu u_UIItem_DropdownMenu { get; private set; }

		protected sealed override void UIBind()
		{
			((StoryDetailViewBase)(this)).u_ComNode_TopRightYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComNode_TopRightYIUIPrefabSlot")));
			((StoryDetailViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((StoryDetailViewBase)(this)).u_ComStoryTitle = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryTitle")));
			((StoryDetailViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((StoryDetailViewBase)(this)).u_UIItem_DropdownMenu = (VGame.YIUI.PlotRecap.Item_DropdownMenu)(YIUIFactory.InstantiateResetToFullScreen<VGame.YIUI.PlotRecap.Item_DropdownMenu>((RectTransform)(((StoryDetailViewBase)(this)).u_ComNode_TopRightYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_DropdownMenu"), (UIBase)(((StoryDetailViewBase)(this)).u_UIItem_DropdownMenu));
			((StoryDetailViewBase)(this)).u_ComNode_TopRightYIUIPrefabSlot.rumTimeChildUIBase = ((StoryDetailViewBase)(this)).u_UIItem_DropdownMenu;
			((UIBase)(((StoryDetailViewBase)(this)).u_UIItem_DropdownMenu)).SetState((StateBindTreeNode)(((StoryDetailViewBase)(this)).u_ComNode_TopRightYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
