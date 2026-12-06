public class Skill40175 : PassiveSkillCtrl
{
	private const int decisiveSkillId = 40174;

	private int _targetSkillId = 10130;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_targetSkillId = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
		Skill40174 skill = _unit.skillCtrl.GetPassiveSkill(40174) as Skill40174;
		skill.ChangeTriggerPr(int.Parse(_skill.skBase.SkillParameter[0]));
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type == PerformProcessType.Skill && performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID == _targetSkillId)
			{
				RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		Skill40174 skill = _unit.skillCtrl.GetPassiveSkill(40174) as Skill40174;
		if (index == 0)
		{
			skill.ChangeTriggerPr(int.Parse(_skill.skBase.SkillParameter[0]));
		}
		else
		{
			skill.ChangeTriggerPr(0);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		Skill40174 skill = _unit.skillCtrl.GetPassiveSkill(40174) as Skill40174;
		if (index == 0)
		{
			skill.ChangeTriggerPr(0);
		}
		else
		{
			skill.ChangeTriggerPr(int.Parse(_skill.skBase.SkillParameter[0]));
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
