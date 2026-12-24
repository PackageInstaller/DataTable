namespace VGame.UniScript.Impl
{
	public class AT_CloseBattleAgainstOpeningHandler : ASimpleTaskHandler<AT_CloseBattleAgainstOpening>
	{
		protected override void OnExecute(AT_CloseBattleAgainstOpening task)
		{
			((BattleViewWorldComponent)(UnitViewRegistry.Current)).OpeningAgainstStage = (default);
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene = ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).ClientScene();
			TraceRt.ViewEnter((458791653));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
			TraceRt.ViewExit();
		}
	}
}
