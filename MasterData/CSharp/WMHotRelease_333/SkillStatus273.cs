using System.Collections.Generic;

public class SkillStatus273 : BaseSkillStatus, ICounter
{
	private SkillCounter _leftCounter;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(116, OnGridEffectTrigger, this);
		_leftCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_leftCounter.SetTimes(1);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 116);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 116);
	}

	public void OnGridEffectTrigger(int id, IParam param)
	{
		GridEffectTriggerParam gridEffectTriggerParam = param as GridEffectTriggerParam;
		BaseUnitCtrl unit = gridEffectTriggerParam.unit;
		if (!GridTarget.IsOccupyByUnit(unit))
		{
			return;
		}
		List<BaseSkillStatus> canDisperseStatus = unit.BuffContainer.GetCanDisperseStatus(isPositive: false);
		for (int i = 0; i < canDisperseStatus.Count; i++)
		{
			RawRemoveBuffCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, unit, null, canDisperseStatus.get_Item(i).StatusId);
			if (GridTarget.block != null)
			{
				RawUnitDeadCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, GridTarget.block, -1, DamageType.None, forceDead: true);
			}
		}
		if (_leftCounter.GetCounterTimes() - 1 <= 0)
		{
			RawRemoveBuffCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, null, GridTarget, StatusId);
		}
		else
		{
			_leftCounter.RawChangeCount(gridEffectTriggerParam.PerformData, isSet: false, -1);
		}
	}

	public void ChangeCount(int num)
	{
		if (num <= 0)
		{
			num = int.MaxValue;
		}
		_leftCounter.SetTimes(num);
	}

	public void RevertCount(int num)
	{
	}

	public int CurrentCount()
	{
		return _leftCounter.GetCounterTimes();
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
