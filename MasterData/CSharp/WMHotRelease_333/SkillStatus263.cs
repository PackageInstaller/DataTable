using UnityEngine;

public class SkillStatus263 : BaseSkillStatus, ICounter
{
	private int _percent;

	private SkillCounter _curCount;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(116, OnGridEffectTrigger, this);
		_curCount = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curCount.SetTimes(1);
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
		bool flag = (int)unit.model.Armor != (int)unit.model.MaxArmor;
		RecoverArmor(unit, gridEffectTriggerParam.PerformData);
		if (flag)
		{
			WaitPerformData battleData = BattleDataPool.Inst.GetBattleData<WaitPerformData>();
			battleData.wait = 1f;
			gridEffectTriggerParam.PerformData.AppendPerform(battleData);
		}
		if (_curCount.GetCounterTimes() - 1 <= 0)
		{
			RawRemoveBuffCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, null, GridTarget, StatusId);
			if (GridTarget.block != null)
			{
				RawUnitDeadCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, GridTarget.block, -1, DamageType.None, forceDead: true);
			}
		}
		else
		{
			_curCount.RawChangeCount(gridEffectTriggerParam.PerformData, isSet: false, -1);
		}
	}

	private void RecoverArmor(BaseUnitCtrl actor, PerformData data)
	{
		if ((int)actor.model.MaxArmor != 0)
		{
			int repairValue = Mathf.RoundToInt((float)((int)actor.model.MaxArmor * _percent) / 100f);
			RepairCheck.GetRepairDataWithValue(data, actor, actor, DamageType.RecoverArmor, repairValue, needTimelineEvent: false);
		}
	}

	public void ChangeCount(int num)
	{
		if (num <= 0)
		{
			num = int.MaxValue;
		}
		_curCount.SetTimes(num);
	}

	public void RevertCount(int num)
	{
	}

	public int CurrentCount()
	{
		return _curCount.GetCounterTimes();
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
