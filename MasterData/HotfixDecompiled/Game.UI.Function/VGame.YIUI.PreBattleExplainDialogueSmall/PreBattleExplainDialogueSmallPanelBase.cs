namespace VGame.YIUI.PreBattleExplainDialogueSmall
{
	public abstract class PreBattleExplainDialogueSmallPanelBase : BasePanel
	{
		public const string PkgName = "PreBattleExplainDialogueSmall";

		public const string ResName = "PreBattleExplainDialogueSmallPanel";

		public const string ResLoadPath = "VGameUI/PreBattleExplainDialogueSmall/Prefabs/PreBattleExplainDialogueSmallPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(1);

		public override int Priority => 0;

		public ContentSizeFitter u_ComBackgroundContentSizeFitter { get; private set; }

		public TextMeshProUGUI u_ComDialogueTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBackgroundRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((PreBattleExplainDialogueSmallPanelBase)(this)).u_ComBackgroundContentSizeFitter = (ContentSizeFitter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ContentSizeFitter>((string)("u_ComBackgroundContentSizeFitter")));
			((PreBattleExplainDialogueSmallPanelBase)(this)).u_ComDialogueTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDialogueTextTextMeshProUGUI")));
			((PreBattleExplainDialogueSmallPanelBase)(this)).u_ComBackgroundRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBackgroundRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
