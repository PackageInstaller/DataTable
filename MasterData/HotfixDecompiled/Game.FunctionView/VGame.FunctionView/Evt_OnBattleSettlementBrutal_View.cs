namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class Evt_OnBattleSettlementBrutal_View : AEvent<Evt_OnBattleSettlementBrutal>
	{
		protected override void Run(Scene scene, Evt_OnBattleSettlementBrutal argv)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (argv.Stage == (1))
					{
						break;
					}
					return;
				case 1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = ((Entity)(scene)).ClientScene();
					Evt_ShowUIPanel<float> evt_ShowUIPanel = new Evt_ShowUIPanel<float>
					{
						PanelName = "BattleAgainstEndingPanel",
						p1 = argv.Duration
					};
					TraceRt.ViewEnter((492112171));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}
	}
}
