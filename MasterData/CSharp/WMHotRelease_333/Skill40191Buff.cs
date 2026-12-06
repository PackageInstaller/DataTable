public class Skill40191Buff : PassiveSkillCtrl
{
	private int _targetCount = 2;

	private int _power = 2;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_targetCount = int.Parse(_skill.skBase.SkillParameter[0]);
		_power = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(123, OnSkillAttackCount, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 123);
	}

	private void OnSkillAttackCount(int id, IParam param)
	{
		OnSkillAttackCountParam onSkillAttackCountParam = param as OnSkillAttackCountParam;
		if (onSkillAttackCountParam.Attacker.model.dynamicId == _dynamicId && onSkillAttackCountParam.SkillId == 10142 && onSkillAttackCountParam.Count >= _targetCount)
		{
			ChargePowerData.RawChargePower(onSkillAttackCountParam.PerformData, _unit, 10142, _power);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 123);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
