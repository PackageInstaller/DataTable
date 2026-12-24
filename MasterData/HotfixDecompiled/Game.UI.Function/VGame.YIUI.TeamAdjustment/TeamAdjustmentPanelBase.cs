namespace VGame.YIUI.TeamAdjustment
{
	public abstract class TeamAdjustmentPanelBase : BasePanel
	{
		public const string PkgName = "TeamAdjustment";

		public const string ResName = "TeamAdjustmentPanel";

		public const string ResLoadPath = "VGameUI/TeamAdjustment/Prefabs/TeamAdjustmentPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)32;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIDOTweenEx u_ComTeamAdjustmentUIDOTweenEx { get; private set; }

		public RectTransform u_ComPnl_BtmMidRectTransform { get; private set; }

		public Animator u_ComPnl_BtmMidAnimator { get; private set; }

		public UIButton u_ComBtn_Detail_1Button { get; private set; }

		public UIAnimationAdapter u_ComItem_PositionLabelUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_Detail_2Button { get; private set; }

		public UIAnimationAdapter u_ComItem_PositionLabelUIAnimationAdapter_2 { get; private set; }

		public UIButton u_ComBtn_Detail_3Button { get; private set; }

		public UIAnimationAdapter u_ComItem_PositionLabelUIAnimationAdapter_1 { get; private set; }

		public RectTransform u_ComPnl_ContentViewRectTransform { get; private set; }

		public Animator u_ComPnl_ContentViewAnimator { get; private set; }

		public UIAnimationAdapter u_ComPanel_BattleSideBg_1UIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTeamNameTextTextMeshProUGUI { get; private set; }

		public Image u_ComImg_TeamLogoImage { get; private set; }

		public UIAnimationAdapter u_ComItem_BattleTitle_InfoUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComFanNumTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComCharCntTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComFeatureCntTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTacticCntTextTextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComItem_BattleTitle_LabelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_BattleTitle_CoreUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_nextUIButton { get; private set; }

		public RectTransform u_ComPnl_CoreViewRectTransform { get; private set; }

		public Animator u_ComPnl_CoreViewAnimator { get; private set; }

		public UIAnimationAdapter u_ComPanel_BattleSideBg_2UIAnimationAdapter { get; private set; }

		public RectTransform u_ComEmptyFeatureRectTransform { get; private set; }

		public RectTransform u_ComFeatureRootRectTransform { get; private set; }

		public UIButton u_ComBtn_StartBattleUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_CountdownTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComItem_BattleTitleUIAnimationAdapter_1 { get; private set; }

		public Animator u_ComPnl_TeamMemberSelectAnimator { get; private set; }

		public RectTransform u_ComItem_MemberRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_BattleTitleUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TeamNumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTeamListRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_2TextMeshProUGUI { get; private set; }

		public RectTransform u_ComBackUpListRectTransform { get; private set; }

		public RectTransform u_ComRestrictedTitleRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_RestrictedNumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPnl_RoundNumRectTransform { get; private set; }

		public Animator u_ComPnl_RoundNumAnimator { get; private set; }

		public RectTransform u_ComNode_Round_1RectTransform { get; private set; }

		public UIButton u_ComItem_RoundButton { get; private set; }

		public RectTransform u_ComR1expandRectTransform { get; private set; }

		public Image u_ComR1IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComR1collapsRectTransform { get; private set; }

		public RectTransform u_ComPnl_TipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_Round_2RectTransform { get; private set; }

		public UIButton u_ComItem_Round2Button { get; private set; }

		public RectTransform u_ComR2expandRectTransform { get; private set; }

		public Image u_ComR2IconImage { get; private set; }

		public TextMeshProUGUI u_ComR2ContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComR2collapsRectTransform { get; private set; }

		public RectTransform u_ComR2TipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComR2TipsTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_Round_3RectTransform { get; private set; }

		public UIButton u_ComItem_Round3Button { get; private set; }

		public RectTransform u_ComR3expandRectTransform { get; private set; }

		public Image u_ComR3IconImage { get; private set; }

		public TextMeshProUGUI u_ComR3ContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComR3collapseRectTransform { get; private set; }

		public RectTransform u_ComR3TipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComR3TipsTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComClickCoverRectTransform { get; private set; }

		public RectTransform u_ComPVPClickCoverRectTransform { get; private set; }

		public UIButton u_ComGuideCover1Button { get; private set; }

		public UIButton u_ComGuideCover0Button { get; private set; }

		public UIButton u_ComGuideCover2Button { get; private set; }

		public UIButton u_ComGuideCover3Button { get; private set; }

		public UIButton u_ComTipCoverButton { get; private set; }

		public RectTransform u_ComLabelInputViewRectTransform { get; private set; }

		public UIAnimationAdapter u_ComLabelInputViewUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_CancelUIButton { get; private set; }

		public UIButton u_ComBtn_ConfirmUIButton { get; private set; }

		public TMP_InputField u_ComInput_LabelTMP_InputField { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Item_CoreRank u_UIItem_CoreRank { get; private set; }

		public Item_PreBattleTeamTag u_UIItem_PreBattleTeamTag { get; private set; }

		public Item_CoreBox_2 u_UITeamInfoCoreBox { get; private set; }

		public Item_Corebox_Inbattle_2 u_UIItem_Corebox_Inbattle_2 { get; private set; }

		public Btn_Battle_Function u_UIBtn_QueueEdit { get; private set; }

		public Btn_Battle_Function u_UIBtn_CoreEdit { get; private set; }

		public Btn_Battle_Function u_UIBtn_TacticalAdjust { get; private set; }

		public Item_PreStrategy_2 u_UITactic1 { get; private set; }

		public Item_PreStrategy_2 u_UITactic2 { get; private set; }

		public Item_PreStrategy_2 u_UITactic3 { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_SaveTeam { get; private set; }

		public Btn_Battle_CommonSmall u_UIBtn_Reset { get; private set; }

		public Btn_Battle_Back u_UIItem_BattleBackBtn { get; private set; }

		public List<Btn_Battle_Function> Btn_Battle_FunctionList { get; private set; }

		public List<Item_PreStrategy_2> Item_PreStrategy_2List { get; private set; }

		public UIEventP0 u_EventClickEditorBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickEditorBtnHandle { get; private set; }

		public UIEventP0 u_EventClickConfirmBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickConfirmBtnHandle { get; private set; }

		public UIEventP0 u_EventClickDetail1 { get; private set; }

		protected UIEventHandleP0 u_EventClickDetail1Handle { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamAdjustmentPanelBase)(this)).u_ComTeamAdjustmentUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComTeamAdjustmentUIDOTweenEx")));
			((TeamAdjustmentPanelBase)(this)).u_ComPnl_BtmMidRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_BtmMidRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComPnl_BtmMidAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_BtmMidAnimator")));
			((TeamAdjustmentPanelBase)(this)).u_ComBtn_Detail_1Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_Detail_1Button")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_PositionLabelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_PositionLabelUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((TeamAdjustmentPanelBase)(this)).u_ComItem_PositionLabelUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((TeamAdjustmentPanelBase)(this)).u_ComBtn_Detail_2Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_Detail_2Button")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_PositionLabelUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_PositionLabelUIAnimationAdapter_2")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((TeamAdjustmentPanelBase)(this)).u_ComItem_PositionLabelUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((TeamAdjustmentPanelBase)(this)).u_ComBtn_Detail_3Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_Detail_3Button")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_PositionLabelUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_PositionLabelUIAnimationAdapter_1")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[0] = ((TeamAdjustmentPanelBase)(this)).u_ComItem_PositionLabelUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((TeamAdjustmentPanelBase)(this)).u_ComPnl_ContentViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_ContentViewRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComPnl_ContentViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_ContentViewAnimator")));
			((TeamAdjustmentPanelBase)(this)).u_ComPanel_BattleSideBg_1UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPanel_BattleSideBg_1UIAnimationAdapter")));
			UIAnimationAdapter[] array4 = new UIAnimationAdapter[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = ((TeamAdjustmentPanelBase)(this)).u_ComPanel_BattleSideBg_1UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array4));
			((TeamAdjustmentPanelBase)(this)).u_ComTeamNameTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTeamNameTextTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComImg_TeamLogoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_TeamLogoImage")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_BattleTitle_InfoUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BattleTitle_InfoUIAnimationAdapter")));
			UIAnimationAdapter[] array5 = new UIAnimationAdapter[1];
			array5[0] = ((TeamAdjustmentPanelBase)(this)).u_ComItem_BattleTitle_InfoUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array5));
			((TeamAdjustmentPanelBase)(this)).u_ComFanNumTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComFanNumTextTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComCharCntTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCharCntTextTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComFeatureCntTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComFeatureCntTextTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComTacticCntTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTacticCntTextTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_BattleTitle_LabelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BattleTitle_LabelUIAnimationAdapter")));
			UIAnimationAdapter[] array6 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array6[0] = ((TeamAdjustmentPanelBase)(this)).u_ComItem_BattleTitle_LabelUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array6));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_BattleTitle_CoreUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BattleTitle_CoreUIAnimationAdapter")));
			UIAnimationAdapter[] array7 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array7[0] = ((TeamAdjustmentPanelBase)(this)).u_ComItem_BattleTitle_CoreUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array7));
			((TeamAdjustmentPanelBase)(this)).u_ComBtn_nextUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_nextUIButton")));
			((TeamAdjustmentPanelBase)(this)).u_ComPnl_CoreViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CoreViewRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComPnl_CoreViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_CoreViewAnimator")));
			((TeamAdjustmentPanelBase)(this)).u_ComPanel_BattleSideBg_2UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPanel_BattleSideBg_2UIAnimationAdapter")));
			UIAnimationAdapter[] array8 = new UIAnimationAdapter[1];
			array8[0] = ((TeamAdjustmentPanelBase)(this)).u_ComPanel_BattleSideBg_2UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array8));
			((TeamAdjustmentPanelBase)(this)).u_ComEmptyFeatureRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyFeatureRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComFeatureRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComFeatureRootRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComBtn_StartBattleUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_StartBattleUIButton")));
			((TeamAdjustmentPanelBase)(this)).u_ComTxt_CountdownTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CountdownTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BattleTitleUIAnimationAdapter_1")));
			UIAnimationAdapter[] array9 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array9[ExprUtility.Multiply((-1691519837), (0))] = ((TeamAdjustmentPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array9));
			((TeamAdjustmentPanelBase)(this)).u_ComPnl_TeamMemberSelectAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_TeamMemberSelectAnimator")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_MemberRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_MemberRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BattleTitleUIAnimationAdapter")));
			UIAnimationAdapter[] array10 = new UIAnimationAdapter[1];
			array10[0] = ((TeamAdjustmentPanelBase)(this)).u_ComItem_BattleTitleUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array10));
			((TeamAdjustmentPanelBase)(this)).u_ComTxt_TeamNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TeamNumTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComTeamListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeamListRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComTxt_Num_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_2TextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComBackUpListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBackUpListRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComRestrictedTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRestrictedTitleRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComTxt_RestrictedNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RestrictedNumTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComPnl_RoundNumRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_RoundNumRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComPnl_RoundNumAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_RoundNumAnimator")));
			((TeamAdjustmentPanelBase)(this)).u_ComNode_Round_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_Round_1RectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_RoundButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_RoundButton")));
			((TeamAdjustmentPanelBase)(this)).u_ComR1expandRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComR1expandRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComR1IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComR1IconImage")));
			((TeamAdjustmentPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComR1collapsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComR1collapsRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComPnl_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_TipsRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComNode_Round_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_Round_2RectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_Round2Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_Round2Button")));
			((TeamAdjustmentPanelBase)(this)).u_ComR2expandRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComR2expandRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComR2IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComR2IconImage")));
			((TeamAdjustmentPanelBase)(this)).u_ComR2ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComR2ContentTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComR2collapsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComR2collapsRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComR2TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComR2TipsRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComR2TipsTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComR2TipsTxtTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComNode_Round_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_Round_3RectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComItem_Round3Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_Round3Button")));
			((TeamAdjustmentPanelBase)(this)).u_ComR3expandRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComR3expandRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComR3IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComR3IconImage")));
			((TeamAdjustmentPanelBase)(this)).u_ComR3ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComR3ContentTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComR3collapseRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComR3collapseRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComR3TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComR3TipsRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComR3TipsTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComR3TipsTxtTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_ComClickCoverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClickCoverRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComPVPClickCoverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPVPClickCoverRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComGuideCover1Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComGuideCover1Button")));
			((TeamAdjustmentPanelBase)(this)).u_ComGuideCover0Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComGuideCover0Button")));
			((TeamAdjustmentPanelBase)(this)).u_ComGuideCover2Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComGuideCover2Button")));
			((TeamAdjustmentPanelBase)(this)).u_ComGuideCover3Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComGuideCover3Button")));
			((TeamAdjustmentPanelBase)(this)).u_ComTipCoverButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComTipCoverButton")));
			((TeamAdjustmentPanelBase)(this)).u_ComLabelInputViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLabelInputViewRectTransform")));
			((TeamAdjustmentPanelBase)(this)).u_ComLabelInputViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLabelInputViewUIAnimationAdapter")));
			UIAnimationAdapter[] array11 = new UIAnimationAdapter[1];
			array11[0] = ((TeamAdjustmentPanelBase)(this)).u_ComLabelInputViewUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array11));
			((TeamAdjustmentPanelBase)(this)).u_ComBtn_CancelUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CancelUIButton")));
			((TeamAdjustmentPanelBase)(this)).u_ComBtn_ConfirmUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ConfirmUIButton")));
			((TeamAdjustmentPanelBase)(this)).u_ComInput_LabelTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInput_LabelTMP_InputField")));
			((TeamAdjustmentPanelBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((TeamAdjustmentPanelBase)(this)).u_EventClickEditorBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickEditorBtn")));
			((TeamAdjustmentPanelBase)(this)).u_EventClickEditorBtnHandle = (UIEventHandleP0)(((UIEventP0)(((TeamAdjustmentPanelBase)(this)).u_EventClickEditorBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickEditorBtnAction))));
			((TeamAdjustmentPanelBase)(this)).u_EventClickConfirmBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickConfirmBtn")));
			((TeamAdjustmentPanelBase)(this)).u_EventClickConfirmBtnHandle = (UIEventHandleP0)(((UIEventP0)(((TeamAdjustmentPanelBase)(this)).u_EventClickConfirmBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickConfirmBtnAction))));
			((TeamAdjustmentPanelBase)(this)).u_EventClickDetail1 = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickDetail1")));
			((TeamAdjustmentPanelBase)(this)).u_EventClickDetail1Handle = (UIEventHandleP0)(((UIEventP0)(((TeamAdjustmentPanelBase)(this)).u_EventClickDetail1)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickDetail1Action))));
			((TeamAdjustmentPanelBase)(this)).u_UIItem_CoreRank = (Item_CoreRank)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreRank>((string)("Item_CoreRank")));
			((TeamAdjustmentPanelBase)(this)).u_UIItem_PreBattleTeamTag = (Item_PreBattleTeamTag)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_PreBattleTeamTag>((string)("Item_PreBattleTeamTag")));
			((TeamAdjustmentPanelBase)(this)).u_UITeamInfoCoreBox = (Item_CoreBox_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreBox_2>((string)("TeamInfoCoreBox")));
			((TeamAdjustmentPanelBase)(this)).u_UIItem_Corebox_Inbattle_2 = (Item_Corebox_Inbattle_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Corebox_Inbattle_2>((string)("Item_Corebox_Inbattle_2")));
			((TeamAdjustmentPanelBase)(this)).u_UIBtn_QueueEdit = (Btn_Battle_Function)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_Function>((string)("Btn_QueueEdit")));
			((TeamAdjustmentPanelBase)(this)).u_UIBtn_CoreEdit = (Btn_Battle_Function)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_Function>((string)("Btn_CoreEdit")));
			((TeamAdjustmentPanelBase)(this)).u_UIBtn_TacticalAdjust = (Btn_Battle_Function)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_Function>((string)("Btn_TacticalAdjust")));
			((TeamAdjustmentPanelBase)(this)).u_UITactic1 = (Item_PreStrategy_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_PreStrategy_2>((string)("Tactic1")));
			((TeamAdjustmentPanelBase)(this)).u_UITactic2 = (Item_PreStrategy_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_PreStrategy_2>((string)("Tactic2")));
			((TeamAdjustmentPanelBase)(this)).u_UITactic3 = (Item_PreStrategy_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_PreStrategy_2>((string)("Tactic3")));
			((TeamAdjustmentPanelBase)(this)).u_UIBtn_SaveTeam = (Btn_Battle_CommonBig)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonBig>((string)("Btn_SaveTeam")));
			((TeamAdjustmentPanelBase)(this)).u_UIBtn_Reset = (Btn_Battle_CommonSmall)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonSmall>((string)("Btn_Reset")));
			((TeamAdjustmentPanelBase)(this)).u_UIItem_BattleBackBtn = (Btn_Battle_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_Back>((string)("Item_BattleBackBtn")));
			((TeamAdjustmentPanelBase)(this)).Btn_Battle_FunctionList = (List<Btn_Battle_Function>)(new List<Btn_Battle_Function>(3)
			{
				((TeamAdjustmentPanelBase)(this)).u_UIBtn_QueueEdit,
				((TeamAdjustmentPanelBase)(this)).u_UIBtn_CoreEdit,
				((TeamAdjustmentPanelBase)(this)).u_UIBtn_TacticalAdjust
			});
			((TeamAdjustmentPanelBase)(this)).Item_PreStrategy_2List = (List<Item_PreStrategy_2>)(new List<Item_PreStrategy_2>(3)
			{
				((TeamAdjustmentPanelBase)(this)).u_UITactic1,
				((TeamAdjustmentPanelBase)(this)).u_UITactic2,
				((TeamAdjustmentPanelBase)(this)).u_UITactic3
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((TeamAdjustmentPanelBase)(this)).u_EventClickEditorBtn)).Remove((UIEventHandleP0)(((TeamAdjustmentPanelBase)(this)).u_EventClickEditorBtnHandle));
			((UIEventP0)(((TeamAdjustmentPanelBase)(this)).u_EventClickConfirmBtn)).Remove((UIEventHandleP0)(((TeamAdjustmentPanelBase)(this)).u_EventClickConfirmBtnHandle));
			((UIEventP0)(((TeamAdjustmentPanelBase)(this)).u_EventClickDetail1)).Remove((UIEventHandleP0)(((TeamAdjustmentPanelBase)(this)).u_EventClickDetail1Handle));
		}

		protected virtual void OnEventClickEditorBtnAction()
		{
		}

		protected virtual void OnEventClickConfirmBtnAction()
		{
		}

		protected virtual void OnEventClickDetail1Action()
		{
		}
	}
}
