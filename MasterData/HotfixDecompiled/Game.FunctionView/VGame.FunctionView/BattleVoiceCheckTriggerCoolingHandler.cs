namespace VGame.FunctionView
{
	public class BattleVoiceCheckTriggerCoolingHandler : BattleVoiceCheckHandler
	{
		public override void HandleCheck(BattleVoiceControlComponent self, VVoiceBattleData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (TimeHelper.ServerNow() < data.CanAddQueTime)
					{
						return;
					}
					break;
				case 0:
					((BattleVoiceCheckHandler)(nextHandler)).HandleCheck((BattleVoiceControlComponent)(self), (VVoiceBattleData)(data));
					return;
				}
				num = 0;
			}
		}
	}
}
