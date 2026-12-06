using UnityEngine;

public class SkillStatus508 : BaseSkillStatus
{
	private int _subDefenseValue = 75;

	private int _subAttackRange = 1;

	private int _targetStatusId = 509;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		int num = int.Parse(_statusInfo.ParamArr[0]);
		_subDefenseValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.Defense) * num) * 0.01f);
		_subAttackRange = int.Parse(_statusInfo.ParamArr[1]);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[2]);
		InitEventListenerInfo(81, OnBeforeAddStatus, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, -_subAttackRange, -1);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, -_subAttackRange, 15104);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, -_subDefenseValue);
		RawSetAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Armor, 0);
		RefreshHpBarData.RawRefreshHpBar(performData, Target);
		AddEventListener(performData, 81);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, _subAttackRange, -1);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, _subAttackRange, 15104);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, -_subDefenseValue);
		RemoveEventListener(performData, 81);
	}

	private void OnBeforeAddStatus(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId && _targetStatusId == onStatusAddParam.StatusId)
		{
			onStatusAddParam.IsImmune = true;
		}
	}
}
