namespace VGame.YIUI.PVPJoinRoom
{
	public abstract class PVPJoinRoomPanelBase : BasePanel
	{
		public const string PkgName = "PVPJoinRoom";

		public const string ResName = "PVPJoinRoomPanel";

		public const string ResLoadPath = "VGameUI/PVPJoinRoom/Prefabs/PVPJoinRoomPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Item_NumericKeypad u_UIItem_NumericKeypad { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((PVPJoinRoomPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((PVPJoinRoomPanelBase)(this)).u_UIItem_NumericKeypad = (Item_NumericKeypad)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NumericKeypad>((string)("Item_NumericKeypad")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
