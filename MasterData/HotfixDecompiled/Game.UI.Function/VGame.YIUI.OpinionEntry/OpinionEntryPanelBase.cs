namespace VGame.YIUI.OpinionEntry
{
	public abstract class OpinionEntryPanelBase : BasePanel
	{
		public const string PkgName = "OpinionEntry";

		public const string ResName = "OpinionEntryPanel";

		public const string ResLoadPath = "VGameUI/OpinionEntry/Prefabs/OpinionEntryPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)2;

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 99;

		public UIDoubleClick u_ComOpenDebugPanelBtnUIDoubleClick { get; private set; }

		public GMFloatButtonRight u_ComOpenDebugPanelBtnGMFloatButtonRight { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((OpinionEntryPanelBase)(this)).u_ComOpenDebugPanelBtnUIDoubleClick = (UIDoubleClick)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDoubleClick>((string)("u_ComOpenDebugPanelBtnUIDoubleClick")));
			((OpinionEntryPanelBase)(this)).u_ComOpenDebugPanelBtnGMFloatButtonRight = (GMFloatButtonRight)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<GMFloatButtonRight>((string)("u_ComOpenDebugPanelBtnGMFloatButtonRight")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
