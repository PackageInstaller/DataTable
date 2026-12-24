namespace VGame.YIUI.IntelReport
{
	public abstract class IntelReportPanelBase : BasePanel
	{
		public enum ETabState
		{
			TAB_1,
			TAB_2
		}

		public const string PkgName = "IntelReport";

		public const string ResName = "IntelReportPanel";

		public const string ResLoadPath = "VGameUI/IntelReport/Prefabs/IntelReportPanel.prefab";

		public static string CoreBoxItem = "VGameUI/IntelReport/Prefabs/DependentRes/CoreBoxItem.prefab";

		public static string IntelReport_ChipInfo = "VGameUI/IntelReport/Prefabs/DependentRes/IntelReport_ChipInfo.prefab";

		public static string IntelReport_DailyInfo = "VGameUI/IntelReport/Prefabs/DependentRes/IntelReport_DailyInfo.prefab";

		public static string IntelReport_LeftBottomInfo = "VGameUI/IntelReport/Prefabs/DependentRes/IntelReport_LeftBottomInfo.prefab";

		public static string Item_Schedule = "VGameUI/IntelReport/Prefabs/DependentRes/Item_Schedule.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(1);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComIntelReportPanelUIAnimationAdapter { get; private set; }

		public UIButton u_ComTipsCloseUIButton { get; private set; }

		public UIButton u_ComBgClose1Button { get; private set; }

		public UIStateBinder u_ComTabState { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tab_1TextMeshProUGUI { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tab_2TextMeshProUGUI { get; private set; }

		public UIButton u_ComTxt_Tab_2UIButton { get; private set; }

		public UIButton u_ComClickUIButton_1 { get; private set; }

		public RectTransform u_ComImg_TabLine_1RectTransform { get; private set; }

		public RectTransform u_ComImg_TabLine_2RectTransform { get; private set; }

		public Animator u_ComItemTab_0Animator { get; private set; }

		public UIButton u_ComItemTab_0UIButton { get; private set; }

		public Animator u_ComItemTab_1Animator { get; private set; }

		public UIButton u_ComItemTab_1UIButton { get; private set; }

		public Animator u_ComItemTab_2Animator { get; private set; }

		public UIButton u_ComItemTab_2UIButton { get; private set; }

		public Animator u_ComItemTab_3Animator { get; private set; }

		public UIButton u_ComItemTab_3UIButton { get; private set; }

		public UIAnimationAdapter u_ComContentDetailUIAnimationAdapter { get; private set; }

		public RectTransform u_ComScheduleLIstRectTransform { get; private set; }

		public RectTransform u_ComAchievementListRectTransform { get; private set; }

		public RectTransform u_ComCoreBoxLIstRectTransform { get; private set; }

		public RectTransform u_ComReflectionCardListRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComReflectionCardListLoopVerticalScrollRect { get; private set; }

		public UIButton u_ComDetailButton_1UIButton { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public UIEventP0 u_EventCloseTips { get; private set; }

		protected UIEventHandleP0 u_EventCloseTipsHandle { get; private set; }

		public UIEventP1<int> u_EventTabSwitch { get; private set; }

		protected UIEventHandleP1<int> u_EventTabSwitchHandle { get; private set; }

		public UIEventP0 u_EventBack { get; private set; }

		protected UIEventHandleP0 u_EventBackHandle { get; private set; }

		public UIEventP0 u_EventHome { get; private set; }

		protected UIEventHandleP0 u_EventHomeHandle { get; private set; }

		public UIEventP0 u_EventU_ComItemTab_0Button { get; private set; }

		protected UIEventHandleP0 u_EventU_ComItemTab_0ButtonHandle { get; private set; }

		public UIEventP0 u_EventU_ComItemTab_1Button { get; private set; }

		protected UIEventHandleP0 u_EventU_ComItemTab_1ButtonHandle { get; private set; }

		public UIEventP0 u_EventU_ComItemTab_2Button { get; private set; }

		protected UIEventHandleP0 u_EventU_ComItemTab_2ButtonHandle { get; private set; }

		public UIEventP0 u_EventU_ComItemTab_3Button { get; private set; }

		protected UIEventHandleP0 u_EventU_ComItemTab_3ButtonHandle { get; private set; }

		public UIEventP0 u_EventU_ComBgClose1Button { get; private set; }

		protected UIEventHandleP0 u_EventU_ComBgClose1ButtonHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(CoreBoxItem);
			lstRes.Add(IntelReport_ChipInfo);
			lstRes.Add(IntelReport_DailyInfo);
			lstRes.Add(IntelReport_LeftBottomInfo);
			lstRes.Add(Item_Schedule);
		}

		protected sealed override void UIBind()
		{
			((IntelReportPanelBase)(this)).u_ComIntelReportPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComIntelReportPanelUIAnimationAdapter")));
			((IntelReportPanelBase)(this)).u_ComTipsCloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComTipsCloseUIButton")));
			((IntelReportPanelBase)(this)).u_ComBgClose1Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBgClose1Button")));
			((IntelReportPanelBase)(this)).u_ComTabState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTabState")));
			((IntelReportPanelBase)(this)).u_ComTxt_Tab_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tab_1TextMeshProUGUI")));
			((IntelReportPanelBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((IntelReportPanelBase)(this)).u_ComTxt_Tab_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tab_2TextMeshProUGUI")));
			((IntelReportPanelBase)(this)).u_ComTxt_Tab_2UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComTxt_Tab_2UIButton")));
			((IntelReportPanelBase)(this)).u_ComClickUIButton_1 = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton_1")));
			((IntelReportPanelBase)(this)).u_ComImg_TabLine_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_TabLine_1RectTransform")));
			((IntelReportPanelBase)(this)).u_ComImg_TabLine_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_TabLine_2RectTransform")));
			((IntelReportPanelBase)(this)).u_ComItemTab_0Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItemTab_0Animator")));
			((IntelReportPanelBase)(this)).u_ComItemTab_0UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItemTab_0UIButton")));
			((IntelReportPanelBase)(this)).u_ComItemTab_1Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItemTab_1Animator")));
			((IntelReportPanelBase)(this)).u_ComItemTab_1UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItemTab_1UIButton")));
			((IntelReportPanelBase)(this)).u_ComItemTab_2Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItemTab_2Animator")));
			((IntelReportPanelBase)(this)).u_ComItemTab_2UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItemTab_2UIButton")));
			((IntelReportPanelBase)(this)).u_ComItemTab_3Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItemTab_3Animator")));
			((IntelReportPanelBase)(this)).u_ComItemTab_3UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItemTab_3UIButton")));
			((IntelReportPanelBase)(this)).u_ComContentDetailUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComContentDetailUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((IntelReportPanelBase)(this)).u_ComContentDetailUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((IntelReportPanelBase)(this)).u_ComScheduleLIstRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComScheduleLIstRectTransform")));
			((IntelReportPanelBase)(this)).u_ComAchievementListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAchievementListRectTransform")));
			((IntelReportPanelBase)(this)).u_ComCoreBoxLIstRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCoreBoxLIstRectTransform")));
			((IntelReportPanelBase)(this)).u_ComReflectionCardListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComReflectionCardListRectTransform")));
			((IntelReportPanelBase)(this)).u_ComReflectionCardListLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComReflectionCardListLoopVerticalScrollRect")));
			((IntelReportPanelBase)(this)).u_ComDetailButton_1UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComDetailButton_1UIButton")));
			((IntelReportPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((IntelReportPanelBase)(this)).u_EventCloseTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseTips")));
			((IntelReportPanelBase)(this)).u_EventCloseTipsHandle = (UIEventHandleP0)(((UIEventP0)(((IntelReportPanelBase)(this)).u_EventCloseTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseTipsAction))));
			((IntelReportPanelBase)(this)).u_EventTabSwitch = (UIEventP1<int>)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP1<int>>((string)("u_EventTabSwitch")));
			((IntelReportPanelBase)(this)).u_EventTabSwitchHandle = (UIEventHandleP1<int>)(((UIEventP1<int>)(((IntelReportPanelBase)(this)).u_EventTabSwitch)).Add((UIEventDelegate<int>)(new UIEventDelegate<int>(OnEventTabSwitchAction))));
			((IntelReportPanelBase)(this)).u_EventBack = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBack")));
			((IntelReportPanelBase)(this)).u_EventBackHandle = (UIEventHandleP0)(((UIEventP0)(((IntelReportPanelBase)(this)).u_EventBack)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBackAction))));
			((IntelReportPanelBase)(this)).u_EventHome = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventHome")));
			((IntelReportPanelBase)(this)).u_EventHomeHandle = (UIEventHandleP0)(((UIEventP0)(((IntelReportPanelBase)(this)).u_EventHome)).Add((UIEventDelegate)(new UIEventDelegate(OnEventHomeAction))));
			((IntelReportPanelBase)(this)).u_EventU_ComItemTab_0Button = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComItemTab_0Button")));
			((IntelReportPanelBase)(this)).u_EventU_ComItemTab_0ButtonHandle = (UIEventHandleP0)(((UIEventP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_0Button)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComItemTab_0ButtonAction))));
			((IntelReportPanelBase)(this)).u_EventU_ComItemTab_1Button = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComItemTab_1Button")));
			((IntelReportPanelBase)(this)).u_EventU_ComItemTab_1ButtonHandle = (UIEventHandleP0)(((UIEventP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_1Button)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComItemTab_1ButtonAction))));
			((IntelReportPanelBase)(this)).u_EventU_ComItemTab_2Button = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComItemTab_2Button")));
			((IntelReportPanelBase)(this)).u_EventU_ComItemTab_2ButtonHandle = (UIEventHandleP0)(((UIEventP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_2Button)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComItemTab_2ButtonAction))));
			((IntelReportPanelBase)(this)).u_EventU_ComItemTab_3Button = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComItemTab_3Button")));
			((IntelReportPanelBase)(this)).u_EventU_ComItemTab_3ButtonHandle = (UIEventHandleP0)(((UIEventP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_3Button)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComItemTab_3ButtonAction))));
			((IntelReportPanelBase)(this)).u_EventU_ComBgClose1Button = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComBgClose1Button")));
			((IntelReportPanelBase)(this)).u_EventU_ComBgClose1ButtonHandle = (UIEventHandleP0)(((UIEventP0)(((IntelReportPanelBase)(this)).u_EventU_ComBgClose1Button)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComBgClose1ButtonAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((IntelReportPanelBase)(this)).u_EventCloseTips)).Remove((UIEventHandleP0)(((IntelReportPanelBase)(this)).u_EventCloseTipsHandle));
			((UIEventP1<int>)(((IntelReportPanelBase)(this)).u_EventTabSwitch)).Remove((UIEventHandleP1<int>)(((IntelReportPanelBase)(this)).u_EventTabSwitchHandle));
			((UIEventP0)(((IntelReportPanelBase)(this)).u_EventBack)).Remove((UIEventHandleP0)(((IntelReportPanelBase)(this)).u_EventBackHandle));
			((UIEventP0)(((IntelReportPanelBase)(this)).u_EventHome)).Remove((UIEventHandleP0)(((IntelReportPanelBase)(this)).u_EventHomeHandle));
			((UIEventP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_0Button)).Remove((UIEventHandleP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_0ButtonHandle));
			((UIEventP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_1Button)).Remove((UIEventHandleP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_1ButtonHandle));
			((UIEventP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_2Button)).Remove((UIEventHandleP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_2ButtonHandle));
			((UIEventP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_3Button)).Remove((UIEventHandleP0)(((IntelReportPanelBase)(this)).u_EventU_ComItemTab_3ButtonHandle));
			((UIEventP0)(((IntelReportPanelBase)(this)).u_EventU_ComBgClose1Button)).Remove((UIEventHandleP0)(((IntelReportPanelBase)(this)).u_EventU_ComBgClose1ButtonHandle));
		}

		protected virtual void OnEventCloseTipsAction()
		{
		}

		protected virtual void OnEventTabSwitchAction(int p1)
		{
		}

		protected virtual void OnEventBackAction()
		{
		}

		protected virtual void OnEventHomeAction()
		{
		}

		protected virtual void OnEventU_ComItemTab_0ButtonAction()
		{
		}

		protected virtual void OnEventU_ComItemTab_1ButtonAction()
		{
		}

		protected virtual void OnEventU_ComItemTab_2ButtonAction()
		{
		}

		protected virtual void OnEventU_ComItemTab_3ButtonAction()
		{
		}

		protected virtual void OnEventU_ComBgClose1ButtonAction()
		{
		}

		public virtual void ApplyStateTabState(ETabState stateEnum)
		{
			((UIStateBinder)(((IntelReportPanelBase)(this)).u_ComTabState)).ApplyState(((int)stateEnum));
		}
	}
}
