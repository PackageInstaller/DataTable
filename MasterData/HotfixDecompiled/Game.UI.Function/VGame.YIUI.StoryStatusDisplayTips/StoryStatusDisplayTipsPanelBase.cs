namespace VGame.YIUI.StoryStatusDisplayTips
{
	public abstract class StoryStatusDisplayTipsPanelBase : BasePanel
	{
		public const string PkgName = "StoryStatusDisplayTips";

		public const string ResName = "StoryStatusDisplayTipsPanel";

		public const string ResLoadPath = "VGameUI/StoryStatusDisplayTips/Prefabs/StoryStatusDisplayTipsPanel.prefab";

		public static string StoryStatusDisplayTipsItem = "VGameUI/StoryStatusDisplayTips/Prefabs/DependentRes/StoryStatusDisplayTipsItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public StoryStatusDisplayTipsItem u_UIStoryStatusDisplayTipsItem { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(StoryStatusDisplayTipsItem);
		}

		protected sealed override void UIBind()
		{
			((StoryStatusDisplayTipsPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((StoryStatusDisplayTipsPanelBase)(this)).u_UIStoryStatusDisplayTipsItem = (StoryStatusDisplayTipsItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StoryStatusDisplayTipsItem>((string)("StoryStatusDisplayTipsItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
