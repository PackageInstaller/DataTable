namespace VGame.YIUI.BattleBreakingDefense
{
	public abstract class BattleBreakingDefensePanelBase : BasePanel
	{
		public const string PkgName = "BattleBreakingDefense";

		public const string ResName = "BattleBreakingDefensePanel";

		public const string ResLoadPath = "VGameUI/BattleBreakingDefense/Prefabs/BattleBreakingDefensePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		public Animator u_ComAnimStateAnimator { get; private set; }

		public JumpTextArea u_ComZdpf_assistJumpTextArea { get; private set; }

		public RectTransform u_ComZdpf_breakRectTransform { get; private set; }

		public JumpTextArea u_ComZdpf_breakJumpTextArea { get; private set; }

		public JumpTextArea u_ComZdpf_chanceJumpTextArea { get; private set; }

		public RectTransform u_ComZdpf_comboRectTransform { get; private set; }

		public JumpTextArea u_ComZdpf_comboJumpTextArea { get; private set; }

		public JumpTextArea u_ComZdpf_counterJumpTextArea { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleBreakingDefensePanelBase)(this)).u_ComAnimStateAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComAnimStateAnimator")));
			((BattleBreakingDefensePanelBase)(this)).u_ComZdpf_assistJumpTextArea = (JumpTextArea)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<JumpTextArea>((string)("u_ComZdpf_assistJumpTextArea")));
			((BattleBreakingDefensePanelBase)(this)).u_ComZdpf_breakRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComZdpf_breakRectTransform")));
			((BattleBreakingDefensePanelBase)(this)).u_ComZdpf_breakJumpTextArea = (JumpTextArea)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<JumpTextArea>((string)("u_ComZdpf_breakJumpTextArea")));
			((BattleBreakingDefensePanelBase)(this)).u_ComZdpf_chanceJumpTextArea = (JumpTextArea)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<JumpTextArea>((string)("u_ComZdpf_chanceJumpTextArea")));
			((BattleBreakingDefensePanelBase)(this)).u_ComZdpf_comboRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComZdpf_comboRectTransform")));
			((BattleBreakingDefensePanelBase)(this)).u_ComZdpf_comboJumpTextArea = (JumpTextArea)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<JumpTextArea>((string)("u_ComZdpf_comboJumpTextArea")));
			((BattleBreakingDefensePanelBase)(this)).u_ComZdpf_counterJumpTextArea = (JumpTextArea)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<JumpTextArea>((string)("u_ComZdpf_counterJumpTextArea")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
