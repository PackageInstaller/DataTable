public class Skill40017Buff : PassiveSkillCtrl, IPassiveSkillCD
{
	private int _maxCount;

	private int _curCount;

	private SkillCDCtrl _cdCtrl;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_maxCount = int.Parse(_skill.skBase.SkillParameter[0]);
		_curCount = _maxCount;
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(46, OnFirstStrikeCheck, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 46);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnFirstStrikeCheck(int id, IParam param)
	{
		if (_cdCtrl.CooldownRound > 0)
		{
			_curCount = _maxCount;
			return;
		}
		FirstStrikeCheckParam firstStrikeCheckParam = param as FirstStrikeCheckParam;
		if (firstStrikeCheckParam.Target.model.dynamicId == _unit.model.dynamicId && (int)_unit.model.MotorValue > (int)firstStrikeCheckParam.Attacker.model.MotorValue && WeaponSelectAndAttackHelper.CheckTargetIsValid(_unit, firstStrikeCheckParam.Attacker, firstStrikeCheckParam.Attacker.model.pos, attackBack: true))
		{
			firstStrikeCheckParam.PerformData.IsFirstStrike = true;
			RawTriggerCommand.CreateAndExcute(firstStrikeCheckParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_curCount--;
		if (_curCount <= 0)
		{
			_cdCtrl.AfterSkillTrigger();
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (_curCount <= 0)
		{
			_cdCtrl.SetSkillReady();
		}
		_curCount++;
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _unit.model.dynamicId)
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = battleUnitActEndAddBuff.CheckParm as AttackCheckParam;
			if (attackCheckParam.Target.model.dynamicId != _unit.model.dynamicId || !attackCheckParam.TriggerFirstStrike)
			{
				return;
			}
		}
		else
		{
			if (battleUnitActEndAddBuff.Type != PerformProcessType.Skill)
			{
				return;
			}
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (!skillCheckParam.TriggerFirstStrike)
			{
				return;
			}
			BaseUnitCtrl baseUnitCtrl = skillCheckParam.SkillTargets.get_Item(0);
			if (baseUnitCtrl.model.dynamicId != _unit.model.dynamicId)
			{
				return;
			}
		}
		RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, battleUnitActEndAddBuff.ProcessAttacker, _skill.skBase.BuffData.get_Item(0));
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _cdCtrl;
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 46);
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
