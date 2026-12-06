using System.Collections.Generic;

public class SkillEmptyPerform : SkillPerformLogic
{
	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		BattlePerformData battleData = BattleDataPool.Inst.GetBattleData<BattlePerformData>();
		battleData.DataType = PerformDataType.None;
		data.AppendPerform(battleData);
		_unit.view.PlayAnim(AnimState.idle);
		return PerformData.NextPerform[0];
	}

	public override string CreatePerform(PerformData data, List<MapGridItemCtrl> targets)
	{
		BattlePerformData battleData = BattleDataPool.Inst.GetBattleData<BattlePerformData>();
		battleData.DataType = PerformDataType.None;
		data.AppendPerform(battleData);
		_unit.view.PlayAnim(AnimState.idle);
		return PerformData.NextPerform[0];
	}
}
