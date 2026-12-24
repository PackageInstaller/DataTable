namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnShowBattleHud_View : AEvent<Evt_ShowBattleHud>
	{
		protected override void Run(Scene scene, Evt_ShowBattleHud argv)
		{
			((ETTask)(BattleScriptComponentViewSystem.ShowBattleUIPanel((Scene)(((Entity)(scene)).ClientScene())))).Coroutine();
		}
	}
}
