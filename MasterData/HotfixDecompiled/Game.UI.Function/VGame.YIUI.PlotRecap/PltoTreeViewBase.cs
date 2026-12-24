namespace VGame.YIUI.PlotRecap
{
	public abstract class PltoTreeViewBase : BaseView
	{
		public const string PkgName = "PlotRecap";

		public const string ResName = "PltoTreeView";

		public const string ResLoadPath = "VGameUI/PlotRecap/Prefabs/PltoTreeView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public TextMeshProUGUI u_ComStoryTitle { get; private set; }

		public PanZoomCanvas u_ComPanZoomCanvasPanZoomCanvas { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DropMenuYIUIPrefabSlot { get; private set; }

		public ScaleItem u_UIScaleItem { get; private set; }

		public Item_DropdownMenu u_UIItem_DropdownMenu { get; private set; }

		protected sealed override void UIBind()
		{
			((PltoTreeViewBase)(this)).u_ComStoryTitle = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryTitle")));
			((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas = (PanZoomCanvas)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PanZoomCanvas>((string)("u_ComPanZoomCanvasPanZoomCanvas")));
			((PltoTreeViewBase)(this)).u_ComGameObjectYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot")));
			((PltoTreeViewBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DropMenuYIUIPrefabSlot")));
			((PltoTreeViewBase)(this)).u_UIScaleItem = (ScaleItem)(YIUIFactory.InstantiateResetToFullScreen<ScaleItem>((RectTransform)(((PltoTreeViewBase)(this)).u_ComGameObjectYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIScaleItem"), (UIBase)(((PltoTreeViewBase)(this)).u_UIScaleItem));
			((PltoTreeViewBase)(this)).u_ComGameObjectYIUIPrefabSlot.rumTimeChildUIBase = ((PltoTreeViewBase)(this)).u_UIScaleItem;
			((UIBase)(((PltoTreeViewBase)(this)).u_UIScaleItem)).SetState((StateBindTreeNode)(((PltoTreeViewBase)(this)).u_ComGameObjectYIUIPrefabSlot.StateBindTreeNode));
			((PltoTreeViewBase)(this)).u_UIItem_DropdownMenu = (VGame.YIUI.PlotRecap.Item_DropdownMenu)(YIUIFactory.InstantiateResetToFullScreen<VGame.YIUI.PlotRecap.Item_DropdownMenu>((RectTransform)(((PltoTreeViewBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_DropdownMenu"), (UIBase)(((PltoTreeViewBase)(this)).u_UIItem_DropdownMenu));
			((PltoTreeViewBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot.rumTimeChildUIBase = ((PltoTreeViewBase)(this)).u_UIItem_DropdownMenu;
			((UIBase)(((PltoTreeViewBase)(this)).u_UIItem_DropdownMenu)).SetState((StateBindTreeNode)(((PltoTreeViewBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
