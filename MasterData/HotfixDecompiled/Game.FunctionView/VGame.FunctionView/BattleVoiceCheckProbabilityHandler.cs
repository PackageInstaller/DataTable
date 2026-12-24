namespace VGame.FunctionView
{
	public class BattleVoiceCheckProbabilityHandler : BattleVoiceCheckHandler
	{
		public override void HandleCheck(BattleVoiceControlComponent self, VVoiceBattleData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((BattleVoiceCheckProbabilityHandler)(this)).HandleProbabilityRevise((VVoiceBattleData)(data));
					return;
				default:
				{
					int num2 = UnityEngine.Random.Range((0), (100));
					num = ((ExprUtility.Add((((VVoiceBattle)(data.VVoiceBattle)).Probability), (data.CurProbabilityRevise)) < num2) ? 2 : 1);
					break;
				}
				case 1:
					((BattleVoiceCheckHandler)(nextHandler)).HandleCheck((BattleVoiceControlComponent)(self), (VVoiceBattleData)(data));
					return;
				}
			}
		}

		public void HandleProbabilityRevise(VVoiceBattleData data)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					data.CurProbabilityRevise += ((VVoiceBattle)(data.VVoiceBattle)).ProbabilityRevise;
					num2 = ExprUtility.Add((((VVoiceBattle)(data.VVoiceBattle)).Probability), (((VVoiceBattle)(data.VVoiceBattle)).ProbabilityRevise));
					if (num2 > 100)
					{
						break;
					}
					return;
				case 1:
					((VVoiceBattle)(data.VVoiceBattle)).ProbabilityRevise = (ExprUtility.Subtract((num2), (((VVoiceBattle)(data.VVoiceBattle)).Probability)));
					return;
				}
				num = 1;
			}
		}
	}
}
