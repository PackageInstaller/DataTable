using UnityEngine;

public class BuffExtraRemoveCondition2 : BuffExtraRemoveCondition
{
	public override void Init(int buffCasterId, int statusId, int targetDynamicId, MapGridItemCtrl gridTarget, string param)
	{
		base.Init(buffCasterId, statusId, targetDynamicId, gridTarget, param);
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Active(PerformData data)
	{
		AddEventListener(data, 59);
	}

	public override void InActive(PerformData data)
	{
		RemoveEventListener(data, 59);
	}

	public override void Clear()
	{
		base.Clear();
	}

	private void OnAfterDamage(int eventId, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (_targetDynamicId == onAfterDamageEventParam.target.model.dynamicId)
		{
			PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(onAfterDamageEventParam.attacker.model.dynamicId);
			if (!DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune)
			{
				Debug.Log("受到伤害解除状态");
				RemoveBuff(onAfterDamageEventParam.PerformData);
			}
		}
	}
}
