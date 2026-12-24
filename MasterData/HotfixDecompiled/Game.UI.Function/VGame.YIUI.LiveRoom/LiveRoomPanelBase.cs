namespace VGame.YIUI.LiveRoom
{
	public abstract class LiveRoomPanelBase : BasePanel
	{
		public const string PkgName = "LiveRoom";

		public const string ResName = "LiveRoomPanel";

		public const string ResLoadPath = "VGameUI/LiveRoom/Prefabs/LiveRoomPanel.prefab";

		public static string HeadItem = "VGameUI/LiveRoom/Prefabs/DependentRes/HeadItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public DragCallback u_ComPanelDragCallback { get; private set; }

		public Image u_ComMainHeadImage { get; private set; }

		public TextMeshProUGUI u_ComNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComSeenTextMeshProUGUI { get; private set; }

		public Image u_ComHead0Image { get; private set; }

		public Image u_ComHead1Image { get; private set; }

		public Image u_ComHead2Image { get; private set; }

		public Image u_ComHead3Image { get; private set; }

		public TextMeshProUGUI u_ComCaptainTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComSubUIStateBinder { get; private set; }

		public WwiseCriManaMovieController u_ComVideoWwiseCriManaMovieController { get; private set; }

		public Image u_ComBlockerImage { get; private set; }

		public AspectRatioFitter u_ComVideoAspectRatioFitter { get; private set; }

		public UIEventP0 u_EventSub { get; private set; }

		protected UIEventHandleP0 u_EventSubHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(HeadItem);
		}

		protected sealed override void UIBind()
		{
			((LiveRoomPanelBase)(this)).u_ComPanelDragCallback = (DragCallback)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragCallback>((string)("u_ComPanelDragCallback")));
			((LiveRoomPanelBase)(this)).u_ComMainHeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComMainHeadImage")));
			((LiveRoomPanelBase)(this)).u_ComNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextMeshProUGUI")));
			((LiveRoomPanelBase)(this)).u_ComSeenTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSeenTextMeshProUGUI")));
			((LiveRoomPanelBase)(this)).u_ComHead0Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComHead0Image")));
			((LiveRoomPanelBase)(this)).u_ComHead1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComHead1Image")));
			((LiveRoomPanelBase)(this)).u_ComHead2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComHead2Image")));
			((LiveRoomPanelBase)(this)).u_ComHead3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComHead3Image")));
			((LiveRoomPanelBase)(this)).u_ComCaptainTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCaptainTextMeshProUGUI")));
			((LiveRoomPanelBase)(this)).u_ComSubUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSubUIStateBinder")));
			((LiveRoomPanelBase)(this)).u_ComVideoWwiseCriManaMovieController = (WwiseCriManaMovieController)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<WwiseCriManaMovieController>((string)("u_ComVideoWwiseCriManaMovieController")));
			((LiveRoomPanelBase)(this)).u_ComBlockerImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBlockerImage")));
			((LiveRoomPanelBase)(this)).u_ComVideoAspectRatioFitter = (AspectRatioFitter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<AspectRatioFitter>((string)("u_ComVideoAspectRatioFitter")));
			((LiveRoomPanelBase)(this)).u_EventSub = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSub")));
			((LiveRoomPanelBase)(this)).u_EventSubHandle = (UIEventHandleP0)(((UIEventP0)(((LiveRoomPanelBase)(this)).u_EventSub)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSubAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((LiveRoomPanelBase)(this)).u_EventSub)).Remove((UIEventHandleP0)(((LiveRoomPanelBase)(this)).u_EventSubHandle));
		}

		protected virtual void OnEventSubAction()
		{
		}
	}
}
