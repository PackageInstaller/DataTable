namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class SkillStatisticsViewBase : BaseView
	{
		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "SkillStatisticsView";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/SkillStatisticsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		protected sealed override void UIBind()
		{
			((SkillStatisticsViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((SkillStatisticsViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
