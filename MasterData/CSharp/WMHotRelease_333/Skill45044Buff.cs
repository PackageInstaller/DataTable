public class Skill45044Buff : PassiveSkillCtrl, IPassiveSkillCD
{
	private int _HPPercentt;

	private SkillCDCtrl _cdCtrl;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, _skill);
		_HPPercentt = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		if (_cdCtrl.CooldownRound <= 0)
		{
			PerformCheckParam performCheckParam = param as PerformCheckParam;
			if (Check(performCheckParam))
			{
				RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
				RawTriggerCommand.CreateAndExcute(performCheckParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			}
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

	private bool Check(PerformCheckParam data)
	{
		if (!data.PerformData.PreviewUnits.ContainsKey(_unit.model.dynamicId))
		{
			return false;
		}
		if (data.Type != PerformProcessType.Attack && data.Type != PerformProcessType.Skill)
		{
			return false;
		}
		if (data.Type == PerformProcessType.Attack && (!(data.CheckParm is AttackCheckParam attackCheckParam) || attackCheckParam.Target.model.dynamicId != _unit.model.dynamicId))
		{
			return false;
		}
		if (data.Type == PerformProcessType.Skill && (!(data.CheckParm is SkillCheckParam skillCheckParam) || !skillCheckParam.SkillTargets.Contains(_unit)))
		{
			return false;
		}
		if ((float)data.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId).ArmorAndHp >= (float)((int)_unit.model.MaxHp * _HPPercentt) * 0.01f)
		{
			return false;
		}
		return true;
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
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_cdCtrl.Clear();
	}
}
