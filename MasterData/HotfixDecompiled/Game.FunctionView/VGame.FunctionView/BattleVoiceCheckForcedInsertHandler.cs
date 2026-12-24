namespace VGame.FunctionView
{
	public class BattleVoiceCheckForcedInsertHandler : BattleVoiceCheckHandler
	{
		public override void HandleCheck(BattleVoiceControlComponent self, VVoiceBattleData data)
		{
						goto __obf_state_95_default;
			__obf_state_95_default:
				if (((VVoiceBattle)(data.VVoiceBattle)).ForcedInsert == (1))
				{
					goto __obf_state_95_0;
				}
				goto IL_0049;
			__obf_state_95_0:
				((VGameAudioManager)(VGameAudioManager.Instance)).Stop((SoundType)(2));
				goto IL_0049;
			__obf_state_95_2:
				{
					((BattleVoiceControlComponent)(self)).AddVoiceToQueue((VVoiceBattleData)(data));
					return;
				}
			IL_0049:
				goto __obf_state_95_2;


		}
	}
}
