public class Skill40135 : PassiveSkillCtrl
{
	private int _probability = 50;

	private int _statusId = 24;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_probability = int.Parse(_skill.skBase.SkillParameter[0]);
		_statusId = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		if (skill.Lv == 2)
		{
			_skillEventListener.AddEventInfo(46, OnFirstStrikeCheck, this);
		}
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		if (_skill.Lv == 2)
		{
			_skillEventListener.RawAddListener(performData, 46);
		}
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null) && unitCtrl.BuffContainer.CheckHadBuff(_statusId))
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeDamageParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.IsDodge = true;
				TwoIntNumberEvtParam twoIntNumberEvtParam = new TwoIntNumberEvtParam();
				twoIntNumberEvtParam.param1 = _unit.model.dynamicId;
				twoIntNumberEvtParam.param2 = -1;
				twoIntNumberEvtParam.PerformData = beforeDamageParam.PerformData;
				TwoIntNumberEvtParam param2 = twoIntNumberEvtParam;
				BattleEventSystem.Inst.DispatchEvent(40, param2);
			}
		}
	}

	private void OnFirstStrikeCheck(int eventId, IParam param)
	{
		FirstStrikeCheckParam firstStrikeCheckParam = param as FirstStrikeCheckParam;
		if (firstStrikeCheckParam.Target.model.dynamicId == _unit.model.dynamicId && (int)_unit.model.MotorValue > (int)firstStrikeCheckParam.Attacker.model.MotorValue && WeaponSelectAndAttackHelper.CheckTargetIsValid(_unit, firstStrikeCheckParam.Attacker, firstStrikeCheckParam.Attacker.model.pos, attackBack: true))
		{
			firstStrikeCheckParam.PerformData.IsFirstStrike = true;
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
		_skillEventListener.RawRemoveListener(performData, 43);
		if (_skill.Lv == 2)
		{
			_skillEventListener.RawRemoveListener(performData, 46);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
