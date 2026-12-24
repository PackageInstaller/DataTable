namespace VGame.YIUI.Login
{
	public abstract class PopupServerSelectViewBase : BaseView
	{
		public enum Esever_selectAll
		{
			State0_normal,
			State1_select
		}

		public enum Esever_selectDev
		{
			State0_normal,
			State1_select
		}

		public enum Esever_selectIDC
		{
			State0_normal,
			State1_select
		}

		public enum Esever_selectSelf
		{
			State0_normal,
			State1_select
		}

		public const string PkgName = "Login";

		public const string ResName = "PopupServerSelectView";

		public const string ResLoadPath = "VGameUI/Login/Prefabs/PopupServerSelectView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(1);

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public UIButton u_ComBtn_CancelButton { get; private set; }

		public UIButton u_ComBtn_totalButton { get; private set; }

		public UIButton u_ComBtn_devButton { get; private set; }

		public UIButton u_ComBtn_IDCButton { get; private set; }

		public UIButton u_ComBtn_selfButton { get; private set; }

		public Animator u_ComPopupServerSelectViewAnimator { get; private set; }

		public UIStateBinder u_ComSever_selectAll { get; private set; }

		public UIStateBinder u_ComSever_selectDev { get; private set; }

		public UIStateBinder u_ComSever_selectIDC { get; private set; }

		public UIStateBinder u_ComSever_selectSelf { get; private set; }

		public UIButton u_ComBtn_ConfirmUIButton { get; private set; }

		public UIEventP0 u_EventASelectAllServer { get; private set; }

		protected UIEventHandleP0 u_EventASelectAllServerHandle { get; private set; }

		public UIEventP0 u_EventCancel { get; private set; }

		protected UIEventHandleP0 u_EventCancelHandle { get; private set; }

		public UIEventP0 u_EventASelectDevServer { get; private set; }

		protected UIEventHandleP0 u_EventASelectDevServerHandle { get; private set; }

		public UIEventP0 u_EventASelectIDCServer { get; private set; }

		protected UIEventHandleP0 u_EventASelectIDCServerHandle { get; private set; }

		public UIEventP0 u_EventASelectSelfServer { get; private set; }

		protected UIEventHandleP0 u_EventASelectSelfServerHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((PopupServerSelectViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((PopupServerSelectViewBase)(this)).u_ComBtn_CancelButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CancelButton")));
			((PopupServerSelectViewBase)(this)).u_ComBtn_totalButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_totalButton")));
			((PopupServerSelectViewBase)(this)).u_ComBtn_devButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_devButton")));
			((PopupServerSelectViewBase)(this)).u_ComBtn_IDCButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_IDCButton")));
			((PopupServerSelectViewBase)(this)).u_ComBtn_selfButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_selfButton")));
			((PopupServerSelectViewBase)(this)).u_ComPopupServerSelectViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPopupServerSelectViewAnimator")));
			((PopupServerSelectViewBase)(this)).u_ComSever_selectAll = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSever_selectAll")));
			((PopupServerSelectViewBase)(this)).u_ComSever_selectDev = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSever_selectDev")));
			((PopupServerSelectViewBase)(this)).u_ComSever_selectIDC = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSever_selectIDC")));
			((PopupServerSelectViewBase)(this)).u_ComSever_selectSelf = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSever_selectSelf")));
			((PopupServerSelectViewBase)(this)).u_ComBtn_ConfirmUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ConfirmUIButton")));
			((PopupServerSelectViewBase)(this)).u_EventASelectAllServer = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventASelectAllServer")));
			((PopupServerSelectViewBase)(this)).u_EventASelectAllServerHandle = (UIEventHandleP0)(((UIEventP0)(((PopupServerSelectViewBase)(this)).u_EventASelectAllServer)).Add((UIEventDelegate)(new UIEventDelegate(OnEventASelectAllServerAction))));
			((PopupServerSelectViewBase)(this)).u_EventCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCancel")));
			((PopupServerSelectViewBase)(this)).u_EventCancelHandle = (UIEventHandleP0)(((UIEventP0)(((PopupServerSelectViewBase)(this)).u_EventCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCancelAction))));
			((PopupServerSelectViewBase)(this)).u_EventASelectDevServer = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventASelectDevServer")));
			((PopupServerSelectViewBase)(this)).u_EventASelectDevServerHandle = (UIEventHandleP0)(((UIEventP0)(((PopupServerSelectViewBase)(this)).u_EventASelectDevServer)).Add((UIEventDelegate)(new UIEventDelegate(OnEventASelectDevServerAction))));
			((PopupServerSelectViewBase)(this)).u_EventASelectIDCServer = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventASelectIDCServer")));
			((PopupServerSelectViewBase)(this)).u_EventASelectIDCServerHandle = (UIEventHandleP0)(((UIEventP0)(((PopupServerSelectViewBase)(this)).u_EventASelectIDCServer)).Add((UIEventDelegate)(new UIEventDelegate(OnEventASelectIDCServerAction))));
			((PopupServerSelectViewBase)(this)).u_EventASelectSelfServer = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventASelectSelfServer")));
			((PopupServerSelectViewBase)(this)).u_EventASelectSelfServerHandle = (UIEventHandleP0)(((UIEventP0)(((PopupServerSelectViewBase)(this)).u_EventASelectSelfServer)).Add((UIEventDelegate)(new UIEventDelegate(OnEventASelectSelfServerAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PopupServerSelectViewBase)(this)).u_EventASelectAllServer)).Remove((UIEventHandleP0)(((PopupServerSelectViewBase)(this)).u_EventASelectAllServerHandle));
			((UIEventP0)(((PopupServerSelectViewBase)(this)).u_EventCancel)).Remove((UIEventHandleP0)(((PopupServerSelectViewBase)(this)).u_EventCancelHandle));
			((UIEventP0)(((PopupServerSelectViewBase)(this)).u_EventASelectDevServer)).Remove((UIEventHandleP0)(((PopupServerSelectViewBase)(this)).u_EventASelectDevServerHandle));
			((UIEventP0)(((PopupServerSelectViewBase)(this)).u_EventASelectIDCServer)).Remove((UIEventHandleP0)(((PopupServerSelectViewBase)(this)).u_EventASelectIDCServerHandle));
			((UIEventP0)(((PopupServerSelectViewBase)(this)).u_EventASelectSelfServer)).Remove((UIEventHandleP0)(((PopupServerSelectViewBase)(this)).u_EventASelectSelfServerHandle));
		}

		protected virtual void OnEventASelectAllServerAction()
		{
		}

		protected virtual void OnEventCancelAction()
		{
		}

		protected virtual void OnEventASelectDevServerAction()
		{
		}

		protected virtual void OnEventASelectIDCServerAction()
		{
		}

		protected virtual void OnEventASelectSelfServerAction()
		{
		}

		protected virtual void ApplyStatesever_selectAll(Esever_selectAll stateEnum)
		{
			((UIStateBinder)(((PopupServerSelectViewBase)(this)).u_ComSever_selectAll)).ApplyState(((int)stateEnum));
		}

		protected virtual void ApplyStatesever_selectDev(Esever_selectDev stateEnum)
		{
			((UIStateBinder)(((PopupServerSelectViewBase)(this)).u_ComSever_selectDev)).ApplyState(((int)stateEnum));
		}

		protected virtual void ApplyStatesever_selectIDC(Esever_selectIDC stateEnum)
		{
			((UIStateBinder)(((PopupServerSelectViewBase)(this)).u_ComSever_selectIDC)).ApplyState(((int)stateEnum));
		}

		protected virtual void ApplyStatesever_selectSelf(Esever_selectSelf stateEnum)
		{
			((UIStateBinder)(((PopupServerSelectViewBase)(this)).u_ComSever_selectSelf)).ApplyState(((int)stateEnum));
		}
	}
}
