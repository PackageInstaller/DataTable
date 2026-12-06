public class Skill40010Buff : PassiveSkillCtrl, IPassiveSkillCD
{
	private SkillCDCtrl _cdCtrl;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, skill);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		if (_skill.Lv == 2)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		if (_cdCtrl.CooldownRound > 0)
		{
			return;
		}
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = battleUnitActEndAddBuff.CheckParm as AttackCheckParam;
			if (attackCheckParam.Target.model.dynamicId == _dynamicId)
			{
				AddBuff(battleUnitActEndAddBuff.PerformData);
			}
		}
		else if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillTargets != null && skillCheckParam.SkillTargets.Count != 0 && skillCheckParam.SkillTargets.Contains(_unit))
			{
				AddBuff(battleUnitActEndAddBuff.PerformData);
			}
		}
	}

	private void AddBuff(PerformData data)
	{
		RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
		{
			RawAddBuffCommand.CreateAndExcute(data, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_cdCtrl.AfterSkillTrigger();
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_cdCtrl.SetSkillReady();
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _cdCtrl;
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_cdCtrl.Clear();
		_skillEventListener.Clear();
	}
}
