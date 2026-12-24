namespace VGame.YIUI.MyIdolFollow
{
	public abstract class MyIdolFollowPanelBase : BasePanel
	{
		public const string PkgName = "MyIdolFollow";

		public const string ResName = "MyIdolFollowPanel";

		public const string ResLoadPath = "VGameUI/MyIdolFollow/Prefabs/MyIdolFollowPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Xor((-2097817526), (-2097817525));

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComMyIdolFollowPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public CanvasRenderer u_ComFollowMyIdolTitleCanvasRenderer { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public MyIdolFollowItem u_UIMyIdolFollowItem { get; private set; }

		public MyIdolFollowItem u_UIMyIdolFollowItem_1 { get; private set; }

		public MyIdolFollowItem u_UIMyIdolFollowItem_2 { get; private set; }

		public MyIdolFollowItem u_UIMyIdolFollowItem_3 { get; private set; }

		public Btn_Common_Mid u_UICancelBtn { get; private set; }

		public Btn_Common_Mid u_UIConfirmBtn { get; private set; }

		public List<MyIdolFollowItem> MyIdolFollowItemList { get; private set; }

		public List<Btn_Common_Mid> Btn_Common_MidList { get; private set; }

		public UIEventP0 u_EventClickCancel { get; private set; }

		protected UIEventHandleP0 u_EventClickCancelHandle { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((MyIdolFollowPanelBase)(this)).u_ComMyIdolFollowPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMyIdolFollowPanelUIAnimationAdapter")));
			((MyIdolFollowPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((MyIdolFollowPanelBase)(this)).u_ComUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((MyIdolFollowPanelBase)(this)).u_ComFollowMyIdolTitleCanvasRenderer = (CanvasRenderer)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasRenderer>((string)("u_ComFollowMyIdolTitleCanvasRenderer")));
			((MyIdolFollowPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((MyIdolFollowPanelBase)(this)).u_EventClickCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCancel")));
			((MyIdolFollowPanelBase)(this)).u_EventClickCancelHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolFollowPanelBase)(this)).u_EventClickCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCancelAction))));
			((MyIdolFollowPanelBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((MyIdolFollowPanelBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolFollowPanelBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
			((MyIdolFollowPanelBase)(this)).u_UIMyIdolFollowItem = (MyIdolFollowItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolFollowItem>((string)("MyIdolFollowItem")));
			((MyIdolFollowPanelBase)(this)).u_UIMyIdolFollowItem_1 = (MyIdolFollowItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolFollowItem>((string)("MyIdolFollowItem_1")));
			((MyIdolFollowPanelBase)(this)).u_UIMyIdolFollowItem_2 = (MyIdolFollowItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolFollowItem>((string)("MyIdolFollowItem_2")));
			((MyIdolFollowPanelBase)(this)).u_UIMyIdolFollowItem_3 = (MyIdolFollowItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolFollowItem>((string)("MyIdolFollowItem_3")));
			((MyIdolFollowPanelBase)(this)).u_UICancelBtn = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("cancelBtn")));
			((MyIdolFollowPanelBase)(this)).u_UIConfirmBtn = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("confirmBtn")));
			((MyIdolFollowPanelBase)(this)).MyIdolFollowItemList = (List<MyIdolFollowItem>)(new List<MyIdolFollowItem>(4)
			{
				((MyIdolFollowPanelBase)(this)).u_UIMyIdolFollowItem,
				((MyIdolFollowPanelBase)(this)).u_UIMyIdolFollowItem_1,
				((MyIdolFollowPanelBase)(this)).u_UIMyIdolFollowItem_2,
				((MyIdolFollowPanelBase)(this)).u_UIMyIdolFollowItem_3
			});
			((MyIdolFollowPanelBase)(this)).Btn_Common_MidList = (List<Btn_Common_Mid>)(new List<Btn_Common_Mid>(2)
			{
				((MyIdolFollowPanelBase)(this)).u_UICancelBtn,
				((MyIdolFollowPanelBase)(this)).u_UIConfirmBtn
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyIdolFollowPanelBase)(this)).u_EventClickCancel)).Remove((UIEventHandleP0)(((MyIdolFollowPanelBase)(this)).u_EventClickCancelHandle));
			((UIEventP0)(((MyIdolFollowPanelBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((MyIdolFollowPanelBase)(this)).u_EventClickCloseHandle));
		}

		protected virtual void OnEventClickCancelAction()
		{
		}

		protected virtual void OnEventClickCloseAction()
		{
		}
	}
}
