using UnityEngine;

public class SkillStatus207 : BaseSkillStatus
{
	private int _percent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.Destroy) * _percent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, changeValue);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.Destroy) * _percent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, changeValue);
		RemoveEventListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == CasterId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			if (_layer == 0)
			{
				previewUnit.IsTraverse = true;
			}
			else
			{
				previewUnit.IsTraverse = false;
			}
		}
	}
}
