namespace VGame.YIUI.PreBattleCharacterDialogue
{
	public abstract class PreBattleCharacterDialoguePanelBase : BasePanel
	{
		public const string PkgName = "PreBattleCharacterDialogue";

		public const string ResName = "PreBattleCharacterDialoguePanel";

		public const string ResLoadPath = "VGameUI/PreBattleCharacterDialogue/Prefabs/PreBattleCharacterDialoguePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public ContentSizeFitter u_ComBackgroundContentSizeFitter { get; private set; }

		public TextMeshProUGUI u_ComDialogueTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBackgroundRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((PreBattleCharacterDialoguePanelBase)(this)).u_ComBackgroundContentSizeFitter = (ContentSizeFitter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ContentSizeFitter>((string)("u_ComBackgroundContentSizeFitter")));
			((PreBattleCharacterDialoguePanelBase)(this)).u_ComDialogueTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDialogueTextTextMeshProUGUI")));
			((PreBattleCharacterDialoguePanelBase)(this)).u_ComBackgroundRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBackgroundRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
