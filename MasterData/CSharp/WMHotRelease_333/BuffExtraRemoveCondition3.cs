using UnityEngine;

public class BuffExtraRemoveCondition3 : BuffExtraRemoveCondition
{
	public override void Init(int buffCasterId, int statusId, int targetDynamicId, MapGridItemCtrl gridTarget, string param)
	{
		base.Init(buffCasterId, statusId, targetDynamicId, gridTarget, param);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	public override void Active(PerformData data)
	{
		AddEventListener(data, 3);
	}

	public override void InActive(PerformData data)
	{
		RemoveEventListener(data, 3);
	}

	public override void Clear()
	{
		base.Clear();
	}

	private void OnUnitReachGrid(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.isChangePos && !battleReachGridEvtParam.isForceChangePos && _targetDynamicId == battleReachGridEvtParam.dynamicId)
		{
			Debug.Log("移动解除状态");
			RemoveBuff(battleReachGridEvtParam.PerformData);
		}
	}
}
