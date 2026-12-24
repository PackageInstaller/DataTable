namespace VGame.YIUI.DayNightLoading
{
	public abstract class DayNightLoadingPanelBase : BasePanel
	{
		public enum EWeather
		{
			SunDay,
			RainDay
		}

		public const string PkgName = "DayNightLoading";

		public const string ResName = "DayNightLoadingPanel";

		public const string ResLoadPath = "VGameUI/DayNightLoading/Prefabs/DayNightLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIStateBinder u_ComWeather { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((DayNightLoadingPanelBase)(this)).u_ComWeather = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComWeather")));
			((DayNightLoadingPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((DayNightLoadingPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((DayNightLoadingPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((DayNightLoadingPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DayNightLoadingPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((DayNightLoadingPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}

		public virtual void ApplyStateWeather(EWeather stateEnum)
		{
			((UIStateBinder)(((DayNightLoadingPanelBase)(this)).u_ComWeather)).ApplyState(((int)stateEnum));
		}
	}
}
