using UnityEngine;

public class SkillStatus509 : BaseSkillStatus
{
	private int _addDefenseValue = 50;

	private int _targetStatusId = 508;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		int num = int.Parse(_statusInfo.ParamArr[0]);
		_addDefenseValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.Defense) * num) * 0.01f);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(81, OnBeforeAddStatus, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, _addDefenseValue);
		AddEventListener(performData, 81);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, _addDefenseValue);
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
