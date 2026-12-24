namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnStartBattleOpRunStart_View : AEvent<Evt_BattleOpRunStart>
	{
		protected override void Run(Scene scene, Evt_BattleOpRunStart argv)
		{
			BattleWorldSnapshot battleWorldSnapshot2 = default;
						goto __obf_state_74_default;
			__obf_state_74_5:
				if (((Entity)(scene)).GetComponent<BattleScriptViewComponent>() == null)
				{
					return;
				}
				goto __obf_state_74_1;
			__obf_state_74_4:
				if (((BattleWorldSnapshot)(battleWorldSnapshot2)).PreBattleType == (EPreBattleType)3)
				{
					goto __obf_state_74_2;
				}
				goto IL_0029;
			__obf_state_74_3:
				TraceRt.ViewEnter((154426719));
				BattleAPI.CompleteShowcaseOpening((Scene)(scene));
				TraceRt.ViewExit();
				return;
			__obf_state_74_2:
				if (((BattleWorldSnapshot)(battleWorldSnapshot2)).SkipOpening)
				{
					goto __obf_state_74_3;
				}
				goto IL_0029;
			__obf_state_74_default:
				{
					TraceRt.ViewEnter((467339305));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null)
					{
						goto __obf_state_74_4;
					}
					goto IL_0029;
				}
			__obf_state_74_1:
				{
					BattleScriptComponentViewSystem.StartBattleOpRunStart_View((Scene)(scene));
					return;
				}
			IL_0029:
				goto __obf_state_74_5;


		}
	}
}
