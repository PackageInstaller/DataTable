namespace VGame.YIUI.Mall
{
	public abstract class MallPanelBase : BasePanel
	{
		public const string PkgName = "Mall";

		public const string ResName = "MallPanel";

		public const string ResLoadPath = "VGameUI/Mall/Prefabs/MallPanel.prefab";

		public static string Item_MallItem = "VGameUI/Mall/Prefabs/DependentRes/Item_MallItem.prefab";

		public static string Item_PurchaseContent = "VGameUI/Mall/Prefabs/DependentRes/Item_PurchaseContent.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public VGameToggleGroup u_ComTabListVGameToggleGroup { get; private set; }

		public Animator u_ComMallPanelAnimator { get; private set; }

		public CurrencyGroup u_UICurrencyGroup { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_MallItem);
			lstRes.Add(Item_PurchaseContent);
		}

		protected sealed override void UIBind()
		{
			((MallPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((MallPanelBase)(this)).u_ComTabListVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComTabListVGameToggleGroup")));
			((MallPanelBase)(this)).u_ComMallPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComMallPanelAnimator")));
			((MallPanelBase)(this)).u_UICurrencyGroup = (CurrencyGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CurrencyGroup>((string)("CurrencyGroup")));
			((MallPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
