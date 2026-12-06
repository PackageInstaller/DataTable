using System.Collections.Generic;

public class SkillStatus223 : BaseSkillStatus
{
	private int _selfSubAttackRange;

	private int _addForcePercent = 50;

	private int _subTargetsMoveValue;

	private int _subTargetsAttackRange;

	private BuffHalo _buffHalo;

	private SkillSearchUnitAroundPos _searchComponent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_selfSubAttackRange = int.Parse(_statusInfo.ParamArr[0]);
		_subTargetsMoveValue = int.Parse(_statusInfo.ParamArr[1]);
		_addForcePercent = int.Parse(_statusInfo.ParamArr[2]);
		_subTargetsAttackRange = int.Parse(_statusInfo.ParamArr[3]);
		_searchComponent = new SkillSearchUnitAroundPos(1, isManhattan: false);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(target, CheckEnterUnit, Enter, Leave);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		List<int> list = _searchComponent.OnSearch(_attacker.model.pos);
		if (!UnitForcesManager.Inst.IsEnemy(_attacker.model.unitForce, target.model.unitForce) || !list.Contains(target.model.dynamicId))
		{
			return false;
		}
		if (!target.model.ArmyTypes.Contains(ArmyType.Air))
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		RawChangeAttributeCommand.CreateAndExcute(performData, _attacker.model.dynamicId, target, AttributeType.MoveValue, _subTargetsMoveValue);
		RawChangeAllShootRange(performData, target, _subTargetsAttackRange);
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		RawRevertAttributeCommand.CreateAndExcute(performData, _attacker.model.dynamicId, target, AttributeType.MoveValue, _subTargetsMoveValue);
		RawChangeAllShootRange(performData, target, -_subTargetsAttackRange);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			BaseUnitCtrl target = attackCheckParam.Target;
			if (performCheckParam.ProcessAttacker.model.dynamicId == Target.model.dynamicId && !target.model.IsDead && (int)target.model.Hp > 0)
			{
				RawAttackCommand.CreateAndExcute(performCheckParam.PerformData, Target, target, _addForcePercent, DamageType.AddDamage, string.Empty, needCheckTargetDead: true);
			}
		}
	}

	private void RawChangeAllShootRange(PerformData performData, BaseUnitCtrl unit, int changeValue)
	{
		ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, -1);
		List<SkillInfo> activeSkill = unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (activeSkill.get_Item(i).skBase.CanChangeRange)
			{
				ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, activeSkill.get_Item(i).ID);
			}
		}
		SkillInfo commandSkill = unit.model.CommandSkill;
		if (commandSkill != null && commandSkill.skBase.CanChangeRange)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, commandSkill.ID);
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, _selfSubAttackRange, -1);
		_buffHalo.Excute(performData);
		AddEventListener(performData, 50);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, -_selfSubAttackRange, -1);
		if (_buffHalo != null)
		{
			_buffHalo.Disable(performData);
		}
		RemoveEventListener(performData, 50);
	}

	public override void Destroy()
	{
		base.Destroy();
		_buffHalo = null;
	}
}
