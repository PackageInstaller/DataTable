using System.Collections.Generic;
using UnityEngine;

public class SkillStatus319 : BaseSkillStatus
{
	private int _percent = 10;

	private int _distance = 1;

	private int _changeShootRange = 1;

	private BuffHalo _buffHalo;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(target, CheckEnterUnit, Enter, Leave);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		_buffHalo.Excute(performData);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		_buffHalo.Disable(performData);
	}

	private bool CheckEnterUnit(BaseUnitCtrl baseUnitCtrl, GridVector unitPos)
	{
		if (baseUnitCtrl.model.IsEnemyForce(Target.model.unitForce) || !baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
		{
			return false;
		}
		int num = unitPos.ManhattanDistanceTo(Target.model.pos);
		if (StatusId != 357)
		{
			return num <= _distance;
		}
		if (num <= _distance)
		{
			return true;
		}
		int num2 = Mathf.Abs(baseUnitCtrl.model.pos.x - Target.model.pos.x);
		int num3 = Mathf.Abs(baseUnitCtrl.model.pos.y - Target.model.pos.y);
		return num2 <= _distance && num3 <= _distance;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, target, AttributeType.Destroy, GetValue(target));
		ChangeShotRangeData.RawChangeShootRange(performData, target, _changeShootRange, -1);
		List<SkillInfo> activeSkill = target.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (activeSkill.get_Item(i).skBase.CanChangeRange)
			{
				ChangeShotRangeData.RawChangeShootRange(performData, target, _changeShootRange, activeSkill.get_Item(i).ID);
			}
		}
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, target, AttributeType.Destroy, GetValue(target));
		ChangeShotRangeData.RawChangeShootRange(performData, target, -_changeShootRange, -1);
		List<SkillInfo> activeSkill = target.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (activeSkill.get_Item(i).skBase.CanChangeRange)
			{
				ChangeShotRangeData.RawChangeShootRange(performData, target, -_changeShootRange, activeSkill.get_Item(i).ID);
			}
		}
	}

	private int GetValue(BaseUnitCtrl target)
	{
		return Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.Destroy) * _percent) * 0.01f);
	}
}
