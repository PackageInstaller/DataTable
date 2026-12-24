namespace VGame.YIUI.Settings
{
	public abstract class SwitchBtnItemBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "SwitchBtnItem";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/SwitchBtnItem.prefab";

		public UIButton u_ComSwitchBtnItemButton { get; private set; }

		public Animator u_ComSwitchBtnItemAnimator { get; private set; }

		public UIEventP0 u_EventClickJumpReadPlotBtnAction { get; private set; }

		protected UIEventHandleP0 u_EventClickJumpReadPlotBtnActionHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((SwitchBtnItemBase)(this)).u_ComSwitchBtnItemButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComSwitchBtnItemButton")));
			((SwitchBtnItemBase)(this)).u_ComSwitchBtnItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComSwitchBtnItemAnimator")));
			((SwitchBtnItemBase)(this)).u_EventClickJumpReadPlotBtnAction = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickJumpReadPlotBtnAction")));
			((SwitchBtnItemBase)(this)).u_EventClickJumpReadPlotBtnActionHandle = (UIEventHandleP0)(((UIEventP0)(((SwitchBtnItemBase)(this)).u_EventClickJumpReadPlotBtnAction)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickJumpReadPlotBtnActionAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SwitchBtnItemBase)(this)).u_EventClickJumpReadPlotBtnAction)).Remove((UIEventHandleP0)(((SwitchBtnItemBase)(this)).u_EventClickJumpReadPlotBtnActionHandle));
		}

		protected virtual void OnEventClickJumpReadPlotBtnActionAction()
		{
		}
	}
}
