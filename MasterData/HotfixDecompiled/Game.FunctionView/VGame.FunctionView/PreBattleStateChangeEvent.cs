namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class PreBattleStateChangeEvent : AEvent<Evt_PreBattleUIStateChange>
	{
		protected override void Run(Scene scene, Evt_PreBattleUIStateChange argv)
		{
			((PreBattleViewComponent)(((Entity)(scene)).GetComponent<PreBattleViewComponent>())).SetState((EPreBattleState)((int)argv.state));
		}
	}
}
