public class SkillStatus368 : BaseSkillStatus, ICounter
{
	private SkillCounter _leftCounter;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(116, OnGridEffectTrigger, this);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
		_leftCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_leftCounter.SetTimes(1);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 116);
		AddEventListener(performData, 85);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 116);
		RemoveEventListener(performData, 85);
	}

	public void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		BaseUnitCtrl attacker = battleUnitActEndAddBuff.Attacker;
		TryTrigger(attacker, battleUnitActEndAddBuff.PerformData);
	}

	public void OnGridEffectTrigger(int id, IParam param)
	{
		GridEffectTriggerParam gridEffectTriggerParam = param as GridEffectTriggerParam;
		BaseUnitCtrl unit = gridEffectTriggerParam.unit;
		TryTrigger(unit, gridEffectTriggerParam.PerformData);
	}

	private void TryTrigger(BaseUnitCtrl actor, PerformData performData)
	{
		if (!UnitForcesManager.Inst.IsPlayerCorps(actor.model.unitForcesData) || !GridTarget.IsOccupyByUnit(actor))
		{
			return;
		}
		ActiveSkillCtrl chargeSkill = actor.skillCtrl.GetChargeSkill();
		if (chargeSkill == null)
		{
			return;
		}
		SkillChargeCtrl skillChargeCtrl = chargeSkill.CDCtrl as SkillChargeCtrl;
		if (skillChargeCtrl.Power >= skillChargeCtrl.MaxPower)
		{
			return;
		}
		ChargeSkillFullPerformData.Create(performData, skillChargeCtrl);
		WaitPerformData.Create(performData, 1f);
		if (_leftCounter.GetCounterTimes() - 1 <= 0)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, null, GridTarget, StatusId);
			if (GridTarget.block != null)
			{
				RawUnitDeadCommand.CreateAndExcute(performData, GridTarget.block, -1, DamageType.None, forceDead: true);
			}
		}
		else
		{
			_leftCounter.RawChangeCount(performData, isSet: false, -1);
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
