namespace VGame.YIUI.BattleVideo
{
	public abstract class BattleVideoPanelBase : BasePanel
	{
		public const string PkgName = "BattleVideo";

		public const string ResName = "BattleVideoPanel";

		public const string ResLoadPath = "VGameUI/BattleVideo/Prefabs/BattleVideoPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public DragCallback u_ComPanelDragCallback { get; private set; }

		public WwiseCriManaMovieController u_ComVideoWwiseCriManaMovieController { get; private set; }

		public Image u_ComBlockerImage { get; private set; }

		public AspectRatioFitter u_ComVideoAspectRatioFitter { get; private set; }

		public UIEventP0 u_EventSub { get; private set; }

		protected UIEventHandleP0 u_EventSubHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BattleVideoPanelBase)(this)).u_ComPanelDragCallback = (DragCallback)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragCallback>((string)("u_ComPanelDragCallback")));
			((BattleVideoPanelBase)(this)).u_ComVideoWwiseCriManaMovieController = (WwiseCriManaMovieController)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<WwiseCriManaMovieController>((string)("u_ComVideoWwiseCriManaMovieController")));
			((BattleVideoPanelBase)(this)).u_ComBlockerImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBlockerImage")));
			((BattleVideoPanelBase)(this)).u_ComVideoAspectRatioFitter = (AspectRatioFitter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<AspectRatioFitter>((string)("u_ComVideoAspectRatioFitter")));
			((BattleVideoPanelBase)(this)).u_EventSub = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSub")));
			((BattleVideoPanelBase)(this)).u_EventSubHandle = (UIEventHandleP0)(((UIEventP0)(((BattleVideoPanelBase)(this)).u_EventSub)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSubAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((BattleVideoPanelBase)(this)).u_EventSub)).Remove((UIEventHandleP0)(((BattleVideoPanelBase)(this)).u_EventSubHandle));
		}

		protected virtual void OnEventSubAction()
		{
		}
	}
}
