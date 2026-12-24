namespace VGame.YIUI.BattlePrepare
{
	public abstract class BattlePreparePanelBase : BasePanel
	{
		public const string PkgName = "BattlePrepare";

		public const string ResName = "BattlePreparePanel";

		public const string ResLoadPath = "VGameUI/BattlePrepare/Prefabs/BattlePreparePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public Animator u_ComBattlePreparePanelAnimator { get; private set; }

		public UIDOTweenEx u_ComBattlePrepareUIDOTweenEx { get; private set; }

		public UIAnimationAdapter u_ComPanel_BattleSideBgUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_CharacterNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_RobotNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComClose_StyleViewButton { get; private set; }

		public RectTransform u_ComPnl_PropertyRectTransform { get; private set; }

		public Animator u_ComPnl_PropertyAnimator { get; private set; }

		public UIAnimationAdapter u_ComTitle_CharaAttriUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_CharaAttriHlepUIButton { get; private set; }

		public RectTransform u_ComAttrRootRectTransform { get; private set; }

		public UIAnimationAdapter u_ComTitle_BounsAttriUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_BounsAttriHlepUIButton { get; private set; }

		public RectTransform u_ComBonusRootRectTransform { get; private set; }

		public RectTransform u_ComItem_AttriValueRectTransform { get; private set; }

		public UIAnimationAdapter u_ComTitle_ResisAttriUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_ResisAttriHlepUIButton { get; private set; }

		public YIUIMatchUIElementSlot u_ComList_ResistanceStatsYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_TotalSourceTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPnl_HobbiesRectTransform { get; private set; }

		public Animator u_ComPnl_HobbiesAnimator { get; private set; }

		public UIAnimationAdapter u_ComTitle_RelationUIAnimationAdapter { get; private set; }

		public RectTransform u_ComCharacter1RectTransform { get; private set; }

		public Image u_ComBg_Relation_1Image { get; private set; }

		public TextMeshProUGUI u_ComTxt_Relation_1TextMeshProUGUI { get; private set; }

		public RectTransform u_ComCharacter2RectTransform { get; private set; }

		public Image u_ComBg_Relation_2Image { get; private set; }

		public TextMeshProUGUI u_ComTxt_Relation_2TextMeshProUGUI { get; private set; }

		public RectTransform u_ComCharacter3RectTransform { get; private set; }

		public Image u_ComBg_Relation_3Image { get; private set; }

		public TextMeshProUGUI u_ComTxt_Relation_3TextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComTitle_HobbiesUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComEmptyBackUpRectTransform { get; private set; }

		public RectTransform u_ComPnl_StyleRectTransform { get; private set; }

		public Animator u_ComPnl_StyleAnimator { get; private set; }

		public RectTransform u_ComTipParentRectTransform { get; private set; }

		public UIButton u_ComClickableYIUIButton { get; private set; }

		public RectTransform u_ComPanel_SmallTipsRectTransform { get; private set; }

		public Item_InBattle_SideTabGroup u_UIItem_InBattle_SideTabGroup { get; private set; }

		public Btn_Battle_Back u_UIBtn_Battle_Back { get; private set; }

		public Item_Realtion_Head u_UIItem_Realtion_Head_Main { get; private set; }

		public Item_Realtion_Head u_UIItem_Realtion_Head_1 { get; private set; }

		public Item_Realtion_Head u_UIItem_Realtion_Head_2 { get; private set; }

		public Item_Realtion_Head u_UIItem_Realtion_Head_3 { get; private set; }

		public StyleViewComponent u_UIStyleViewComponent { get; private set; }

		public VGame.YIUI.Common.Pnl_EXPTips u_UIPnl_EXPTips { get; private set; }

		public VGame.YIUI.Common.Panel_SmallTips u_UIPanel_SmallTips { get; private set; }

		public List<Item_Realtion_Head> Item_Realtion_HeadList { get; private set; }

		protected sealed override void UIBind()
		{
			((BattlePreparePanelBase)(this)).u_ComBattlePreparePanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattlePreparePanelAnimator")));
			((BattlePreparePanelBase)(this)).u_ComBattlePrepareUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComBattlePrepareUIDOTweenEx")));
			((BattlePreparePanelBase)(this)).u_ComPanel_BattleSideBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPanel_BattleSideBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((BattlePreparePanelBase)(this)).u_ComPanel_BattleSideBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((BattlePreparePanelBase)(this)).u_ComTxt_CharacterNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CharacterNameTextMeshProUGUI")));
			((BattlePreparePanelBase)(this)).u_ComTxt_RobotNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RobotNameTextMeshProUGUI")));
			((BattlePreparePanelBase)(this)).u_ComClose_StyleViewButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClose_StyleViewButton")));
			((BattlePreparePanelBase)(this)).u_ComPnl_PropertyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_PropertyRectTransform")));
			((BattlePreparePanelBase)(this)).u_ComPnl_PropertyAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_PropertyAnimator")));
			((BattlePreparePanelBase)(this)).u_ComTitle_CharaAttriUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTitle_CharaAttriUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[0] = ((BattlePreparePanelBase)(this)).u_ComTitle_CharaAttriUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((BattlePreparePanelBase)(this)).u_ComBtn_CharaAttriHlepUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CharaAttriHlepUIButton")));
			((BattlePreparePanelBase)(this)).u_ComAttrRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAttrRootRectTransform")));
			((BattlePreparePanelBase)(this)).u_ComTitle_BounsAttriUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTitle_BounsAttriUIAnimationAdapter")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[0] = ((BattlePreparePanelBase)(this)).u_ComTitle_BounsAttriUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((BattlePreparePanelBase)(this)).u_ComBtn_BounsAttriHlepUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_BounsAttriHlepUIButton")));
			((BattlePreparePanelBase)(this)).u_ComBonusRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBonusRootRectTransform")));
			((BattlePreparePanelBase)(this)).u_ComItem_AttriValueRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_AttriValueRectTransform")));
			((BattlePreparePanelBase)(this)).u_ComTitle_ResisAttriUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTitle_ResisAttriUIAnimationAdapter")));
			UIAnimationAdapter[] array4 = new UIAnimationAdapter[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = ((BattlePreparePanelBase)(this)).u_ComTitle_ResisAttriUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array4));
			((BattlePreparePanelBase)(this)).u_ComBtn_ResisAttriHlepUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ResisAttriHlepUIButton")));
			((BattlePreparePanelBase)(this)).u_ComList_ResistanceStatsYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComList_ResistanceStatsYIUIMatchUIElementSlot")));
			((BattlePreparePanelBase)(this)).u_ComTxt_TotalSourceTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TotalSourceTextMeshProUGUI")));
			((BattlePreparePanelBase)(this)).u_ComPnl_HobbiesRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_HobbiesRectTransform")));
			((BattlePreparePanelBase)(this)).u_ComPnl_HobbiesAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_HobbiesAnimator")));
			((BattlePreparePanelBase)(this)).u_ComTitle_RelationUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTitle_RelationUIAnimationAdapter")));
			UIAnimationAdapter[] array5 = new UIAnimationAdapter[1];
			array5[ExprUtility.Multiply((-1691519837), (0))] = ((BattlePreparePanelBase)(this)).u_ComTitle_RelationUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array5));
			((BattlePreparePanelBase)(this)).u_ComCharacter1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCharacter1RectTransform")));
			((BattlePreparePanelBase)(this)).u_ComBg_Relation_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Relation_1Image")));
			((BattlePreparePanelBase)(this)).u_ComTxt_Relation_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Relation_1TextMeshProUGUI")));
			((BattlePreparePanelBase)(this)).u_ComCharacter2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCharacter2RectTransform")));
			((BattlePreparePanelBase)(this)).u_ComBg_Relation_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Relation_2Image")));
			((BattlePreparePanelBase)(this)).u_ComTxt_Relation_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Relation_2TextMeshProUGUI")));
			((BattlePreparePanelBase)(this)).u_ComCharacter3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCharacter3RectTransform")));
			((BattlePreparePanelBase)(this)).u_ComBg_Relation_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Relation_3Image")));
			((BattlePreparePanelBase)(this)).u_ComTxt_Relation_3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Relation_3TextMeshProUGUI")));
			((BattlePreparePanelBase)(this)).u_ComTitle_HobbiesUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTitle_HobbiesUIAnimationAdapter")));
			UIAnimationAdapter[] array6 = new UIAnimationAdapter[1];
			array6[0] = ((BattlePreparePanelBase)(this)).u_ComTitle_HobbiesUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array6));
			((BattlePreparePanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((BattlePreparePanelBase)(this)).u_ComEmptyBackUpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyBackUpRectTransform")));
			((BattlePreparePanelBase)(this)).u_ComPnl_StyleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_StyleRectTransform")));
			((BattlePreparePanelBase)(this)).u_ComPnl_StyleAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_StyleAnimator")));
			((BattlePreparePanelBase)(this)).u_ComTipParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipParentRectTransform")));
			((BattlePreparePanelBase)(this)).u_ComClickableYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickableYIUIButton")));
			((BattlePreparePanelBase)(this)).u_ComPanel_SmallTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_SmallTipsRectTransform")));
			((BattlePreparePanelBase)(this)).u_UIItem_InBattle_SideTabGroup = (Item_InBattle_SideTabGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_InBattle_SideTabGroup>((string)("Item_InBattle_SideTabGroup")));
			((BattlePreparePanelBase)(this)).u_UIBtn_Battle_Back = (Btn_Battle_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_Back>((string)("Btn_Battle_Back")));
			((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_Main = (Item_Realtion_Head)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Realtion_Head>((string)("Item_Realtion_Head_Main")));
			((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_1 = (Item_Realtion_Head)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Realtion_Head>((string)("Item_Realtion_Head_1")));
			((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_2 = (Item_Realtion_Head)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Realtion_Head>((string)("Item_Realtion_Head_2")));
			((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_3 = (Item_Realtion_Head)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Realtion_Head>((string)("Item_Realtion_Head_3")));
			((BattlePreparePanelBase)(this)).u_UIStyleViewComponent = (StyleViewComponent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StyleViewComponent>((string)("StyleViewComponent")));
			((BattlePreparePanelBase)(this)).u_UIPnl_EXPTips = (Pnl_EXPTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Pnl_EXPTips>((string)("Pnl_EXPTips")));
			((BattlePreparePanelBase)(this)).u_UIPanel_SmallTips = (Panel_SmallTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_SmallTips>((string)("Panel_SmallTips")));
			((BattlePreparePanelBase)(this)).Item_Realtion_HeadList = (List<Item_Realtion_Head>)(new List<Item_Realtion_Head>(4)
			{
				((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_Main,
				((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_1,
				((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_2,
				((BattlePreparePanelBase)(this)).u_UIItem_Realtion_Head_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
