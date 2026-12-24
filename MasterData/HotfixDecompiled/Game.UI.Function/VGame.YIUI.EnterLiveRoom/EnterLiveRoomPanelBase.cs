namespace VGame.YIUI.EnterLiveRoom
{
	public abstract class EnterLiveRoomPanelBase : BasePanel
	{
		public const string PkgName = "EnterLiveRoom";

		public const string ResName = "EnterLiveRoomPanel";

		public const string ResLoadPath = "VGameUI/EnterLiveRoom/Prefabs/EnterLiveRoomPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => ExprUtility.Add((-201418147), (201418157));

		protected override float CachePanelTime => -649406715;

		public Image u_ComBgImage { get; private set; }

		public Image u_ComHeadImage { get; private set; }

		public UIStateBinder u_ComSubUIStateBinder { get; private set; }

		public Animator u_ComPanelAnimator { get; private set; }

		public UIDataValueString u_DataName { get; private set; }

		public UIEventP0 u_EventEnter { get; private set; }

		protected UIEventHandleP0 u_EventEnterHandle { get; private set; }

		public UIEventP0 u_EventSubscribe { get; private set; }

		protected UIEventHandleP0 u_EventSubscribeHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((EnterLiveRoomPanelBase)(this)).u_ComBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBgImage")));
			((EnterLiveRoomPanelBase)(this)).u_ComHeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComHeadImage")));
			((EnterLiveRoomPanelBase)(this)).u_ComSubUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSubUIStateBinder")));
			((EnterLiveRoomPanelBase)(this)).u_ComPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPanelAnimator")));
			((EnterLiveRoomPanelBase)(this)).u_DataName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataName")));
			((EnterLiveRoomPanelBase)(this)).u_EventEnter = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventEnter")));
			((EnterLiveRoomPanelBase)(this)).u_EventEnterHandle = (UIEventHandleP0)(((UIEventP0)(((EnterLiveRoomPanelBase)(this)).u_EventEnter)).Add((UIEventDelegate)(new UIEventDelegate(OnEventEnterAction))));
			((EnterLiveRoomPanelBase)(this)).u_EventSubscribe = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSubscribe")));
			((EnterLiveRoomPanelBase)(this)).u_EventSubscribeHandle = (UIEventHandleP0)(((UIEventP0)(((EnterLiveRoomPanelBase)(this)).u_EventSubscribe)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSubscribeAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((EnterLiveRoomPanelBase)(this)).u_EventEnter)).Remove((UIEventHandleP0)(((EnterLiveRoomPanelBase)(this)).u_EventEnterHandle));
			((UIEventP0)(((EnterLiveRoomPanelBase)(this)).u_EventSubscribe)).Remove((UIEventHandleP0)(((EnterLiveRoomPanelBase)(this)).u_EventSubscribeHandle));
		}

		protected virtual void OnEventEnterAction()
		{
		}

		protected virtual void OnEventSubscribeAction()
		{
		}
	}
}
