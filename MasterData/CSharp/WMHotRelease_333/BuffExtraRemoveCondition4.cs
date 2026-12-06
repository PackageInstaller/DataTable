using UnityEngine;

public class BuffExtraRemoveCondition4 : BuffExtraRemoveCondition
{
	public override void Init(int buffCasterId, int statusId, int targetDynamicId, MapGridItemCtrl gridTarget, string param)
	{
		base.Init(buffCasterId, statusId, targetDynamicId, gridTarget, param);
		InitEventListenerInfo(12, OnUnitDisplacementEnd, this);
	}

	public override void Active(PerformData data)
	{
		AddEventListener(data, 12);
	}

	public override void InActive(PerformData data)
	{
		RemoveEventListener(data, 12);
	}

	public override void Clear()
	{
		base.Clear();
	}

	private void OnUnitDisplacementEnd(int eventId, IParam param)
	{
		BattleUnitDisplacementEndEvtParam battleUnitDisplacementEndEvtParam = param as BattleUnitDisplacementEndEvtParam;
		if (_targetDynamicId != battleUnitDisplacementEndEvtParam.RecipientId)
		{
			return;
		}
		switch (_conditionParam)
		{
		case "1":
			if (battleUnitDisplacementEndEvtParam.IsActive)
			{
				Debug.Log("主动位移解除状态");
				RemoveBuff(battleUnitDisplacementEndEvtParam.PerformData);
			}
			break;
		case "2":
			if (!battleUnitDisplacementEndEvtParam.IsActive)
			{
				Debug.Log("被动位移解除状态");
				RemoveBuff(battleUnitDisplacementEndEvtParam.PerformData);
			}
			break;
		case "3":
			Debug.Log("主动或被动位移解除状态");
			RemoveBuff(battleUnitDisplacementEndEvtParam.PerformData);
			break;
		}
	}
}
