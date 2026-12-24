namespace VGame.UniScript.Impl
{
	public class AT_CloseBreakingDefenseHandler : ASimpleTaskHandler<AT_CloseBreakingDefense>
	{
		protected override void OnExecute(AT_CloseBreakingDefense task)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene = ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).ClientScene();
			Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
			{
				PanelName = "BattleBreakingDefensePanel"
			};
			TraceRt.ViewEnter((283001200));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CloseUIPanel));
			TraceRt.ViewExit();
		}
	}
}
