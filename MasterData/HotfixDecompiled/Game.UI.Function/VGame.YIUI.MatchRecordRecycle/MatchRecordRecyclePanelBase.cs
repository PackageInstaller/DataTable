namespace VGame.YIUI.MatchRecordRecycle
{
	public abstract class MatchRecordRecyclePanelBase : BasePanel
	{
		public const string PkgName = "MatchRecordRecycle";

		public const string ResName = "MatchRecordRecyclePanel";

		public const string ResLoadPath = "VGameUI/MatchRecordRecycle/Prefabs/MatchRecordRecyclePanel.prefab";

		public static string DropDetailItemPath = "VGameUI/MatchRecord/Prefabs/DependentRes/DropDetailItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public PopUpTipsItem u_UIPopUpTipsItem { get; private set; }

		public UIEventP0 u_EventClickCancel { get; private set; }

		protected UIEventHandleP0 u_EventClickCancelHandle { get; private set; }

		public UIEventP0 u_EventClickConfirm { get; private set; }

		protected UIEventHandleP0 u_EventClickConfirmHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(DropDetailItemPath);
		}

		protected sealed override void UIBind()
		{
			((MatchRecordRecyclePanelBase)(this)).u_EventClickCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCancel")));
			((MatchRecordRecyclePanelBase)(this)).u_EventClickCancelHandle = (UIEventHandleP0)(((UIEventP0)(((MatchRecordRecyclePanelBase)(this)).u_EventClickCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCancelAction))));
			((MatchRecordRecyclePanelBase)(this)).u_EventClickConfirm = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickConfirm")));
			((MatchRecordRecyclePanelBase)(this)).u_EventClickConfirmHandle = (UIEventHandleP0)(((UIEventP0)(((MatchRecordRecyclePanelBase)(this)).u_EventClickConfirm)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickConfirmAction))));
			((MatchRecordRecyclePanelBase)(this)).u_UIPopUpTipsItem = (PopUpTipsItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PopUpTipsItem>((string)("PopUpTipsItem")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MatchRecordRecyclePanelBase)(this)).u_EventClickCancel)).Remove((UIEventHandleP0)(((MatchRecordRecyclePanelBase)(this)).u_EventClickCancelHandle));
			((UIEventP0)(((MatchRecordRecyclePanelBase)(this)).u_EventClickConfirm)).Remove((UIEventHandleP0)(((MatchRecordRecyclePanelBase)(this)).u_EventClickConfirmHandle));
		}

		protected virtual void OnEventClickCancelAction()
		{
		}

		protected virtual void OnEventClickConfirmAction()
		{
		}
	}
}
