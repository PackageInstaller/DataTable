namespace VGame.YIUI.TeamEditor
{
	public abstract class TeamEditorPanelBase : BasePanel
	{
		public const string PkgName = "TeamEditor";

		public const string ResName = "TeamEditorPanel";

		public const string ResLoadPath = "VGameUI/TeamEditor/Prefabs/TeamEditorPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 9;

		public CanvasGroup u_ComW_TeamRootCanvasGroup { get; private set; }

		public CanvasGroup u_ComW_BackUpSlotCanvasGroup { get; private set; }

		public CanvasGroup u_ComW_TeamTacticCanvasGroup { get; private set; }

		public RectTransform u_ComRT_EmptyCoverRectTransform { get; private set; }

		public RectTransform u_ComRT_RIghtRectTransform { get; private set; }

		public RectTransform u_ComRT_LeftRectTransform { get; private set; }

		public RectTransform u_ComRT_TeamViewportRectTransform { get; private set; }

		public RectTransform u_ComRT_TacticRootRectTransform { get; private set; }

		public UnityEngine.UI.LoopVerticalScrollRect u_ComW_BackUpLoopVerticalScrollRect { get; private set; }

		public DragItemSlot u_ComRT_RecycleSlotDragItemSlot { get; private set; }

		public RectTransform u_ComRT_CoreRootRectTransform { get; private set; }

		public Image u_ComW_TeamTacticImage { get; private set; }

		public UIButton u_ComW_CloseBtnButton { get; private set; }

		public DragItemGroup u_ComRT_CoreRootDragItemGroup { get; private set; }

		public RectTransform u_ComRT_TeamGroupRectTransform { get; private set; }

		public Image u_ComW_BackUpImage { get; private set; }

		public UIDOTweenEx u_ComUI_TeamEditorUIDOTweenEx { get; private set; }

		public TextMeshProUGUI u_ComCountDownHintTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCountDownHintRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_countdownTextMeshProUGUI { get; private set; }

		public RectTransform u_ComExtraRootRectTransform { get; private set; }

		public Animator u_ComTeamEditorPanelAnimator { get; private set; }

		public RectTransform u_ComUI_Button_CaiCaiZiSpecialRectTransform { get; private set; }

		public Animator u_ComTeamMemberItemAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_ChatTextMeshProUGUI { get; private set; }

		public UIButton u_ComUI_Button_CaiCaiZiSpecial_001Button { get; private set; }

		public RectTransform u_ComEmptyListRectTransform { get; private set; }

		public Animator u_ComBigBtn_HackAnimator { get; private set; }

		public UIButton u_ComBigBtn_HackYIUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamEditorPanelBase)(this)).u_ComW_TeamRootCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComW_TeamRootCanvasGroup")));
			((TeamEditorPanelBase)(this)).u_ComW_BackUpSlotCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComW_BackUpSlotCanvasGroup")));
			((TeamEditorPanelBase)(this)).u_ComW_TeamTacticCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComW_TeamTacticCanvasGroup")));
			((TeamEditorPanelBase)(this)).u_ComRT_EmptyCoverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_EmptyCoverRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComRT_RIghtRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_RIghtRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComRT_LeftRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_LeftRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComRT_TeamViewportRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_TeamViewportRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComRT_TacticRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_TacticRootRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComW_BackUpLoopVerticalScrollRect = (UnityEngine.UI.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.LoopVerticalScrollRect>((string)("u_ComW_BackUpLoopVerticalScrollRect")));
			((TeamEditorPanelBase)(this)).u_ComRT_RecycleSlotDragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComRT_RecycleSlotDragItemSlot")));
			((TeamEditorPanelBase)(this)).u_ComRT_CoreRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_CoreRootRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComW_TeamTacticImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_TeamTacticImage")));
			((TeamEditorPanelBase)(this)).u_ComW_CloseBtnButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_CloseBtnButton")));
			((TeamEditorPanelBase)(this)).u_ComRT_CoreRootDragItemGroup = (DragItemGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemGroup>((string)("u_ComRT_CoreRootDragItemGroup")));
			((TeamEditorPanelBase)(this)).u_ComRT_TeamGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_TeamGroupRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComW_BackUpImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_BackUpImage")));
			((TeamEditorPanelBase)(this)).u_ComUI_TeamEditorUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComUI_TeamEditorUIDOTweenEx")));
			((TeamEditorPanelBase)(this)).u_ComCountDownHintTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCountDownHintTextTextMeshProUGUI")));
			((TeamEditorPanelBase)(this)).u_ComCountDownHintRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCountDownHintRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComTxt_countdownTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_countdownTextMeshProUGUI")));
			((TeamEditorPanelBase)(this)).u_ComExtraRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComExtraRootRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComTeamEditorPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTeamEditorPanelAnimator")));
			((TeamEditorPanelBase)(this)).u_ComUI_Button_CaiCaiZiSpecialRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_Button_CaiCaiZiSpecialRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComTeamMemberItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTeamMemberItemAnimator")));
			((TeamEditorPanelBase)(this)).u_ComTxt_ChatTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ChatTextMeshProUGUI")));
			((TeamEditorPanelBase)(this)).u_ComUI_Button_CaiCaiZiSpecial_001Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComUI_Button_CaiCaiZiSpecial_001Button")));
			((TeamEditorPanelBase)(this)).u_ComEmptyListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyListRectTransform")));
			((TeamEditorPanelBase)(this)).u_ComBigBtn_HackAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBigBtn_HackAnimator")));
			((TeamEditorPanelBase)(this)).u_ComBigBtn_HackYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBigBtn_HackYIUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
