namespace VGame.YIUI.CultivationDaySettlement
{
	public abstract class DaySettlement1ViewBase : BaseView
	{
		public const string PkgName = "CultivationDaySettlement";

		public const string ResName = "DaySettlement1View";

		public const string ResLoadPath = "VGameUI/CultivationDaySettlement/Prefabs/DaySettlement1View.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComDaySettlement1ViewUIAnimationAdapter { get; private set; }

		public RectTransform u_ComLoopScrollDaySettlementRectTransform { get; private set; }

		public UIEventP0 u_EventNextPage { get; private set; }

		protected UIEventHandleP0 u_EventNextPageHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((DaySettlement1ViewBase)(this)).u_ComDaySettlement1ViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDaySettlement1ViewUIAnimationAdapter")));
			((DaySettlement1ViewBase)(this)).u_ComLoopScrollDaySettlementRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLoopScrollDaySettlementRectTransform")));
			((DaySettlement1ViewBase)(this)).u_EventNextPage = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventNextPage")));
			((DaySettlement1ViewBase)(this)).u_EventNextPageHandle = (UIEventHandleP0)(((UIEventP0)(((DaySettlement1ViewBase)(this)).u_EventNextPage)).Add((UIEventDelegate)(new UIEventDelegate(OnEventNextPageAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DaySettlement1ViewBase)(this)).u_EventNextPage)).Remove((UIEventHandleP0)(((DaySettlement1ViewBase)(this)).u_EventNextPageHandle));
		}

		protected virtual void OnEventNextPageAction()
		{
		}
	}
}
