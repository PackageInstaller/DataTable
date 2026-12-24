namespace VGame.YIUI.PreBattleSystemDialogue
{
	public abstract class PreBattleSystemDialoguePanelBase : BasePanel
	{
		public const string PkgName = "PreBattleSystemDialogue";

		public const string ResName = "PreBattleSystemDialoguePanel";

		public const string ResLoadPath = "VGameUI/PreBattleSystemDialogue/Prefabs/PreBattleSystemDialoguePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Xor((-2097817526), (-2097817525));

		public override int Priority => 0;

		public ContentSizeFitter u_ComBackgroundContentSizeFitter { get; private set; }

		public TextMeshProUGUI u_ComDialogueTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBackgroundRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((PreBattleSystemDialoguePanelBase)(this)).u_ComBackgroundContentSizeFitter = (ContentSizeFitter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ContentSizeFitter>((string)("u_ComBackgroundContentSizeFitter")));
			((PreBattleSystemDialoguePanelBase)(this)).u_ComDialogueTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDialogueTextTextMeshProUGUI")));
			((PreBattleSystemDialoguePanelBase)(this)).u_ComBackgroundRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBackgroundRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
