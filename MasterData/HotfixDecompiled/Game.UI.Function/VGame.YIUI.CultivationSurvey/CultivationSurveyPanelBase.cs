namespace VGame.YIUI.CultivationSurvey
{
	public abstract class CultivationSurveyPanelBase : BasePanel
	{
		public const string PkgName = "CultivationSurvey";

		public const string ResName = "CultivationSurveyPanel";

		public const string ResLoadPath = "VGameUI/CultivationSurvey/Prefabs/CultivationSurveyPanel.prefab";

		public static string CultivationSurveyItem = "VGameUI/CultivationSurvey/Prefabs/DependentRes/CultivationSurveyItem.prefab";

		public static string CultivationSurveyItem2 = "VGameUI/CultivationSurvey/Prefabs/DependentRes/CultivationSurveyItem2.prefab";

		public static string Item_SurveyAwardList = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyAwardList.prefab";

		public static string Item_SurveyClueList = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyClueList.prefab";

		public static string Item_UnlockDetails = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_UnlockDetails.prefab";

		public static string Item_UnlockList = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_UnlockList.prefab";

		public static string SectionItem = "VGameUI/CultivationSurvey/Prefabs/DependentRes/SectionItem.prefab";

		public static string SurveyListView = "VGameUI/CultivationSurvey/Prefabs/DependentRes/SurveyListView.prefab";

		public static string TargetTaskItem = "VGameUI/CultivationSurvey/Prefabs/DependentRes/TargetTaskItem.prefab";

		public static string TaskListView = "VGameUI/CultivationSurvey/Prefabs/DependentRes/TaskListView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => 1913848805;

		public UIAnimationAdapter u_ComCultivationSurveyPanelUIAnimationAdapter { get; private set; }

		public UIButton u_ComUIBlockBGUIButton { get; private set; }

		public UIAnimationAdapter u_ComSurveyCommonBgUIAnimationAdapter { get; private set; }

		public CanvasGroup u_ComPanel_BgCanvasGroup { get; private set; }

		public TextMeshProUGUI u_ComText_ProgressTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_TipsUIButton { get; private set; }

		public Animator u_ComBtn_SurveyProgressAnimator { get; private set; }

		public Animator u_ComBtn_UnlockConditionAnimator { get; private set; }

		public RectTransform u_ComSurveyListViewRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public RectTransform u_ComGuideLineRectTransform { get; private set; }

		public RectTransform u_ComTaskListViewRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect_1 { get; private set; }

		public UIDataValueString u_DataSurveyName { get; private set; }

		public UIDataValueString u_DataTargetName { get; private set; }

		public TargetTaskItem u_UITargetTaskItem { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public UIEventP1<int> u_EventSwitchView { get; private set; }

		protected UIEventHandleP1<int> u_EventSwitchViewHandle { get; private set; }

		public UIEventP0 u_EventSwitchTips { get; private set; }

		protected UIEventHandleP0 u_EventSwitchTipsHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(CultivationSurveyItem);
			lstRes.Add(CultivationSurveyItem2);
			lstRes.Add(Item_SurveyAwardList);
			lstRes.Add(Item_SurveyClueList);
			lstRes.Add(Item_UnlockDetails);
			lstRes.Add(Item_UnlockList);
			lstRes.Add(SectionItem);
			lstRes.Add(SurveyListView);
			lstRes.Add(TargetTaskItem);
			lstRes.Add(TaskListView);
		}

		protected sealed override void UIBind()
		{
			((CultivationSurveyPanelBase)(this)).u_ComCultivationSurveyPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSurveyPanelUIAnimationAdapter")));
			((CultivationSurveyPanelBase)(this)).u_ComUIBlockBGUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComUIBlockBGUIButton")));
			((CultivationSurveyPanelBase)(this)).u_ComSurveyCommonBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComSurveyCommonBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((CultivationSurveyPanelBase)(this)).u_ComSurveyCommonBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CultivationSurveyPanelBase)(this)).u_ComPanel_BgCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComPanel_BgCanvasGroup")));
			((CultivationSurveyPanelBase)(this)).u_ComText_ProgressTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ProgressTextMeshProUGUI")));
			((CultivationSurveyPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CultivationSurveyPanelBase)(this)).u_ComBtn_TipsUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_TipsUIButton")));
			((CultivationSurveyPanelBase)(this)).u_ComBtn_SurveyProgressAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtn_SurveyProgressAnimator")));
			((CultivationSurveyPanelBase)(this)).u_ComBtn_UnlockConditionAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtn_UnlockConditionAnimator")));
			((CultivationSurveyPanelBase)(this)).u_ComSurveyListViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSurveyListViewRectTransform")));
			((CultivationSurveyPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((CultivationSurveyPanelBase)(this)).u_ComGuideLineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGuideLineRectTransform")));
			((CultivationSurveyPanelBase)(this)).u_ComTaskListViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTaskListViewRectTransform")));
			((CultivationSurveyPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect_1 = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect_1")));
			((CultivationSurveyPanelBase)(this)).u_DataSurveyName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataSurveyName")));
			((CultivationSurveyPanelBase)(this)).u_DataTargetName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataTargetName")));
			((CultivationSurveyPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((CultivationSurveyPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationSurveyPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((CultivationSurveyPanelBase)(this)).u_EventSwitchView = (UIEventP1<int>)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP1<int>>((string)("u_EventSwitchView")));
			((CultivationSurveyPanelBase)(this)).u_EventSwitchViewHandle = (UIEventHandleP1<int>)(((UIEventP1<int>)(((CultivationSurveyPanelBase)(this)).u_EventSwitchView)).Add((UIEventDelegate<int>)(new UIEventDelegate<int>(OnEventSwitchViewAction))));
			((CultivationSurveyPanelBase)(this)).u_EventSwitchTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSwitchTips")));
			((CultivationSurveyPanelBase)(this)).u_EventSwitchTipsHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationSurveyPanelBase)(this)).u_EventSwitchTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSwitchTipsAction))));
			((CultivationSurveyPanelBase)(this)).u_UITargetTaskItem = (TargetTaskItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<TargetTaskItem>((string)("TargetTaskItem")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationSurveyPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((CultivationSurveyPanelBase)(this)).u_EventCloseHandle));
			((UIEventP1<int>)(((CultivationSurveyPanelBase)(this)).u_EventSwitchView)).Remove((UIEventHandleP1<int>)(((CultivationSurveyPanelBase)(this)).u_EventSwitchViewHandle));
			((UIEventP0)(((CultivationSurveyPanelBase)(this)).u_EventSwitchTips)).Remove((UIEventHandleP0)(((CultivationSurveyPanelBase)(this)).u_EventSwitchTipsHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}

		protected virtual void OnEventSwitchViewAction(int p1)
		{
		}

		protected virtual void OnEventSwitchTipsAction()
		{
		}
	}
}
