public class Skill45288 : PassiveSkillCtrl
{
	private StatusData _status1;

	private StatusData _status2;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_status1 = skill.skBase.BuffData.get_Item(0);
		_status2 = skill.skBase.BuffData.get_Item(1);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId != _dynamicId || battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack)
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Attack)
		{
			RawAddBuff(battleUnitActEndAddBuff.PerformData, _status2);
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.skBase.SkillType == SkillType.Attack)
			{
				RawAddBuff(battleUnitActEndAddBuff.PerformData, _status2);
				return;
			}
		}
		RawAddBuff(battleUnitActEndAddBuff.PerformData, _status1);
	}

	private void RawAddBuff(PerformData performData, StatusData status)
	{
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, status);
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
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
