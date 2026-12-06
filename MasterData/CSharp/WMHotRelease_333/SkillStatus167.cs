using UnityEngine;

public class SkillStatus167 : BaseSkillStatus
{
	private int _changePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_changePercent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.MotorValue) * _changePercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MotorValue, changeValue);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.MotorValue) * _changePercent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MotorValue, changeValue);
		RemoveEventListener(performData, 43);
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.IgnoreDodge = true;
		}
	}
}
