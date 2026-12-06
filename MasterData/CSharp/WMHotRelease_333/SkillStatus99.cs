using UnityEngine;

public class SkillStatus99 : BaseSkillStatus, ITrigger
{
	private int _addMoveValue;

	private int _addPercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addMoveValue = int.Parse(_statusInfo.ParamArr[0]);
		_addPercent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
		AddEventListener(performData, 43);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId)
		{
			Face virtualFaceTo = FaceHelper.GetVirtualFaceTo(beforeDamageParam.Target, Target);
			if (virtualFaceTo == Face.Behind)
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
				int num = Mathf.FloorToInt((float)(_addPercent * Target.model.GetOrigin(AttributeType.FireCtrl)) * 0.01f);
				previewUnit.AttributeDic.get_Item(AttributeType.FireCtrl) += num;
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.IgnoreUnitBlock(ignoreUnitBlock: true);
		}
		else
		{
			Target.model.IgnoreUnitBlock(ignoreUnitBlock: false);
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.IgnoreUnitBlock(ignoreUnitBlock: false);
		}
		else
		{
			Target.model.IgnoreUnitBlock(ignoreUnitBlock: true);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
