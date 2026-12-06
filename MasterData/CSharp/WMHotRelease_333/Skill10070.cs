using System.Collections.Generic;

public class Skill10070 : ActiveSkillCtrl
{
	private int _statusId = 190;

	private int _moveValue = 2;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		_statusId = int.Parse(skill.skBase.SkillParameter[2]);
		_moveValue = int.Parse(skill.skBase.SkillParameter[3]);
		base.Init(skill, unit);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		if (_unit.BuffContainer.CheckHadBuff(_statusId))
		{
			ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
			extraMoveEventParam.SkillId = SkillInfo.ID;
			extraMoveEventParam.Attacker = _unit;
			extraMoveEventParam.MoveValue = _moveValue;
			data.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
		}
	}

	public override void Clear()
	{
		base.Clear();
	}
}
