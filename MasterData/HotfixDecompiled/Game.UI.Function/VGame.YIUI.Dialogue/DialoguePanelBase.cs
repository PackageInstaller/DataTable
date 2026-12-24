namespace VGame.YIUI.Dialogue
{
	public abstract class DialoguePanelBase : BasePanel
	{
		public const string PkgName = "Dialogue";

		public const string ResName = "DialoguePanel";

		public const string ResLoadPath = "VGameUI/Dialogue/Prefabs/DialoguePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(4);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public Animator u_ComDialoguePanelAnimator { get; private set; }

		public CanvasGroup u_ComDialoguePanelCanvasGroup { get; private set; }

		public UIAnimationAdapter u_ComDialoguePanelUIAnimationAdapter { get; private set; }

		public RectTransform u_ComBackgroundRectTransform { get; private set; }

		public TextMeshProUGUI u_ComMessageTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComMessageCanvasGroup { get; private set; }

		public TypeWriter u_ComMessageTypeWriter { get; private set; }

		public TypeWriter u_ComMessageTopTypeWriter { get; private set; }

		public UIAnimationAdapter u_ComMessageTopUIAnimationAdapter { get; private set; }

		public Image u_ComImageImage { get; private set; }

		public UIButton u_ComClickButton { get; private set; }

		public UIButton u_ComClickSkipButton { get; private set; }

		public Animator u_ComClickSkipAnimator { get; private set; }

		public RectTransform u_ComOptionsRectTransform { get; private set; }

		public RectTransform u_ComTipsTextRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTipsTextTextMeshProUGUI { get; private set; }

		public ScDialogue u_UIScDialogue { get; private set; }

		protected sealed override void UIBind()
		{
			((DialoguePanelBase)(this)).u_ComDialoguePanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComDialoguePanelAnimator")));
			((DialoguePanelBase)(this)).u_ComDialoguePanelCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComDialoguePanelCanvasGroup")));
			((DialoguePanelBase)(this)).u_ComDialoguePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDialoguePanelUIAnimationAdapter")));
			((DialoguePanelBase)(this)).u_ComBackgroundRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBackgroundRectTransform")));
			((DialoguePanelBase)(this)).u_ComMessageTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMessageTextMeshProUGUI")));
			((DialoguePanelBase)(this)).u_ComMessageCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComMessageCanvasGroup")));
			((DialoguePanelBase)(this)).u_ComMessageTypeWriter = (TypeWriter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TypeWriter>((string)("u_ComMessageTypeWriter")));
			((DialoguePanelBase)(this)).u_ComMessageTopTypeWriter = (TypeWriter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TypeWriter>((string)("u_ComMessageTopTypeWriter")));
			((DialoguePanelBase)(this)).u_ComMessageTopUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMessageTopUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((DialoguePanelBase)(this)).u_ComMessageTopUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((DialoguePanelBase)(this)).u_ComImageImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageImage")));
			((DialoguePanelBase)(this)).u_ComClickButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickButton")));
			((DialoguePanelBase)(this)).u_ComClickSkipButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickSkipButton")));
			((DialoguePanelBase)(this)).u_ComClickSkipAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComClickSkipAnimator")));
			((DialoguePanelBase)(this)).u_ComOptionsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComOptionsRectTransform")));
			((DialoguePanelBase)(this)).u_ComTipsTextRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipsTextRectTransform")));
			((DialoguePanelBase)(this)).u_ComTipsTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTipsTextTextMeshProUGUI")));
			((DialoguePanelBase)(this)).u_UIScDialogue = (ScDialogue)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<ScDialogue>((string)("ScDialogue")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
