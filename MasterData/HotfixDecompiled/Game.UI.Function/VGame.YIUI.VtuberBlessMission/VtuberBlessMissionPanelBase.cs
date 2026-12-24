namespace VGame.YIUI.VtuberBlessMission
{
	public abstract class VtuberBlessMissionPanelBase : BasePanel
	{
		public const string PkgName = "VtuberBlessMission";

		public const string ResName = "VtuberBlessMissionPanel";

		public const string ResLoadPath = "VGameUI/VtuberBlessMission/Prefabs/VtuberBlessMissionPanel.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComScroll_MissionListLoopVerticalScrollRect { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((VtuberBlessMissionPanelBase)(this)).u_ComScroll_MissionListLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComScroll_MissionListLoopVerticalScrollRect")));
			((VtuberBlessMissionPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
