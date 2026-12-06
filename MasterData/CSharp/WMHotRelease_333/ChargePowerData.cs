public class ChargePowerData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private int _skillId = -1;

	private int _addPower;

	private bool _setEnterCD;

	public void Init(BaseUnitCtrl unit, int skillId, int addPower)
	{
		_unit = unit;
		_skillId = skillId;
		_addPower = addPower;
	}

	public void Init(BaseUnitCtrl unit, int skillId)
	{
		_unit = unit;
		_setEnterCD = true;
		_skillId = skillId;
	}

	public override void PreExcute()
	{
		if (!(_unit != null) || _skillId == -1)
		{
			return;
		}
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillId);
		if (activeSkill == null)
		{
			return;
		}
		SkillChargeCtrl skillChargeCtrl = activeSkill.CDCtrl as SkillChargeCtrl;
		if (_setEnterCD)
		{
			skillChargeCtrl.AfterSkillTrigger();
			return;
		}
		int addPower = _addPower;
		if (skillChargeCtrl.Power + _addPower > skillChargeCtrl.MaxPower)
		{
			addPower = skillChargeCtrl.MaxPower - skillChargeCtrl.Power;
		}
		_addPower = addPower;
		skillChargeCtrl.AddPower(_addPower);
	}

	public override void Undo()
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillId);
		if (activeSkill == null)
		{
			return;
		}
		SkillChargeCtrl skillChargeCtrl = activeSkill.CDCtrl as SkillChargeCtrl;
		if (!(_unit != null) || _skillId == -1)
		{
			return;
		}
		if (_setEnterCD)
		{
			if (activeSkill.SkillInfo.skBase.CDType == SkillCDType.Charge2)
			{
				(skillChargeCtrl as SkillCharge2Ctrl).SetSkillReady2();
			}
			else
			{
				skillChargeCtrl.SetSkillReady();
			}
		}
		else
		{
			skillChargeCtrl.SubPower(_addPower);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_skillId = -1;
		_addPower = 0;
		_setEnterCD = false;
	}

	public static void RawChargePower(PerformData performData, BaseUnitCtrl unit, int skillId, int power)
	{
		ChargePowerData battleData = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
		battleData.Init(unit, skillId, power);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
