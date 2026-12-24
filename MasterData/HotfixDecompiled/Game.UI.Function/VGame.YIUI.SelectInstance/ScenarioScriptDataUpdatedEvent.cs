namespace VGame.YIUI.SelectInstance
{
	[Event(SceneType.Client)]
	public class ScenarioScriptDataUpdatedEvent : AEvent<Evt_ScenarioScriptDataUpdated>
	{
		protected override void Run(Scene scene, Evt_ScenarioScriptDataUpdated evt)
		{
			CommissionGuideUtil.RefreshCommissionUnlockRedDot();
		}
	}
}
