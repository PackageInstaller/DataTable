namespace VGame.UniScript.Impl
{
	public class AT_BattleSettlePerformanceStartHandler : ASimpleTaskHandler<AT_BattleSettlePerformanceStart>
	{
		protected override void OnExecute(AT_BattleSettlePerformanceStart task)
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
					Evt_OnBattleSettle evt_OnBattleSettle = new Evt_OnBattleSettle
					{
						bBrutal = task.bBrutal
					};
					TraceRt.ViewEnter((472601426));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_OnBattleSettle));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}
	}
}
