public class SkillCharge2Ctrl : SkillChargeCtrl
{
	private int _startPower;

	public override void Init(int dynamicId, SkillInfo skill)
	{
		UndoCtrl.inst.Add(this);
		MaxPower = skill.skBase.MaxPower;
		_startPower = skill.skBase.CDOnBattleStart;
		UpperLimitPower = MaxPower;
	}

	public override void SetCD(int value)
	{
	}

	public override void OnBattleStart()
	{
		Power = _startPower;
	}

	public override void SetSkillReady()
	{
	}

	public override void SetSkillReadyDebug()
	{
		SetSkillReady2();
	}

	public void SetSkillReady2()
	{
		if (Power < MaxPower)
		{
			Power = MaxPower;
		}
	}

	public override void Clear()
	{
	}
}
