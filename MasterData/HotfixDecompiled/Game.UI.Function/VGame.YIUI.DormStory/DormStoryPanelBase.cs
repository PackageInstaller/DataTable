namespace VGame.YIUI.DormStory
{
	public abstract class DormStoryPanelBase : BasePanel
	{
		public enum EreadState
		{
			NoReward,
			Normal
		}

		public const string PkgName = "DormStory";

		public const string ResName = "DormStoryPanel";

		public const string ResLoadPath = "VGameUI/DormStory/Prefabs/DormStoryPanel.prefab";

		public static string BgItem = "VGameUI/DormStory/Prefabs/DependentRes/Items/BgItem.prefab";

		public static string MemoryFragItem = "VGameUI/DormStory/Prefabs/DependentRes/Items/MemoryFragItem.prefab";

		public static string PlotSummaryItem = "VGameUI/DormStory/Prefabs/DependentRes/Items/PlotSummaryItem.prefab";

		public static string StageItem = "VGameUI/DormStory/Prefabs/DependentRes/Items/StageItem.prefab";

		public static string TabItem = "VGameUI/DormStory/Prefabs/DependentRes/Items/TabItem.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_1 { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public ToggleGroup u_ComContentToggleGroup { get; private set; }

		public YIUIMatchUIElementSlot u_ComContentYIUIMatchUIElementSlot { get; private set; }

		public UIStateBinder u_ComReadState { get; private set; }

		public RectTransform u_ComNode_ProgressRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_2 { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num2TextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public RectTransform u_ComNode_EmptyRectTransform { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(BgItem);
			lstRes.Add(MemoryFragItem);
			lstRes.Add(PlotSummaryItem);
			lstRes.Add(StageItem);
			lstRes.Add(TabItem);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((DormStoryPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((DormStoryPanelBase)(this)).u_ComUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_1")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((DormStoryPanelBase)(this)).u_ComUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((DormStoryPanelBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((DormStoryPanelBase)(this)).u_ComContentToggleGroup = (ToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ToggleGroup>((string)("u_ComContentToggleGroup")));
			((DormStoryPanelBase)(this)).u_ComContentYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComContentYIUIMatchUIElementSlot")));
			((DormStoryPanelBase)(this)).u_ComReadState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComReadState")));
			((DormStoryPanelBase)(this)).u_ComNode_ProgressRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_ProgressRectTransform")));
			((DormStoryPanelBase)(this)).u_ComUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_2")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((DormStoryPanelBase)(this)).u_ComUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((DormStoryPanelBase)(this)).u_ComTxt_Num1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num1TextMeshProUGUI")));
			((DormStoryPanelBase)(this)).u_ComTxt_Num2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num2TextMeshProUGUI")));
			((DormStoryPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((DormStoryPanelBase)(this)).u_ComNode_EmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_EmptyRectTransform")));
			((DormStoryPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatereadState(EreadState stateEnum)
		{
			((UIStateBinder)(((DormStoryPanelBase)(this)).u_ComReadState)).ApplyState(((int)stateEnum));
		}
	}
}
