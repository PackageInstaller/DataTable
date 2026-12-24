namespace VGame.YIUI.CharacterCreatTeam
{
	public abstract class SwitchTeamViewBase : BaseView
	{
		public const string PkgName = "CharacterCreatTeam";

		public const string ResName = "SwitchTeamView";

		public const string ResLoadPath = "VGameUI/CharacterCreatTeam/Prefabs/SwitchTeamView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		protected sealed override void UIBind()
		{
			((SwitchTeamViewBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
