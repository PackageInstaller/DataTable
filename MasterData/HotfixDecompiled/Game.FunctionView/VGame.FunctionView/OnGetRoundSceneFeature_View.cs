namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnGetRoundSceneFeature_View : AEvent<Evt_OnGetRoundSceneFeature>
	{
		protected override void Run(Scene scene, Evt_OnGetRoundSceneFeature argv)
		{
			BattleWorldSnapshot battleWorldSnapshot = default;
						goto __obf_state_76_default;
			__obf_state_76_2:
				if (argv.TeamId != 0)
				{
					goto __obf_state_76_3;
				}
				goto IL_010b;
			__obf_state_76_0:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene3 = ((Entity)(scene)).ClientScene();
					Evt_BattleAudio evt_BattleAudio2 = new Evt_BattleAudio
					{
						dungeonID = ((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId,
						stageType = (CommonState)ExprUtility.Add((-603827156), (603827175)),
						signalState = (SignalStateType)ExprUtility.Multiply((-1691519837), (0))
					};
					TraceRt.ViewEnter((428200845));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene3), (evt_BattleAudio2));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_76_default:
				if (!BattleAPI.IsInSimulate((Scene)(scene)))
				{
					goto __obf_state_76_1;
				}
				return;
			__obf_state_76_1:
				{
					TraceRt.ViewEnter((ExprUtility.Multiply((-1180919621), (872236584))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					goto __obf_state_76_2;
				}
			__obf_state_76_3:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == argv.TeamId)
				{
					goto __obf_state_76_0;
				}
				goto IL_010b;
			__obf_state_76_5:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = ((Entity)(scene)).ClientScene();
					Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
					{
						dungeonID = ((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId,
						stageType = (CommonState)(20),
						signalState = (SignalStateType)(0)
					};
					TraceRt.ViewEnter((197922723));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_BattleAudio));
					TraceRt.ViewExit();
					return;
				}
			IL_010b:
				goto __obf_state_76_5;


		}
	}
}
