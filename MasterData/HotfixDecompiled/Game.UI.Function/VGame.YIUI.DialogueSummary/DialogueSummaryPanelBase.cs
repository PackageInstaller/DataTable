namespace VGame.YIUI.DialogueSummary
{
	public abstract class DialogueSummaryPanelBase : BasePanel
	{
		public const string PkgName = "DialogueSummary";

		public const string ResName = "DialogueSummaryPanel";

		public const string ResLoadPath = "VGameUI/DialogueSummary/Prefabs/DialogueSummaryPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public TextMeshProUGUI u_ComMessageTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickButton { get; private set; }

		public Animator u_ComDialogueSummaryPanelAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((DialogueSummaryPanelBase)(this)).u_ComMessageTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMessageTextMeshProUGUI")));
			((DialogueSummaryPanelBase)(this)).u_ComNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextMeshProUGUI")));
			((DialogueSummaryPanelBase)(this)).u_ComClickButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickButton")));
			((DialogueSummaryPanelBase)(this)).u_ComDialogueSummaryPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComDialogueSummaryPanelAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
