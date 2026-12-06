using System.Collections.Generic;

public class Skill20130 : ActiveSkillCtrl
{
	private int _skillId;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_skillId = int.Parse(skill.skBase.SkillParameterValue[0]);
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GridVector pos = _unit.model.pos;
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(pos, targets.get_Item(0).gridPos);
		battleData.PreExcute();
		data.AppendPerform(battleData);
		CameraFollowData battleData2 = BattleDataPool.Inst.GetBattleData<CameraFollowData>();
		battleData2.Target = _unit;
		data.AppendPerform(battleData2);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		ChangeActiveSkillData.RawChangeActiveSkillData(data, _unit, _unit.model.CommandSkill.ID, _skillId, refreshSkilCD: false, SkillMode.Command);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
