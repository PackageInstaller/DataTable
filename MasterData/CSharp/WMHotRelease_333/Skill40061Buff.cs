public class Skill40061Buff : PassiveSkillCtrl
{
	private int _skillID;

	private int _probability_1;

	private int _cardID;

	private int _percent;

	private int _probability_2;

	private int _executeCardID;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillID = int.Parse(_skill.skBase.SkillParameter[0]);
		_probability_1 = int.Parse(_skill.skBase.SkillParameter[1]);
		_cardID = int.Parse(_skill.skBase.SkillParameter[2]);
		_percent = int.Parse(_skill.skBase.SkillParameter[3]);
		_probability_2 = int.Parse(_skill.skBase.SkillParameter[4]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(49, OnBeforePerformCheck, this);
		_skillEventListener.AddEventInfo(8, OnRoleEnter, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 49);
		_skillEventListener.RawAddListener(performData, 8);
	}

	private void OnBeforePerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _dynamicId && performCheckParam.Type == PerformProcessType.Skill && performCheckParam.CheckParm is SkillCheckParam skillCheckParam && skillCheckParam.Attacker.model.dynamicId == _dynamicId && skillCheckParam.SkillInfo.ID == _skillID)
		{
			_executeCardID = 1997;
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(performCheckParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_probability_1))
			{
				Skill10051 skill = _unit.skillCtrl.GetActiveSkill(_skillID) as Skill10051;
				skill.SetSkillInfo(_cardID, _percent);
				_executeCardID = _cardID;
			}
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		if ((battleRoleEnterEvtParam.CardId == 1997 || battleRoleEnterEvtParam.CardId == 1998) && LogicUtils.CheckIsTriggerByProbability(_probability_2))
		{
			BaseUnitCtrl unitCtrlByCardId = UnitManager.Inst.GetUnitCtrlByCardId(battleRoleEnterEvtParam.CardId);
			RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, _unit, unitCtrlByCardId, _skill.skBase.BuffData.get_Item(0));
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
		_skillEventListener.RawRemoveListener(performData, 49);
		_skillEventListener.RawRemoveListener(performData, 8);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
