namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class CatchUpFramesEndEvent : AEvent<Evt_SimulateEnd>
	{
		protected override void Run(Scene scene, Evt_SimulateEnd evt)
		{
			BattleWorldSnapshot battleWorldSnapshot2 = default;
						goto __obf_state_100_default;
			__obf_state_100_2:
				if (((BattleWorldSnapshot)(battleWorldSnapshot2)).CurRound > (1))
				{
					goto __obf_state_100_0;
				}
				goto IL_0060;
			__obf_state_100_0:
				BattleScriptComponentViewSystem.PlayRoundBgm((Scene)(scene), (((BattleWorldSnapshot)(battleWorldSnapshot2)).CurRound));
				goto IL_0060;
			__obf_state_100_default:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					TraceRt.ViewEnter((382229315));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
					TraceRt.ViewExit();
					TraceRt.ViewEnter((274340207));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null)
					{
						goto __obf_state_100_2;
					}
					goto IL_0060;
				}
			__obf_state_100_3:
				{
					_ = evt.dungeonRecord;
					return;
				}
			IL_0060:
				goto __obf_state_100_3;


		}
	}
}
