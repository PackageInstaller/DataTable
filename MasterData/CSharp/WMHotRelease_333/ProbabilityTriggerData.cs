public class ProbabilityTriggerData : BattlePerformData
{
	private float _randomNum;

	public static ProbabilityTriggerData CreateAndExcute(PerformData performData)
	{
		ProbabilityTriggerData battleData = BattleDataPool.Inst.GetBattleData<ProbabilityTriggerData>();
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		return battleData;
	}

	public bool GetIsTriggerByProbability(float probability)
	{
		return _randomNum * 100f <= probability;
	}

	public int GetRandomInt(int min, int exclusiveMax)
	{
		int num = exclusiveMax - min;
		double num2 = 1f / (float)num;
		int result = exclusiveMax - 1;
		for (int i = 0; i < num; i++)
		{
			double num3 = (double)i * num2;
			double num4 = (double)(i + 1) * num2;
			if ((double)_randomNum >= num3 && (double)_randomNum < num4)
			{
				result = min + i;
				break;
			}
		}
		return result;
	}

	public override void PreExcute()
	{
		_randomNum = BattleProbabilityNumManager.Inst.GetNum();
	}

	public override void Undo()
	{
		BattleProbabilityNumManager.Inst.RevertStack(_randomNum);
	}

	public override void Clear()
	{
		base.Clear();
		_randomNum = 0f;
	}
}
