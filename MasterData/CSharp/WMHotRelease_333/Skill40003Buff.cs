using UnityEngine;

public class Skill40003Buff : PassiveSkillCtrl
{
	private int _percent;

	private int _distance;

	private BuffHalo _buffHalo;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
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
		if (!UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, target.model.unitForce) || !target.model.ArmyTypes.Contains(ArmyType.Land) || _unit.model.pos.ManhattanDistanceTo(targetPos) > _distance)
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.MotorValue) * _percent) * -0.01f);
		int changeValue2 = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _percent) * -0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.MotorValue, changeValue);
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, changeValue2);
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.MotorValue) * _percent) * -0.01f);
		int changeValue2 = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _percent) * -0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.MotorValue, changeValue);
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, changeValue2);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
	}

	public override void OnPause(PerformData performData)
	{
		_buffHalo.Disable(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_buffHalo.Excute(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_buffHalo = null;
	}
}
