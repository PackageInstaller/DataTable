namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnResetBattleHud_View : AEvent<Evt_ResetBattleHud>
	{
		protected override void Run(Scene scene, Evt_ResetBattleHud argv)
		{
			BattleScriptComponentViewSystem.ResetBattleHud((Scene)(scene));
		}
	}
}
