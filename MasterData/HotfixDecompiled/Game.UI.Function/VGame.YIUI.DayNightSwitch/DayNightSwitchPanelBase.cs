namespace VGame.YIUI.DayNightSwitch
{
	public abstract class DayNightSwitchPanelBase : BasePanel
	{
		public enum EWeather
		{
			Sun,
			Rian,
			Night
		}

		public const string PkgName = "DayNightSwitch";

		public const string ResName = "DayNightSwitchPanel";

		public const string ResLoadPath = "VGameUI/DayNightSwitch/Prefabs/DayNightSwitchPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIStateBinder u_ComWeather { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((DayNightSwitchPanelBase)(this)).u_ComWeather = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComWeather")));
			((DayNightSwitchPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((DayNightSwitchPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((DayNightSwitchPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((DayNightSwitchPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DayNightSwitchPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((DayNightSwitchPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}

		public virtual void ApplyStateWeather(EWeather stateEnum)
		{
			((UIStateBinder)(((DayNightSwitchPanelBase)(this)).u_ComWeather)).ApplyState(((int)stateEnum));
		}
	}
}
