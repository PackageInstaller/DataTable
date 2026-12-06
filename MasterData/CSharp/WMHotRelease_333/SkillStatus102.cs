using UnityEngine;

public class SkillStatus102 : BaseSkillStatus
{
	private int _moveValue;

	private int _Percent;

	private int _count;

	private int _subMoveValue;

	private SkillCounter _curCount;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_moveValue = int.Parse(_statusInfo.ParamArr[0]);
		_Percent = int.Parse(_statusInfo.ParamArr[1]);
		_count = int.Parse(_statusInfo.ParamArr[2]);
		_curCount = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
		InitEventListenerInfo(0, OnBattleRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		_subMoveValue = _moveValue;
		if (_subMoveValue > (int)Target.model.MoveValue)
		{
			_subMoveValue = Target.model.MoveValue;
		}
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _subMoveValue);
		AddEventListener(performData, 50);
		AddEventListener(performData, 0);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _subMoveValue);
		RemoveEventListener(performData, 50);
		RemoveEventListener(performData, 0);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		if (_curCount.GetCounterTimes() <= 0)
		{
			return;
		}
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			if (attackCheckParam.Target.model.dynamicId != Target.model.dynamicId)
			{
				return;
			}
		}
		else
		{
			if (performCheckParam.Type != PerformProcessType.Skill)
			{
				return;
			}
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillTargets == null || !skillCheckParam.SkillTargets.Contains(Target))
			{
				return;
			}
		}
		float f = (float)(_Percent * (int)Target.model.MaxArmor) * 0.01f;
		RawPassiveRepairCommand.CreateAndExcute(performCheckParam.PerformData, Target, Target, Mathf.RoundToInt(f), onlyArmor: true);
		_curCount.RawChangeCount(performCheckParam.PerformData, isSet: false, -1);
	}

	private void OnBattleRound(int id, IParam param)
	{
		_curCount.SetTimes(_count);
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
