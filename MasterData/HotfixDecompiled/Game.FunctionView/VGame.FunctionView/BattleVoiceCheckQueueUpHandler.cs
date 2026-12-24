namespace VGame.FunctionView
{
	public class BattleVoiceCheckQueueUpHandler : BattleVoiceCheckHandler
	{
		public override void HandleCheck(BattleVoiceControlComponent self, VVoiceBattleData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattleVoiceControlComponent)(self)).CheckQueueUp0Condition((VVoiceBattleData)(data)))
					{
						return;
					}
					break;
				case 1:
					((BattleVoiceCheckHandler)(nextHandler)).HandleCheck((BattleVoiceControlComponent)(self), (VVoiceBattleData)(data));
					return;
				}
				num = 1;
			}
		}
	}
}
