namespace VGame.UniScript.Impl
{
	public class AT_ShowPostProcessHandler : ASimpleTaskHandler<AT_ShowPostProcess>
	{
		protected override void OnExecute(AT_ShowPostProcess task)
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
					Scene scene = scene2;
					Evt_ShowPostProcess evt_ShowPostProcess = new Evt_ShowPostProcess
					{
						Duration = task.Duration,
						PathType = task.PathType,
						Path = task.CustomPath,
						Params = task.Params
					};
					TraceRt.ViewEnter((ExprUtility.Add((-161513251), (407558317))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowPostProcess));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}
	}
}
