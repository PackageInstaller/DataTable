namespace VGame.YIUI.DialogueExplain
{
	public abstract class DialogueExplainPanelBase : BasePanel
	{
		public const string PkgName = "DialogueExplain";

		public const string ResName = "DialogueExplainPanel";

		public const string ResLoadPath = "VGameUI/DialogueExplain/Prefabs/DialogueExplainPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Xor((-2097817526), (-2097817525));

		public override int Priority => 0;

		public TextMeshProUGUI u_ComMessageTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickButton { get; private set; }

		public UIButton u_ComClickSkipButton { get; private set; }

		public UIDOTweenEx u_ComDialogueExplainPanelUIDOTweenEx { get; private set; }

		public RectTransform u_ComLargeStatusRectTransform { get; private set; }

		public RectTransform u_ComBtn_SpeakerRectTransform { get; private set; }

		public RectTransform u_ComNextSkipRectTransform { get; private set; }

		protected UIEventP0 u_EventClickSkipButton { get; private set; }

		protected UIEventHandleP0 u_EventClickSkipButtonHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((DialogueExplainPanelBase)(this)).u_ComMessageTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMessageTextMeshProUGUI")));
			((DialogueExplainPanelBase)(this)).u_ComNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextMeshProUGUI")));
			((DialogueExplainPanelBase)(this)).u_ComClickButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickButton")));
			((DialogueExplainPanelBase)(this)).u_ComClickSkipButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickSkipButton")));
			((DialogueExplainPanelBase)(this)).u_ComDialogueExplainPanelUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComDialogueExplainPanelUIDOTweenEx")));
			((DialogueExplainPanelBase)(this)).u_ComLargeStatusRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLargeStatusRectTransform")));
			((DialogueExplainPanelBase)(this)).u_ComBtn_SpeakerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_SpeakerRectTransform")));
			((DialogueExplainPanelBase)(this)).u_ComNextSkipRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNextSkipRectTransform")));
			((DialogueExplainPanelBase)(this)).u_EventClickSkipButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSkipButton")));
			((DialogueExplainPanelBase)(this)).u_EventClickSkipButtonHandle = (UIEventHandleP0)(((UIEventP0)(((DialogueExplainPanelBase)(this)).u_EventClickSkipButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSkipButtonAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DialogueExplainPanelBase)(this)).u_EventClickSkipButton)).Remove((UIEventHandleP0)(((DialogueExplainPanelBase)(this)).u_EventClickSkipButtonHandle));
		}

		protected virtual void OnEventClickSkipButtonAction()
		{
		}
	}
}
