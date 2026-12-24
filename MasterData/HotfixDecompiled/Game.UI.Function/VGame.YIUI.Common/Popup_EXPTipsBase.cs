namespace VGame.YIUI.Common
{
	public abstract class Popup_EXPTipsBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Popup_EXPTips";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/PopUp/Popup_EXPTips.prefab";

		public Pnl_EXPTips u_UIPnl_EXPTips { get; private set; }

		public UIEventP0 u_EventHide { get; private set; }

		protected UIEventHandleP0 u_EventHideHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Popup_EXPTipsBase)(this)).u_EventHide = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventHide")));
			((Popup_EXPTipsBase)(this)).u_EventHideHandle = (UIEventHandleP0)(((UIEventP0)(((Popup_EXPTipsBase)(this)).u_EventHide)).Add((UIEventDelegate)(new UIEventDelegate(OnEventHideAction))));
			((Popup_EXPTipsBase)(this)).u_UIPnl_EXPTips = (Pnl_EXPTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Pnl_EXPTips>((string)("Pnl_EXPTips")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Popup_EXPTipsBase)(this)).u_EventHide)).Remove((UIEventHandleP0)(((Popup_EXPTipsBase)(this)).u_EventHideHandle));
		}

		protected virtual void OnEventHideAction()
		{
		}
	}
}
