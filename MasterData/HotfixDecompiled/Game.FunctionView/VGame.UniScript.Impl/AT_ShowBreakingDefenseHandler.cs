namespace VGame.UniScript.Impl
{
	public class AT_ShowBreakingDefenseHandler : ASimpleTaskHandler<AT_ShowBreakingDefense>
	{
		protected override void OnExecute(AT_ShowBreakingDefense task)
		{
			int num = 1;
			Scene scene2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					scene2 = BattleViewActor.Scene;
					if (scene2 == null)
					{
						return;
					}
					break;
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Entity)(scene2)).ClientScene();
					Evt_ShowUIPanel<BreakingDefenseType, int, float> evt_ShowUIPanel = new Evt_ShowUIPanel<BreakingDefenseType, int, float>
					{
						PanelName = "BattleBreakingDefensePanel",
						p1 = task.breakingDefenseType,
						p2 = BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent)),
						p3 = task.MaxDuration
					};
					TraceRt.ViewEnter((107899209));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}
	}
}
