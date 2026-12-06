using System.Collections.Generic;

public class SkillRepair : SkillPerformLogic
{
	private int _forcePercent = 100;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: true);
		data.AppendPerform(battleData);
		RepairCheck.GetRepairData(data, _unit, targets.get_Item(0), DamageType.NormalRecover, _forcePercent, RepairCalc.MaxHp);
		return PerformData.NextPerform[0];
	}
}
