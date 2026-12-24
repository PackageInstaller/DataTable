namespace VGame.YIUI.CalendarInterface
{
	public abstract class CalendarInterfacePanelBase : BasePanel
	{
		public const string PkgName = "CalendarInterface";

		public const string ResName = "CalendarInterfacePanel";

		public const string ResLoadPath = "VGameUI/CalendarInterface/Prefabs/CalendarInterfacePanel.prefab";

		public static string CalendarItem = "VGameUI/CalendarInterface/Prefabs/DependentRes/Item/CalendarItem.prefab";

		public static string GameProgressItem = "VGameUI/CalendarInterface/Prefabs/DependentRes/Item/GameProgressItem.prefab";

		public static string Item_CalendarICondition = "VGameUI/CalendarInterface/Prefabs/DependentRes/Item/Item_CalendarICondition.prefab";

		public static string Item_ScheduleRules = "VGameUI/CalendarInterface/Prefabs/DependentRes/Item/Item_ScheduleRules.prefab";

		public static string ScheduleRulesGroup = "VGameUI/CalendarInterface/Prefabs/DependentRes/Item/ScheduleRulesGroup.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComBgImageRectTransform { get; private set; }

		public Image u_ComBgImageImage { get; private set; }

		public RectTransform u_ComSnapLoopScrollHorizontalRectTransform { get; private set; }

		public TextMeshProUGUI u_ComEventBackgroundTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLeftTopRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_WinningTitle { get; private set; }

		public TextMeshProUGUI u_ComTxt_w8TextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_WinningPointsUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_WinningPointsValue { get; private set; }

		public Image u_ComImg_SliderImage { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public UIButton u_ComMatchInformationUIButton { get; private set; }

		public RectTransform u_ComMatchInformationImg_NormalRectTransform { get; private set; }

		public TextMeshProUGUI u_ComMatchInformationTxtTextMeshProUGUI_1 { get; private set; }

		public RectTransform u_ComMatchInformationImg_SpecialRectTransform { get; private set; }

		public TextMeshProUGUI u_ComMatchInformationTxtTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNewIntelligenceTipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ScoreTextMeshProUGUI { get; private set; }

		public RectTransform u_ComUI_TipsRectTransform { get; private set; }

		public UIAnimationAdapter u_ComLock_TipsUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComW_TextTextMeshProUGUI { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public UIEventP0 u_EventBacktrack { get; private set; }

		protected UIEventHandleP0 u_EventBacktrackHandle { get; private set; }

		public UIEventP0 u_EventMatchInformation { get; private set; }

		protected UIEventHandleP0 u_EventMatchInformationHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(CalendarItem);
			lstRes.Add(GameProgressItem);
			lstRes.Add(Item_CalendarICondition);
			lstRes.Add(Item_ScheduleRules);
			lstRes.Add(ScheduleRulesGroup);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((CalendarInterfacePanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((CalendarInterfacePanelBase)(this)).u_ComBgImageRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBgImageRectTransform")));
			((CalendarInterfacePanelBase)(this)).u_ComBgImageImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBgImageImage")));
			((CalendarInterfacePanelBase)(this)).u_ComSnapLoopScrollHorizontalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSnapLoopScrollHorizontalRectTransform")));
			((CalendarInterfacePanelBase)(this)).u_ComEventBackgroundTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComEventBackgroundTxtTextMeshProUGUI")));
			((CalendarInterfacePanelBase)(this)).u_ComLeftTopRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLeftTopRectTransform")));
			((CalendarInterfacePanelBase)(this)).u_ComTxt_WinningTitle = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_WinningTitle")));
			((CalendarInterfacePanelBase)(this)).u_ComTxt_w8TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_w8TextMeshProUGUI")));
			((CalendarInterfacePanelBase)(this)).u_ComBtn_WinningPointsUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_WinningPointsUIButton")));
			((CalendarInterfacePanelBase)(this)).u_ComTxt_WinningPointsValue = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_WinningPointsValue")));
			((CalendarInterfacePanelBase)(this)).u_ComImg_SliderImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SliderImage")));
			((CalendarInterfacePanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((CalendarInterfacePanelBase)(this)).u_ComMatchInformationUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComMatchInformationUIButton")));
			((CalendarInterfacePanelBase)(this)).u_ComMatchInformationImg_NormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMatchInformationImg_NormalRectTransform")));
			((CalendarInterfacePanelBase)(this)).u_ComMatchInformationTxtTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMatchInformationTxtTextMeshProUGUI_1")));
			((CalendarInterfacePanelBase)(this)).u_ComMatchInformationImg_SpecialRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMatchInformationImg_SpecialRectTransform")));
			((CalendarInterfacePanelBase)(this)).u_ComMatchInformationTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMatchInformationTxtTextMeshProUGUI")));
			((CalendarInterfacePanelBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((CalendarInterfacePanelBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((CalendarInterfacePanelBase)(this)).u_ComNewIntelligenceTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNewIntelligenceTipsRectTransform")));
			((CalendarInterfacePanelBase)(this)).u_ComTxt_ScoreTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ScoreTextMeshProUGUI")));
			((CalendarInterfacePanelBase)(this)).u_ComUI_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_TipsRectTransform")));
			((CalendarInterfacePanelBase)(this)).u_ComLock_TipsUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLock_TipsUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((CalendarInterfacePanelBase)(this)).u_ComLock_TipsUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CalendarInterfacePanelBase)(this)).u_ComW_TextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_TextTextMeshProUGUI")));
			((CalendarInterfacePanelBase)(this)).u_EventBacktrack = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBacktrack")));
			((CalendarInterfacePanelBase)(this)).u_EventBacktrackHandle = (UIEventHandleP0)(((UIEventP0)(((CalendarInterfacePanelBase)(this)).u_EventBacktrack)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBacktrackAction))));
			((CalendarInterfacePanelBase)(this)).u_EventMatchInformation = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventMatchInformation")));
			((CalendarInterfacePanelBase)(this)).u_EventMatchInformationHandle = (UIEventHandleP0)(((UIEventP0)(((CalendarInterfacePanelBase)(this)).u_EventMatchInformation)).Add((UIEventDelegate)(new UIEventDelegate(OnEventMatchInformationAction))));
			((CalendarInterfacePanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CalendarInterfacePanelBase)(this)).u_EventBacktrack)).Remove((UIEventHandleP0)(((CalendarInterfacePanelBase)(this)).u_EventBacktrackHandle));
			((UIEventP0)(((CalendarInterfacePanelBase)(this)).u_EventMatchInformation)).Remove((UIEventHandleP0)(((CalendarInterfacePanelBase)(this)).u_EventMatchInformationHandle));
		}

		protected virtual void OnEventBacktrackAction()
		{
		}

		protected virtual void OnEventMatchInformationAction()
		{
		}
	}
}
