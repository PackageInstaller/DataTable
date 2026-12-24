namespace VGame.YIUI.Common
{
	public abstract class TacticItemViewBase : BaseView
	{
		public const string PkgName = "Common";

		public const string ResName = "TacticItemView";

		public const string ResLoadPath = "VGameUI/Common/Tactic/Prefabs/TacticItemView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public DragItem u_ComTacticItemViewDragItem { get; private set; }

		public UIDOTweenEx u_ComTacticItemViewUIDOTweenEx { get; private set; }

		public RectTransform u_ComRT_DetailRectTransform { get; private set; }

		public Image u_ComW_BlackCoverImage { get; private set; }

		public TextMeshProUGUI u_ComW_HoldOnDescTextMeshProUGUI { get; private set; }

		public Image u_ComW_IconImage { get; private set; }

		public RectTransform u_ComRT_SimpleCardRootRectTransform { get; private set; }

		public Image u_ComTag3Image { get; private set; }

		public Image u_ComTag2Image { get; private set; }

		public Image u_ComTag1Image { get; private set; }

		public TextMeshProUGUI u_ComW_TitleTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComRT_SimpleCardRootCanvasGroup { get; private set; }

		public Animator u_ComDetailRootAnimator { get; private set; }

		public RectTransform u_ComTacticItemViewRectTransform { get; private set; }

		public TextMeshProUGUI u_ComW_HoldOnTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRT_OnStageRootRectTransform { get; private set; }

		public RectTransform u_ComW_BottRectTransform { get; private set; }

		public TextMeshProUGUI u_ComDescTxtTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComStoryTxtTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((TacticItemViewBase)(this)).u_ComTacticItemViewDragItem = (DragItem)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItem>((string)("u_ComTacticItemViewDragItem")));
			((TacticItemViewBase)(this)).u_ComTacticItemViewUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComTacticItemViewUIDOTweenEx")));
			((TacticItemViewBase)(this)).u_ComRT_DetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_DetailRectTransform")));
			((TacticItemViewBase)(this)).u_ComW_BlackCoverImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_BlackCoverImage")));
			((TacticItemViewBase)(this)).u_ComW_HoldOnDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_HoldOnDescTextMeshProUGUI")));
			((TacticItemViewBase)(this)).u_ComW_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_IconImage")));
			((TacticItemViewBase)(this)).u_ComRT_SimpleCardRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_SimpleCardRootRectTransform")));
			((TacticItemViewBase)(this)).u_ComTag3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComTag3Image")));
			((TacticItemViewBase)(this)).u_ComTag2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComTag2Image")));
			((TacticItemViewBase)(this)).u_ComTag1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComTag1Image")));
			((TacticItemViewBase)(this)).u_ComW_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_TitleTextMeshProUGUI")));
			((TacticItemViewBase)(this)).u_ComRT_SimpleCardRootCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComRT_SimpleCardRootCanvasGroup")));
			((TacticItemViewBase)(this)).u_ComDetailRootAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComDetailRootAnimator")));
			((TacticItemViewBase)(this)).u_ComTacticItemViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTacticItemViewRectTransform")));
			((TacticItemViewBase)(this)).u_ComW_HoldOnTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_HoldOnTitleTextMeshProUGUI")));
			((TacticItemViewBase)(this)).u_ComRT_OnStageRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_OnStageRootRectTransform")));
			((TacticItemViewBase)(this)).u_ComW_BottRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_BottRectTransform")));
			((TacticItemViewBase)(this)).u_ComDescTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDescTxtTextMeshProUGUI")));
			((TacticItemViewBase)(this)).u_ComStoryTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryTxtTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
