namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class BoardViewItemBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "BoardViewItem";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/BoardViewItem.prefab";

		public Animator u_ComBoardViewItemAnimator { get; private set; }

		public UIButton u_ComBg_CoreYIUIButton { get; private set; }

		public Animator u_ComBg_CoreAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_StarNumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_StarNum_ReduceTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_StarNum_AddTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_BoardNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_Member_1RectTransform { get; private set; }

		public Image u_ComImg_Member_1Image { get; private set; }

		public RectTransform u_ComImg_Member_2RectTransform { get; private set; }

		public Image u_ComImg_Member_2Image { get; private set; }

		public RectTransform u_ComImg_Member_3RectTransform { get; private set; }

		public Image u_ComImg_Member_3Image { get; private set; }

		public UIButton u_ComBtn_BoardSwitchYIUIButton { get; private set; }

		public RectTransform u_ComTips_HlepDetailRectTransform { get; private set; }

		public Animator u_ComTips_HlepDetailAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_StarTipsTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComHelpTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComStarTipsListRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTotalStarTextMeshProUGUI { get; private set; }

		public ScrollRect u_ComStarBreakdownScrollRect { get; private set; }

		public LayoutElement u_ComStarBreakdownLayoutElement { get; private set; }

		public BoardStarTipsRow u_ComStarCardTemplateBoardStarTipsRow { get; private set; }

		public RectTransform u_ComPnl_UnlockCellRootRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_UnlockNumTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_UnlockTipsYIUIButton { get; private set; }

		public RectTransform u_ComCoreUnlockRootRectTransform { get; private set; }

		public Animator u_ComCoreUnlockRootAnimator { get; private set; }

		public TextMeshProUGUI u_ComCellUnlockInfoTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTotalUnlockValueTextMeshProUGUI { get; private set; }

		public RectTransform u_ComList_BoxNumRectTransform { get; private set; }

		public RectTransform u_ComNextUnlockInfo1RectTransform { get; private set; }

		public RectTransform u_ComNextUnlockInfo2RectTransform { get; private set; }

		public RectTransform u_ComNextUnlockInfo3RectTransform { get; private set; }

		public SkillBoard u_ComBoardSkillBoard { get; private set; }

		public RectTransform u_ComTipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ChessTipsTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((BoardViewItemBase)(this)).u_ComBoardViewItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBoardViewItemAnimator")));
			((BoardViewItemBase)(this)).u_ComBg_CoreYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBg_CoreYIUIButton")));
			((BoardViewItemBase)(this)).u_ComBg_CoreAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBg_CoreAnimator")));
			((BoardViewItemBase)(this)).u_ComTxt_StarNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_StarNumTextMeshProUGUI")));
			((BoardViewItemBase)(this)).u_ComTxt_StarNum_ReduceTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_StarNum_ReduceTextMeshProUGUI")));
			((BoardViewItemBase)(this)).u_ComTxt_StarNum_AddTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_StarNum_AddTextMeshProUGUI")));
			((BoardViewItemBase)(this)).u_ComTxt_BoardNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BoardNameTextMeshProUGUI")));
			((BoardViewItemBase)(this)).u_ComImg_Member_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_Member_1RectTransform")));
			((BoardViewItemBase)(this)).u_ComImg_Member_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Member_1Image")));
			((BoardViewItemBase)(this)).u_ComImg_Member_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_Member_2RectTransform")));
			((BoardViewItemBase)(this)).u_ComImg_Member_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Member_2Image")));
			((BoardViewItemBase)(this)).u_ComImg_Member_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_Member_3RectTransform")));
			((BoardViewItemBase)(this)).u_ComImg_Member_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Member_3Image")));
			((BoardViewItemBase)(this)).u_ComBtn_BoardSwitchYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_BoardSwitchYIUIButton")));
			((BoardViewItemBase)(this)).u_ComTips_HlepDetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_HlepDetailRectTransform")));
			((BoardViewItemBase)(this)).u_ComTips_HlepDetailAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTips_HlepDetailAnimator")));
			((BoardViewItemBase)(this)).u_ComTxt_StarTipsTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_StarTipsTitleTextMeshProUGUI")));
			((BoardViewItemBase)(this)).u_ComHelpTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComHelpTxtTextMeshProUGUI")));
			((BoardViewItemBase)(this)).u_ComStarTipsListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStarTipsListRectTransform")));
			((BoardViewItemBase)(this)).u_ComTotalStarTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTotalStarTextMeshProUGUI")));
			((BoardViewItemBase)(this)).u_ComStarBreakdownScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComStarBreakdownScrollRect")));
			((BoardViewItemBase)(this)).u_ComStarBreakdownLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComStarBreakdownLayoutElement")));
			((BoardViewItemBase)(this)).u_ComStarCardTemplateBoardStarTipsRow = (BoardStarTipsRow)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<BoardStarTipsRow>((string)("u_ComStarCardTemplateBoardStarTipsRow")));
			((BoardViewItemBase)(this)).u_ComPnl_UnlockCellRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_UnlockCellRootRectTransform")));
			((BoardViewItemBase)(this)).u_ComTxt_UnlockNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_UnlockNumTextMeshProUGUI")));
			((BoardViewItemBase)(this)).u_ComBtn_UnlockTipsYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_UnlockTipsYIUIButton")));
			((BoardViewItemBase)(this)).u_ComCoreUnlockRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCoreUnlockRootRectTransform")));
			((BoardViewItemBase)(this)).u_ComCoreUnlockRootAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCoreUnlockRootAnimator")));
			((BoardViewItemBase)(this)).u_ComCellUnlockInfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCellUnlockInfoTextMeshProUGUI")));
			((BoardViewItemBase)(this)).u_ComTotalUnlockValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTotalUnlockValueTextMeshProUGUI")));
			((BoardViewItemBase)(this)).u_ComList_BoxNumRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComList_BoxNumRectTransform")));
			((BoardViewItemBase)(this)).u_ComNextUnlockInfo1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNextUnlockInfo1RectTransform")));
			((BoardViewItemBase)(this)).u_ComNextUnlockInfo2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNextUnlockInfo2RectTransform")));
			((BoardViewItemBase)(this)).u_ComNextUnlockInfo3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNextUnlockInfo3RectTransform")));
			((BoardViewItemBase)(this)).u_ComBoardSkillBoard = (SkillBoard)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<SkillBoard>((string)("u_ComBoardSkillBoard")));
			((BoardViewItemBase)(this)).u_ComTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipsRectTransform")));
			((BoardViewItemBase)(this)).u_ComTxt_ChessTipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ChessTipsTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
