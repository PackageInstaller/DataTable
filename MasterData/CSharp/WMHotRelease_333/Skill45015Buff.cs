using System.Collections.Generic;
using UnityEngine;

public class Skill45015Buff : PassiveSkillCtrl
{
	private int _distance;

	private int _percent;

	private BuffHalo _buffHalo;

	private Dictionary<BaseUnitCtrl, List<float>> _result = new Dictionary<BaseUnitCtrl, List<float>>();

	private AttributeType[] _attributes = new AttributeType[2]
	{
		AttributeType.WeaponForce,
		AttributeType.MotorValue
	};

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_result.Clear();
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
		for (int i = 0; i < _attributes.Length; i++)
		{
			int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(_attributes[i]) * _percent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, _attributes[i], changeValue);
		}
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		for (int i = 0; i < _attributes.Length; i++)
		{
			int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(_attributes[i]) * _percent) * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, _attributes[i], changeValue);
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
		_result.Clear();
		_buffHalo.Clear();
		_buffHalo = null;
	}
}
