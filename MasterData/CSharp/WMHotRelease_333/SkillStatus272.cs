using UnityEngine;

public class SkillStatus272 : BaseSkillStatus, ICounter
{
	private int _percent;

	private SkillCounter _leftCounter;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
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
		bool flag = (int)unit.model.Hp != (int)unit.model.MaxHp;
		RecoverHP(unit, gridEffectTriggerParam.PerformData);
		if (flag)
		{
			WaitPerformData battleData = BattleDataPool.Inst.GetBattleData<WaitPerformData>();
			battleData.wait = 1f;
			gridEffectTriggerParam.PerformData.AppendPerform(battleData);
		}
		if (_leftCounter.GetCounterTimes() - 1 <= 0)
		{
			RawRemoveBuffCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, null, GridTarget, StatusId);
			if (GridTarget.block != null)
			{
				RawUnitDeadCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, GridTarget.block, -1, DamageType.None, forceDead: true);
			}
		}
		else
		{
			_leftCounter.RawChangeCount(gridEffectTriggerParam.PerformData, isSet: false, -1);
		}
	}

	private void RecoverHP(BaseUnitCtrl actor, PerformData data)
	{
		int repairValue = Mathf.RoundToInt((float)((int)actor.model.MaxHp * _percent) / 100f);
		RepairCheck.GetRepairDataWithValue(data, actor, actor, DamageType.RecoverHp, repairValue, needTimelineEvent: false);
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
