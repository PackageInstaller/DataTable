public class Skill40174 : PassiveSkillCtrl
{
	private int _attackNotReduceBuffLayerPr;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		if ((int)_skill.skBase.Lv == 2)
		{
			_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		}
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
		_skillEventListener.RawAddListener(performData, 0);
		if ((int)_skill.skBase.Lv == 2)
		{
			_skillEventListener.RawAddListener(performData, 85);
		}
	}

	public void ChangeTriggerPr(int probability)
	{
		_attackNotReduceBuffLayerPr = probability;
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if ((performCheckParam.Type != PerformProcessType.Attack && performCheckParam.Type != PerformProcessType.AttackBack) || (performCheckParam.Type == PerformProcessType.Attack && performCheckParam.ProcessAttacker.model.dynamicId != _unit.model.dynamicId) || (performCheckParam.Type == PerformProcessType.AttackBack && (!(performCheckParam.CheckParm is AttackCheckParam attackCheckParam) || attackCheckParam.Attacker.model.dynamicId != _unit.model.dynamicId)))
		{
			return;
		}
		if (_attackNotReduceBuffLayerPr > 0)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(performCheckParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_attackNotReduceBuffLayerPr))
			{
				return;
			}
		}
		RawReduceBuffLayerCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _skill.skBase.BuffData.get_Item(0).Id, 1);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.Attack && (battleUnitActEndAddBuff.Type != PerformProcessType.Skill || !(battleUnitActEndAddBuff.CheckParm is SkillCheckParam skillCheckParam) || skillCheckParam.SkillInfo.skBase.SkillType != SkillType.Attack))
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		int curRound = RoundManager.inst.CurRound;
		if (_skill.Lv == 0)
		{
			if (curRound % 2 != 0)
			{
				RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
			}
		}
		else
		{
			RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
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
		_skillEventListener.RawRemoveListener(performData, 50);
		_skillEventListener.RawRemoveListener(performData, 0);
		if ((int)_skill.skBase.Lv == 2)
		{
			_skillEventListener.RawRemoveListener(performData, 85);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
