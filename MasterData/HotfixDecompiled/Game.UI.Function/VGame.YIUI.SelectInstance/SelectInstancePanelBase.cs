namespace VGame.YIUI.SelectInstance
{
	public abstract class SelectInstancePanelBase : BasePanel
	{
		public enum ESwitchinstance
		{
			Cultivate,
			GirlGroup,
			GrandSlam
		}

		public enum Edifferentarrowdirection
		{
			upLeft,
			downLeft,
			upRight,
			downRight,
			LeftUp,
			LeftDown,
			RightUp,
			RightDown
		}

		public enum ECultivate
		{
			Selectedstatus,
			Unselectedstatus,
			Selected,
			Unselected
		}

		public enum EGirlGroup
		{
			Selectedstatus,
			Unselectedstatus,
			Selected,
			Unselected
		}

		public enum EBtn_State
		{
			Normal,
			Lock,
			InCommission,
			CommissionCompleted
		}

		public const string PkgName = "SelectInstance";

		public const string ResName = "SelectInstancePanel";

		public const string ResLoadPath = "VGameUI/SelectInstance/Prefabs/SelectInstancePanel.prefab";

		public static string Item_InstanceCompetition = "VGameUI/SelectInstance/Prefabs/DependentRes/Item_InstanceCompetition.prefab";

		public static string Item_InstanceReward = "VGameUI/SelectInstance/Prefabs/DependentRes/Item_InstanceReward.prefab";

		public static string VX_SelectInstanceBackground_Changling = "VGameUI/SelectInstance/Prefabs/DependentRes/VX_SelectInstanceBackground_Changling.prefab";

		public static string VX_SelectInstanceBackground_GrandSlam = "VGameUI/SelectInstance/Prefabs/DependentRes/VX_SelectInstanceBackground_GrandSlam.prefab";

		public static string VX_SelectInstanceBackground_Jinggang = "VGameUI/SelectInstance/Prefabs/DependentRes/VX_SelectInstanceBackground_Jinggang.prefab";

		public static string Panel_BackPath = "VGameUI/Common/Prefabs/Panel_Back.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public static string Btn_Common_BigPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Big.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIStateBinder u_ComSelectInstancePanelUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComSelectInstancePanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComVX_SelectInstanceBackground_ChanglingUIAnimationAdapter { get; private set; }

		public UIAnimationAssistant u_ComChanglingImgR { get; private set; }

		public UIAnimationAdapter u_ComVX_SelectInstanceBackground_JinggangUIAnimationAdapter { get; private set; }

		public UIAnimationAssistant u_ComJinggangImgR { get; private set; }

		public UIAnimationAdapter u_ComVX_SelectInstanceBackground_GrandSlamUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BackYIUIPrefabSlot { get; private set; }

		public UIButton u_ComBtn_CheckUIButton { get; private set; }

		public UIButton u_ComBtn_ReviewUIButton { get; private set; }

		public UIButton u_ComBtn_SurveyUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_2 { get; private set; }

		public VGameRedDotBindMultiple u_ComVGameRedDotBindMultipleVGameRedDotBindMultiple { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubbleUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComDifferentarrowdirection { get; private set; }

		public VGameToggleGroup u_ComVGameToggleGruopVGameToggleGroup { get; private set; }

		public UIStateBinder u_ComCultivate { get; private set; }

		public TextMeshProUGUI u_ComTxt_CultivationNormalTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CultivationSelectedTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCultivationRedPoint { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComGirlGroup { get; private set; }

		public TextMeshProUGUI u_ComTxt_StoryNormalTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_StorySelectedTextMeshProUGUI { get; private set; }

		public RectTransform u_ComItem_CommonLockRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_CommonLockUIAnimationAdapter { get; private set; }

		public RectTransform u_ComStoryRedPoint { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComRewardLoopHorizontalScrollRect { get; private set; }

		public UIButton u_ComBtn_FastUIButton { get; private set; }

		public UIStateBinder u_ComBtn_State { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_EnterYIUIPrefabSlot { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComScriptHorizontalScrollRect { get; private set; }

		public Item_Consume u_UIItem_Consume { get; private set; }

		public Item_Consume u_UIItem_Consume_Main { get; private set; }

		public Item_RedTips_Small u_UIItem_RedTips_Small { get; private set; }

		public List<Item_Consume> Item_ConsumeList { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public UIEventP0 u_EventBtnCheckDetail { get; private set; }

		protected UIEventHandleP0 u_EventBtnCheckDetailHandle { get; private set; }

		public UIEventP0 u_EventBtnReview { get; private set; }

		protected UIEventHandleP0 u_EventBtnReviewHandle { get; private set; }

		public UIEventP0 u_EventBtnSurvey { get; private set; }

		protected UIEventHandleP0 u_EventBtnSurveyHandle { get; private set; }

		public UIEventP0 u_EventBtnFastChallenge { get; private set; }

		protected UIEventHandleP0 u_EventBtnFastChallengeHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_InstanceCompetition);
			lstRes.Add(Item_InstanceReward);
			lstRes.Add(VX_SelectInstanceBackground_Changling);
			lstRes.Add(VX_SelectInstanceBackground_GrandSlam);
			lstRes.Add(VX_SelectInstanceBackground_Jinggang);
			lstRes.Add(Panel_BackPath);
			lstRes.Add(Btn_MenuPath);
			lstRes.Add(Btn_Common_BigPath);
		}

		protected sealed override void UIBind()
		{
			((SelectInstancePanelBase)(this)).u_ComSelectInstancePanelUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelectInstancePanelUIStateBinder")));
			((SelectInstancePanelBase)(this)).u_ComSelectInstancePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComSelectInstancePanelUIAnimationAdapter")));
			((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_ChanglingUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComVX_SelectInstanceBackground_ChanglingUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_ChanglingUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((SelectInstancePanelBase)(this)).u_ComChanglingImgR = (UIAnimationAssistant)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAssistant>((string)("u_ComChanglingImgR")));
			((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_JinggangUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComVX_SelectInstanceBackground_JinggangUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_JinggangUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((SelectInstancePanelBase)(this)).u_ComJinggangImgR = (UIAnimationAssistant)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAssistant>((string)("u_ComJinggangImgR")));
			((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_GrandSlamUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComVX_SelectInstanceBackground_GrandSlamUIAnimationAdapter")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = ((SelectInstancePanelBase)(this)).u_ComVX_SelectInstanceBackground_GrandSlamUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((SelectInstancePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BackYIUIPrefabSlot")));
			((SelectInstancePanelBase)(this)).u_ComBtn_CheckUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CheckUIButton")));
			((SelectInstancePanelBase)(this)).u_ComBtn_ReviewUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ReviewUIButton")));
			((SelectInstancePanelBase)(this)).u_ComBtn_SurveyUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SurveyUIButton")));
			((SelectInstancePanelBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((SelectInstancePanelBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
			((SelectInstancePanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_2")));
			UIAnimationAdapter[] array4 = new UIAnimationAdapter[1];
			array4[0] = ((SelectInstancePanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array4));
			((SelectInstancePanelBase)(this)).u_ComVGameRedDotBindMultipleVGameRedDotBindMultiple = (VGameRedDotBindMultiple)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindMultiple>((string)("u_ComVGameRedDotBindMultipleVGameRedDotBindMultiple")));
			((SelectInstancePanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubbleUIAnimationAdapter")));
			UIAnimationAdapter[] array5 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array5[0] = ((SelectInstancePanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array5));
			((SelectInstancePanelBase)(this)).u_ComDifferentarrowdirection = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDifferentarrowdirection")));
			((SelectInstancePanelBase)(this)).u_ComVGameToggleGruopVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComVGameToggleGruopVGameToggleGroup")));
			((SelectInstancePanelBase)(this)).u_ComCultivate = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCultivate")));
			((SelectInstancePanelBase)(this)).u_ComTxt_CultivationNormalTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CultivationNormalTextMeshProUGUI")));
			((SelectInstancePanelBase)(this)).u_ComTxt_CultivationSelectedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CultivationSelectedTextMeshProUGUI")));
			((SelectInstancePanelBase)(this)).u_ComCultivationRedPoint = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCultivationRedPoint")));
			((SelectInstancePanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array6 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array6[0] = ((SelectInstancePanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array6));
			((SelectInstancePanelBase)(this)).u_ComGirlGroup = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComGirlGroup")));
			((SelectInstancePanelBase)(this)).u_ComTxt_StoryNormalTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_StoryNormalTextMeshProUGUI")));
			((SelectInstancePanelBase)(this)).u_ComTxt_StorySelectedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_StorySelectedTextMeshProUGUI")));
			((SelectInstancePanelBase)(this)).u_ComItem_CommonLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_CommonLockRectTransform")));
			((SelectInstancePanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CommonLockUIAnimationAdapter")));
			UIAnimationAdapter[] array7 = new UIAnimationAdapter[1];
			array7[ExprUtility.Multiply((-1691519837), (0))] = ((SelectInstancePanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array7));
			((SelectInstancePanelBase)(this)).u_ComStoryRedPoint = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStoryRedPoint")));
			((SelectInstancePanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_1")));
			UIAnimationAdapter[] array8 = new UIAnimationAdapter[1];
			array8[0] = ((SelectInstancePanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array8));
			((SelectInstancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((SelectInstancePanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((SelectInstancePanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((SelectInstancePanelBase)(this)).u_ComRewardLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComRewardLoopHorizontalScrollRect")));
			((SelectInstancePanelBase)(this)).u_ComBtn_FastUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_FastUIButton")));
			((SelectInstancePanelBase)(this)).u_ComBtn_State = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_State")));
			((SelectInstancePanelBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((SelectInstancePanelBase)(this)).u_ComSlot_EnterYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_EnterYIUIPrefabSlot")));
			((SelectInstancePanelBase)(this)).u_ComScriptHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComScriptHorizontalScrollRect")));
			((SelectInstancePanelBase)(this)).u_EventBtnCheckDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnCheckDetail")));
			((SelectInstancePanelBase)(this)).u_EventBtnCheckDetailHandle = (UIEventHandleP0)(((UIEventP0)(((SelectInstancePanelBase)(this)).u_EventBtnCheckDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnCheckDetailAction))));
			((SelectInstancePanelBase)(this)).u_EventBtnReview = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnReview")));
			((SelectInstancePanelBase)(this)).u_EventBtnReviewHandle = (UIEventHandleP0)(((UIEventP0)(((SelectInstancePanelBase)(this)).u_EventBtnReview)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnReviewAction))));
			((SelectInstancePanelBase)(this)).u_EventBtnSurvey = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnSurvey")));
			((SelectInstancePanelBase)(this)).u_EventBtnSurveyHandle = (UIEventHandleP0)(((UIEventP0)(((SelectInstancePanelBase)(this)).u_EventBtnSurvey)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnSurveyAction))));
			((SelectInstancePanelBase)(this)).u_EventBtnFastChallenge = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnFastChallenge")));
			((SelectInstancePanelBase)(this)).u_EventBtnFastChallengeHandle = (UIEventHandleP0)(((UIEventP0)(((SelectInstancePanelBase)(this)).u_EventBtnFastChallenge)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnFastChallengeAction))));
			((SelectInstancePanelBase)(this)).u_UIItem_Consume = (Item_Consume)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Consume>((string)("Item_Consume")));
			((SelectInstancePanelBase)(this)).u_UIItem_Consume_Main = (Item_Consume)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Consume>((string)("Item_Consume_Main")));
			((SelectInstancePanelBase)(this)).u_UIItem_RedTips_Small = (Item_RedTips_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_RedTips_Small>((string)("Item_RedTips_Small")));
			((SelectInstancePanelBase)(this)).Item_ConsumeList = (List<Item_Consume>)(new List<Item_Consume>(2)
			{
				((SelectInstancePanelBase)(this)).u_UIItem_Consume,
				((SelectInstancePanelBase)(this)).u_UIItem_Consume_Main
			});
			((SelectInstancePanelBase)(this)).u_UIPanel_Back = (Panel_Back)(YIUIFactory.InstantiateResetToFullScreen<Panel_Back>((RectTransform)(((SelectInstancePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIPanel_Back"), (UIBase)(((SelectInstancePanelBase)(this)).u_UIPanel_Back));
			((SelectInstancePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rumTimeChildUIBase = ((SelectInstancePanelBase)(this)).u_UIPanel_Back;
			((UIBase)(((SelectInstancePanelBase)(this)).u_UIPanel_Back)).SetState((StateBindTreeNode)(((SelectInstancePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.StateBindTreeNode));
			((SelectInstancePanelBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Big>((RectTransform)(((SelectInstancePanelBase)(this)).u_ComSlot_EnterYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Big"), (UIBase)(((SelectInstancePanelBase)(this)).u_UIBtn_Common_Big));
			((SelectInstancePanelBase)(this)).u_ComSlot_EnterYIUIPrefabSlot.rumTimeChildUIBase = ((SelectInstancePanelBase)(this)).u_UIBtn_Common_Big;
			((UIBase)(((SelectInstancePanelBase)(this)).u_UIBtn_Common_Big)).SetState((StateBindTreeNode)(((SelectInstancePanelBase)(this)).u_ComSlot_EnterYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SelectInstancePanelBase)(this)).u_EventBtnCheckDetail)).Remove((UIEventHandleP0)(((SelectInstancePanelBase)(this)).u_EventBtnCheckDetailHandle));
			((UIEventP0)(((SelectInstancePanelBase)(this)).u_EventBtnReview)).Remove((UIEventHandleP0)(((SelectInstancePanelBase)(this)).u_EventBtnReviewHandle));
			((UIEventP0)(((SelectInstancePanelBase)(this)).u_EventBtnSurvey)).Remove((UIEventHandleP0)(((SelectInstancePanelBase)(this)).u_EventBtnSurveyHandle));
			((UIEventP0)(((SelectInstancePanelBase)(this)).u_EventBtnFastChallenge)).Remove((UIEventHandleP0)(((SelectInstancePanelBase)(this)).u_EventBtnFastChallengeHandle));
		}

		protected virtual void OnEventBtnCheckDetailAction()
		{
		}

		protected virtual void OnEventBtnReviewAction()
		{
		}

		protected virtual void OnEventBtnSurveyAction()
		{
		}

		protected virtual void OnEventBtnFastChallengeAction()
		{
		}

		public virtual void ApplyStateSwitchinstance(ESwitchinstance stateEnum)
		{
			((UIStateBinder)(((SelectInstancePanelBase)(this)).u_ComSelectInstancePanelUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatedifferentarrowdirection(Edifferentarrowdirection stateEnum)
		{
			((UIStateBinder)(((SelectInstancePanelBase)(this)).u_ComDifferentarrowdirection)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateCultivate(ECultivate stateEnum)
		{
			((UIStateBinder)(((SelectInstancePanelBase)(this)).u_ComCultivate)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateGirlGroup(EGirlGroup stateEnum)
		{
			((UIStateBinder)(((SelectInstancePanelBase)(this)).u_ComGirlGroup)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateBtn_State(EBtn_State stateEnum)
		{
			((UIStateBinder)(((SelectInstancePanelBase)(this)).u_ComBtn_State)).ApplyState(((int)stateEnum));
		}
	}
}
