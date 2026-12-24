namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class Evt_OnBattleSettle_View : AEvent<Evt_OnBattleSettle>
	{
		protected override void Run(Scene scene, Evt_OnBattleSettle argv)
		{
			int num = 1;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!argv.bBrutal) ? 0 : 3);
					break;
				case 3:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene3 = ((Entity)(scene)).ClientScene();
					Evt_BattleAudio evt_BattleAudio2 = new Evt_BattleAudio
					{
						dungeonID = ((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId,
						stageType = (CommonState)(21),
						signalState = (SignalStateType)(0)
					};
					TraceRt.ViewEnter((0x13734EC3 ^ 26510307));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene3), (evt_BattleAudio2));
					TraceRt.ViewExit();
					return;
				}
				default:
				{
					TraceRt.ViewEnter((493104717));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 2;
					break;
				}
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = ((Entity)(scene)).ClientScene();
					Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
					{
						dungeonID = ((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId,
						stageType = (CommonState)(22),
						signalState = (SignalStateType)(0)
					};
					TraceRt.ViewEnter((86603722));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_BattleAudio));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
