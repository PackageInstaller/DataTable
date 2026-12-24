namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnBattleMidfield_View : AEvent<Evt_BattleMidfield>
	{
		protected override void Run(Scene scene, Evt_BattleMidfield argv)
		{
			int num = 3;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					TraceRt.ViewEnter((ExprUtility.Multiply((277262179), (456689984))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 4;
					break;
				}
				default:
					if (BattleAPI.IsInSimulate((Scene)(scene)))
					{
						return;
					}
					num = 1;
					break;
				case 0:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene3 = ((Entity)(scene)).ClientScene();
					Evt_BattleAudio evt_BattleAudio2 = new Evt_BattleAudio
					{
						dungeonID = ((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId,
						stageType = (CommonState)18,
						signalState = (SignalStateType)(0)
					};
					TraceRt.ViewEnter((301221141));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene3), (evt_BattleAudio2));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					num = ((!argv.bStart) ? 2 : 0);
					break;
				case 2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = ((Entity)(scene)).ClientScene();
					Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
					{
						dungeonID = ((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId,
						stageType = (CommonState)18,
						signalState = (SignalStateType)(1)
					};
					TraceRt.ViewEnter((178481733));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_BattleAudio));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
