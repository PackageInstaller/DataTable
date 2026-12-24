namespace VGame.YIUI.Common
{
	public abstract class TacticOnStageSlotViewBase : BaseView
	{
		public const string PkgName = "Common";

		public const string ResName = "TacticOnStageSlotView";

		public const string ResLoadPath = "VGameUI/Common/Tactic/Prefabs/TacticOnStageSlotView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public RectTransform u_ComRT_SizeRectTransform { get; private set; }

		public RectTransform u_ComRT_RootRectTransform { get; private set; }

		public Image u_ComW_ErrorImage { get; private set; }

		public TextMeshProUGUI u_ComW_OverRoundNumTextMeshProUGUI { get; private set; }

		public Image u_ComW_CurBGImage { get; private set; }

		public Image u_ComW_NextBGImage { get; private set; }

		public Image u_ComW_OverBGImage { get; private set; }

		public TextMeshProUGUI u_ComW_OverSFDescTextMeshProUGUI { get; private set; }

		public Image u_ComW_SuccImgImage { get; private set; }

		public Image u_ComW_FailImgImage { get; private set; }

		public UIDOTweenEx u_ComTacticOnStageSlotViewUIDOTweenEx { get; private set; }

		public DragItemSlot u_ComTacticOnStageSlotViewDragItemSlot { get; private set; }

		public RectTransform u_ComRT_AnimeRootRectTransform { get; private set; }

		public Image u_ComPic_maskImage { get; private set; }

		public Image u_ComW_UsingImage { get; private set; }

		public Image u_ComW_NextImage { get; private set; }

		public TextMeshProUGUI u_ComW_OverRoundNumShadowTextMeshProUGUI { get; private set; }

		public RectTransform u_ComW_SFRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_SFSubTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComSFSubTitleRectTransform { get; private set; }

		public RectTransform u_ComImg_SFIconRectTransform { get; private set; }

		public Image u_ComImg_SFIconImage { get; private set; }

		public Animator u_ComTacticOnStageSlotViewAnimator { get; private set; }

		public Image u_ComImg_promptImage { get; private set; }

		public RectTransform u_ComW_CurRoundNum_3RectTransform { get; private set; }

		public RectTransform u_ComW_CurRoundNum_2RectTransform { get; private set; }

		public RectTransform u_ComW_NextRoundNum_2RectTransform { get; private set; }

		public RectTransform u_ComW_CurRoundNum_1RectTransform { get; private set; }

		public RectTransform u_ComW_OverRoundNum_1RectTransform { get; private set; }

		public RectTransform u_ComW_OverRoundNum_2RectTransform { get; private set; }

		public RectTransform u_ComW_NextRoundNum_3RectTransform { get; private set; }

		public RectTransform u_ComW_OverRoundNum_3RectTransform { get; private set; }

		public RectTransform u_ComW_NextRoundNum_1RectTransform { get; private set; }

		public Image u_ComOnStageTag2Image { get; private set; }

		public Image u_ComOnStageTag3Image { get; private set; }

		public Image u_ComOnStageTag1Image { get; private set; }

		public TextMeshProUGUI u_ComW_OnStageTitleOverTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComW_OnStageTitleTextMeshProUGUI { get; private set; }

		public Image u_ComW_OnStageIconOverImage { get; private set; }

		public Image u_ComW_OnStageIconImage { get; private set; }

		public RectTransform u_ComSkillRoot_NotOverRectTransform { get; private set; }

		public RectTransform u_ComSkillRoot_OverRectTransform { get; private set; }

		public RectTransform u_ComEmptyRootRectTransform { get; private set; }

		public RectTransform u_ComSkillRootRectTransform { get; private set; }

		public CanvasGroup u_ComRT_ViewRootCanvasGroup { get; private set; }

		protected sealed override void UIBind()
		{
			((TacticOnStageSlotViewBase)(this)).u_ComRT_SizeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_SizeRectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComRT_RootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_RootRectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_ErrorImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_ErrorImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OverRoundNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_OverRoundNumTextMeshProUGUI")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_CurBGImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_CurBGImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_NextBGImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_NextBGImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OverBGImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_OverBGImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OverSFDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_OverSFDescTextMeshProUGUI")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_SuccImgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_SuccImgImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_FailImgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_FailImgImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComTacticOnStageSlotViewUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComTacticOnStageSlotViewUIDOTweenEx")));
			((TacticOnStageSlotViewBase)(this)).u_ComTacticOnStageSlotViewDragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComTacticOnStageSlotViewDragItemSlot")));
			((TacticOnStageSlotViewBase)(this)).u_ComRT_AnimeRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_AnimeRootRectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComPic_maskImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_maskImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_UsingImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_UsingImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_NextImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_NextImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OverRoundNumShadowTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_OverRoundNumShadowTextMeshProUGUI")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_SFRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_SFRectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComTxt_SFSubTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SFSubTitleTextMeshProUGUI")));
			((TacticOnStageSlotViewBase)(this)).u_ComSFSubTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSFSubTitleRectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComImg_SFIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SFIconRectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComImg_SFIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SFIconImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComTacticOnStageSlotViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTacticOnStageSlotViewAnimator")));
			((TacticOnStageSlotViewBase)(this)).u_ComImg_promptImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_promptImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_CurRoundNum_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_CurRoundNum_3RectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_CurRoundNum_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_CurRoundNum_2RectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_NextRoundNum_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_NextRoundNum_2RectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_CurRoundNum_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_CurRoundNum_1RectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OverRoundNum_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_OverRoundNum_1RectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OverRoundNum_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_OverRoundNum_2RectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_NextRoundNum_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_NextRoundNum_3RectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OverRoundNum_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_OverRoundNum_3RectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_NextRoundNum_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_NextRoundNum_1RectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComOnStageTag2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComOnStageTag2Image")));
			((TacticOnStageSlotViewBase)(this)).u_ComOnStageTag3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComOnStageTag3Image")));
			((TacticOnStageSlotViewBase)(this)).u_ComOnStageTag1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComOnStageTag1Image")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OnStageTitleOverTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_OnStageTitleOverTextMeshProUGUI")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OnStageTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_OnStageTitleTextMeshProUGUI")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OnStageIconOverImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_OnStageIconOverImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComW_OnStageIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_OnStageIconImage")));
			((TacticOnStageSlotViewBase)(this)).u_ComSkillRoot_NotOverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSkillRoot_NotOverRectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComSkillRoot_OverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSkillRoot_OverRectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComEmptyRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyRootRectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComSkillRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSkillRootRectTransform")));
			((TacticOnStageSlotViewBase)(this)).u_ComRT_ViewRootCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComRT_ViewRootCanvasGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
