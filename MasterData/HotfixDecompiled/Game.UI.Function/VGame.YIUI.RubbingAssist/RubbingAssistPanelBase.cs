namespace VGame.YIUI.RubbingAssist
{
	public abstract class RubbingAssistPanelBase : BasePanel
	{
		public enum EcontentStates
		{
			empty,
			normal
		}

		public enum ElistStates
		{
			empty,
			normal,
			EmptyNoBtn
		}

		public enum EIsSelected
		{
			Selected,
			Unselected
		}

		public enum EIsOverload
		{
			NotOverload,
			Overload
		}

		public const string PkgName = "RubbingAssist";

		public const string ResName = "RubbingAssistPanel";

		public const string ResLoadPath = "VGameUI/RubbingAssist/Prefabs/RubbingAssistPanel.prefab";

		public static string Itme_RubbAssist = "VGameUI/RubbingAssist/Prefabs/DependentRes/Itme_RubbAssist.prefab";

		public static string ReHoemBtn = "VGameUI/RubbingAssist/Prefabs/DependentRes/ReHoemBtn.prefab";

		public static string ReturnBtn = "VGameUI/RubbingAssist/Prefabs/DependentRes/ReturnBtn.prefab";

		public static string RubbSlotItem = "VGameUI/RubbingAssist/Prefabs/DependentRes/RubbSlotItem.prefab";

		public static string RubbSlotItemSmall = "VGameUI/RubbingAssist/Prefabs/DependentRes/RubbSlotItemSmall.prefab";

		public static string SetImgRubb = "VGameUI/RubbingAssist/Prefabs/DependentRes/SetImgRubb.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComRubbingAssistPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComCommonCopyProcessBgUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComContentStates { get; private set; }

		public UIButton u_ComRubbingBtnButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_scheduleTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_UpTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComListStates { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public UIButton u_ComNoneUIButton { get; private set; }

		public RectTransform u_ComNoneInfoRectTransform { get; private set; }

		public UIButton u_ComExamineUPButton { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComBottm_LineRectTransform { get; private set; }

		public VGameToggleGroup u_ComToggleGruopVGameToggleGroup { get; private set; }

		public UIStateBinder u_ComIsSelected { get; private set; }

		public Image u_ComRarityArrowUpImage { get; private set; }

		public Image u_ComRarityArrowDownImage { get; private set; }

		public UIStateBinder u_ComIsSelected_1 { get; private set; }

		public Image u_ComCapacityArrowUpImage { get; private set; }

		public Image u_ComCapacityArrowDownImage { get; private set; }

		public UIStateBinder u_ComIsOverload { get; private set; }

		public TextMeshProUGUI u_ComTxt_scheduleTextMeshProUGUI { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_AssistCard_Big u_UIItem_AssistCard_Big { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid { get; private set; }

		public SetImgRubb u_UISetImgRubb { get; private set; }

		public UIEventP0 u_EventU_ComRubbingBtnButton { get; private set; }

		protected UIEventHandleP0 u_EventU_ComRubbingBtnButtonHandle { get; private set; }

		public UIEventP0 u_EventU_ComExamineUPButton { get; private set; }

		protected UIEventHandleP0 u_EventU_ComExamineUPButtonHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Itme_RubbAssist);
			lstRes.Add(ReHoemBtn);
			lstRes.Add(ReturnBtn);
			lstRes.Add(RubbSlotItem);
			lstRes.Add(RubbSlotItemSmall);
			lstRes.Add(SetImgRubb);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((RubbingAssistPanelBase)(this)).u_ComRubbingAssistPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComRubbingAssistPanelUIAnimationAdapter")));
			((RubbingAssistPanelBase)(this)).u_ComCommonCopyProcessBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonCopyProcessBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((RubbingAssistPanelBase)(this)).u_ComCommonCopyProcessBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((RubbingAssistPanelBase)(this)).u_ComContentStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComContentStates")));
			((RubbingAssistPanelBase)(this)).u_ComRubbingBtnButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComRubbingBtnButton")));
			((RubbingAssistPanelBase)(this)).u_ComTxt_scheduleTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_scheduleTextMeshProUGUI_1")));
			((RubbingAssistPanelBase)(this)).u_ComTxt_UpTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_UpTextMeshProUGUI")));
			((RubbingAssistPanelBase)(this)).u_ComListStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComListStates")));
			((RubbingAssistPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((RubbingAssistPanelBase)(this)).u_ComNoneUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComNoneUIButton")));
			((RubbingAssistPanelBase)(this)).u_ComNoneInfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNoneInfoRectTransform")));
			((RubbingAssistPanelBase)(this)).u_ComExamineUPButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComExamineUPButton")));
			((RubbingAssistPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((RubbingAssistPanelBase)(this)).u_ComBottm_LineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBottm_LineRectTransform")));
			((RubbingAssistPanelBase)(this)).u_ComToggleGruopVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComToggleGruopVGameToggleGroup")));
			((RubbingAssistPanelBase)(this)).u_ComIsSelected = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsSelected")));
			((RubbingAssistPanelBase)(this)).u_ComRarityArrowUpImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComRarityArrowUpImage")));
			((RubbingAssistPanelBase)(this)).u_ComRarityArrowDownImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComRarityArrowDownImage")));
			((RubbingAssistPanelBase)(this)).u_ComIsSelected_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsSelected_1")));
			((RubbingAssistPanelBase)(this)).u_ComCapacityArrowUpImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCapacityArrowUpImage")));
			((RubbingAssistPanelBase)(this)).u_ComCapacityArrowDownImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCapacityArrowDownImage")));
			((RubbingAssistPanelBase)(this)).u_ComIsOverload = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsOverload")));
			((RubbingAssistPanelBase)(this)).u_ComTxt_scheduleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_scheduleTextMeshProUGUI")));
			((RubbingAssistPanelBase)(this)).u_EventU_ComRubbingBtnButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComRubbingBtnButton")));
			((RubbingAssistPanelBase)(this)).u_EventU_ComRubbingBtnButtonHandle = (UIEventHandleP0)(((UIEventP0)(((RubbingAssistPanelBase)(this)).u_EventU_ComRubbingBtnButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComRubbingBtnButtonAction))));
			((RubbingAssistPanelBase)(this)).u_EventU_ComExamineUPButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComExamineUPButton")));
			((RubbingAssistPanelBase)(this)).u_EventU_ComExamineUPButtonHandle = (UIEventHandleP0)(((UIEventP0)(((RubbingAssistPanelBase)(this)).u_EventU_ComExamineUPButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComExamineUPButtonAction))));
			((RubbingAssistPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((RubbingAssistPanelBase)(this)).u_UIItem_AssistCard_Big = (Item_AssistCard_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_AssistCard_Big>((string)("Item_AssistCard_Big")));
			((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("Btn_Common_Mid")));
			((RubbingAssistPanelBase)(this)).u_UISetImgRubb = (SetImgRubb)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SetImgRubb>((string)("SetImgRubb")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((RubbingAssistPanelBase)(this)).u_EventU_ComRubbingBtnButton)).Remove((UIEventHandleP0)(((RubbingAssistPanelBase)(this)).u_EventU_ComRubbingBtnButtonHandle));
			((UIEventP0)(((RubbingAssistPanelBase)(this)).u_EventU_ComExamineUPButton)).Remove((UIEventHandleP0)(((RubbingAssistPanelBase)(this)).u_EventU_ComExamineUPButtonHandle));
		}

		protected virtual void OnEventU_ComRubbingBtnButtonAction()
		{
		}

		protected virtual void OnEventU_ComExamineUPButtonAction()
		{
		}

		public virtual void ApplyStatecontentStates(EcontentStates stateEnum)
		{
			((UIStateBinder)(((RubbingAssistPanelBase)(this)).u_ComContentStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatelistStates(ElistStates stateEnum)
		{
			((UIStateBinder)(((RubbingAssistPanelBase)(this)).u_ComListStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsSelected(EIsSelected stateEnum)
		{
			((UIStateBinder)(((RubbingAssistPanelBase)(this)).u_ComIsSelected_1)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsOverload(EIsOverload stateEnum)
		{
			((UIStateBinder)(((RubbingAssistPanelBase)(this)).u_ComIsOverload)).ApplyState(((int)stateEnum));
		}
	}
}
