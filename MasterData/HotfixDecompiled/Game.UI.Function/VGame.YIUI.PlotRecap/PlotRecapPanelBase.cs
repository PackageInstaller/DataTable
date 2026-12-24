namespace VGame.YIUI.PlotRecap
{
	public abstract class PlotRecapPanelBase : BasePanel
	{
		public const string PkgName = "PlotRecap";

		public const string ResName = "PlotRecapPanel";

		public const string ResLoadPath = "VGameUI/PlotRecap/Prefabs/PlotRecapPanel.prefab";

		public static string Item_CollectAward = "VGameUI/PlotRecap/Prefabs/DependentRes/Item_CollectAward.prefab";

		public static string Item_DropdownMenu = "VGameUI/PlotRecap/Prefabs/DependentRes/Item_DropdownMenu.prefab";

		public static string PlotLineItem = "VGameUI/PlotRecap/Prefabs/DependentRes/PlotLineItem.prefab";

		public static string PlotTreeControlWidget = "VGameUI/PlotRecap/Prefabs/DependentRes/PlotTreeControlWidget.prefab";

		public static string PlotTreePictureItem = "VGameUI/PlotRecap/Prefabs/DependentRes/PlotTreePictureItem.prefab";

		public static string PlotTreeTextItem = "VGameUI/PlotRecap/Prefabs/DependentRes/PlotTreeTextItem.prefab";

		public static string ScaleItem = "VGameUI/PlotRecap/Prefabs/DependentRes/ScaleItem.prefab";

		public static string TopBarItem = "VGameUI/PlotRecap/Prefabs/DependentRes/TopBarItem.prefab";

		public static string UnlockPopupItem = "VGameUI/PlotRecap/Prefabs/DependentRes/UnlockPopupItem.prefab";

		public static string Panel_BackPath = "VGameUI/Common/Prefabs/Panel_Back.prefab";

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

		public UIAnimationAdapter u_ComUIAnimationAdapter_1 { get; private set; }

		public RectTransform u_ComUI_PlotRecapRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_2 { get; private set; }

		public TextMeshProUGUI u_ComStoryName { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BackYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComStoryProgressNum { get; private set; }

		public TextMeshProUGUI u_ComStoryProgressDen { get; private set; }

		public RectTransform u_ComImg_lineRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DropMenuYIUIPrefabSlot { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_DropdownMenu u_UIItem_DropdownMenu { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_CollectAward);
			lstRes.Add(Item_DropdownMenu);
			lstRes.Add(PlotLineItem);
			lstRes.Add(PlotTreeControlWidget);
			lstRes.Add(PlotTreePictureItem);
			lstRes.Add(PlotTreeTextItem);
			lstRes.Add(ScaleItem);
			lstRes.Add(TopBarItem);
			lstRes.Add(UnlockPopupItem);
			lstRes.Add(Panel_BackPath);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((PlotRecapPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((PlotRecapPanelBase)(this)).u_ComUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_1")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((PlotRecapPanelBase)(this)).u_ComUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((PlotRecapPanelBase)(this)).u_ComUI_PlotRecapRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_PlotRecapRectTransform")));
			((PlotRecapPanelBase)(this)).u_ComUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_2")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[0] = ((PlotRecapPanelBase)(this)).u_ComUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((PlotRecapPanelBase)(this)).u_ComStoryName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryName")));
			((PlotRecapPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BackYIUIPrefabSlot")));
			((PlotRecapPanelBase)(this)).u_ComStoryProgressNum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryProgressNum")));
			((PlotRecapPanelBase)(this)).u_ComStoryProgressDen = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryProgressDen")));
			((PlotRecapPanelBase)(this)).u_ComImg_lineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_lineRectTransform")));
			((PlotRecapPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((PlotRecapPanelBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DropMenuYIUIPrefabSlot")));
			((PlotRecapPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(YIUIFactory.InstantiateResetToFullScreen<Panel_Back>((RectTransform)(((PlotRecapPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIPanel_Back"), (UIBase)(((PlotRecapPanelBase)(this)).u_UIPanel_Back));
			((PlotRecapPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rumTimeChildUIBase = ((PlotRecapPanelBase)(this)).u_UIPanel_Back;
			((UIBase)(((PlotRecapPanelBase)(this)).u_UIPanel_Back)).SetState((StateBindTreeNode)(((PlotRecapPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.StateBindTreeNode));
			((PlotRecapPanelBase)(this)).u_UIItem_DropdownMenu = (VGame.YIUI.PlotRecap.Item_DropdownMenu)(YIUIFactory.InstantiateResetToFullScreen<VGame.YIUI.PlotRecap.Item_DropdownMenu>((RectTransform)(((PlotRecapPanelBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_DropdownMenu"), (UIBase)(((PlotRecapPanelBase)(this)).u_UIItem_DropdownMenu));
			((PlotRecapPanelBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot.rumTimeChildUIBase = ((PlotRecapPanelBase)(this)).u_UIItem_DropdownMenu;
			((UIBase)(((PlotRecapPanelBase)(this)).u_UIItem_DropdownMenu)).SetState((StateBindTreeNode)(((PlotRecapPanelBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
