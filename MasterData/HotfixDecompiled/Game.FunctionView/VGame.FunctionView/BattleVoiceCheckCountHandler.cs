namespace VGame.FunctionView
{
	public class BattleVoiceCheckCountHandler : BattleVoiceCheckHandler
	{
		public override void HandleCheck(BattleVoiceControlComponent comp, VVoiceBattleData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					data.Count += ExprUtility.Xor((-2097817526), (-2097817525));
					if (data.Count < ((VVoiceBattle)(data.VVoiceBattle)).Count)
					{
						return;
					}
					break;
				case 0:
					((BattleVoiceCheckHandler)(nextHandler)).HandleCheck((BattleVoiceControlComponent)(comp), (VVoiceBattleData)(data));
					return;
				}
				num = 0;
			}
		}
	}
}
