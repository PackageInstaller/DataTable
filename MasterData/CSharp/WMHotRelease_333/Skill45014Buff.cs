using System.Collections.Generic;

public class Skill45014Buff : PassiveSkillCtrl
{
	private int _distance;

	private BuffHalo _buffHalo;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_buffHalo.Excute(performData);
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, target.model.unitForce) || !target.model.ArmyTypes.Contains(ArmyType.Land) || _unit.model.pos.ManhattanDistanceTo(targetPos) > _distance)
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		List<StatusData> buffData = _skill.skBase.BuffData;
		for (int i = 0; i < buffData.Count; i++)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, target, buffData.get_Item(i));
		}
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		List<StatusData> buffData = _skill.skBase.BuffData;
		for (int i = 0; i < buffData.Count; i++)
		{
			BaseSkillStatus status = target.BuffContainer.GetStatus(buffData.get_Item(i).Id);
			if (status == null)
			{
				break;
			}
			RawRemoveBuffCommand.CreateAndExcute(performData, target, null, status.StatusId);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_buffHalo.Disable(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_buffHalo.Excute(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_buffHalo = null;
	}
}
