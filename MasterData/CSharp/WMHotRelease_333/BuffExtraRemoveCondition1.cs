using UnityEngine;

public class BuffExtraRemoveCondition1 : BuffExtraRemoveCondition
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
		if (onAfterDamageEventParam.attacker != null && _targetDynamicId == onAfterDamageEventParam.attacker.model.dynamicId)
		{
			Debug.Log("造成伤害解除状态");
			RemoveBuff(onAfterDamageEventParam.PerformData);
		}
	}
}
