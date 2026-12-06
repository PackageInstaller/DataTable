using System.Collections.Generic;

public class SkillOnlyPerform : SkillPerformLogic
{
	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		OnlyPerformData battleData = BattleDataPool.Inst.GetBattleData<OnlyPerformData>();
		battleData.DataType = PerformDataType.Perform;
		if (targets.Count > 0)
		{
			battleData.Targets.AddRange(targets);
		}
		data.AppendPerform(battleData);
		return PerformData.NextPerform[0];
	}

	public override string CreatePerform(PerformData data, List<MapGridItemCtrl> targets)
	{
		OnlyPerformData battleData = BattleDataPool.Inst.GetBattleData<OnlyPerformData>();
		battleData.DataType = PerformDataType.Perform;
		if (targets.Count > 0)
		{
			battleData.GridTargets.AddRange(targets);
		}
		data.AppendPerform(battleData);
		return PerformData.NextPerform[0];
	}
}
