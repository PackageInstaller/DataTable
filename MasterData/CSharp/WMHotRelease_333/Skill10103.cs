using System.Collections.Generic;

public class Skill10103 : ActiveSkillCtrl
{
	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam)
	{
		MapGridItemCtrl mapGridItemCtrl = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		List<GridVector> list = new List<GridVector>();
		list.Add(mapGridItemCtrl.gridPos);
		List<GridVector> grids = list;
		GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData.TimelineEvent = "bombInGridsCenter";
		battleData.CreateRandomBomb(_unit, grids, string.Empty);
		data.AppendPerform(battleData);
		RawAddBuffCommand.CreateAndExcute(data, _unit, mapGridItemCtrl, SkillInfo.skBase.BuffData.get_Item(0));
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	protected override void CheckAddGridBuff(PerformData data, List<MapGridItemCtrl> targets)
	{
	}
}
