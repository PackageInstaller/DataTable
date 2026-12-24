namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnStartBattleBGM_View : AEvent<Evt_PlayStartBattleBGM>
	{
		protected override void Run(Scene scene, Evt_PlayStartBattleBGM argv)
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_75_default;
			__obf_state_75_1:
				{
					TraceRt.ViewEnter((300544184));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_75_0;
					}
					return;
				}
			__obf_state_75_default:
				if (!BattleAPI.IsInSimulate((Scene)(scene)))
				{
					goto __obf_state_75_1;
				}
				return;
			__obf_state_75_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = ((Entity)(scene)).ClientScene();
					Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
					{
						dungeonID = ((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId,
						stageType = (CommonState)17,
						signalState = (SignalStateType)ExprUtility.Multiply((-1691519837), (0))
					};
					TraceRt.ViewEnter((389723149));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_BattleAudio));
					TraceRt.ViewExit();
					return;
				}


		}
	}
}
