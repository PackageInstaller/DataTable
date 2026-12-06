public class Skill40159 : PassiveSkillCtrl
{
	private int _addWarningRange = 1;

	private int _addWarningCount = 1;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addWarningRange = int.Parse(_skill.skBase.SkillParameter[0]);
		_addWarningCount = int.Parse(_skill.skBase.SkillParameter[1]);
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
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _dynamicId || !(_unit.UnitAI is B4AI b4AI))
		{
			return;
		}
		if (b4AI.GetSPGMode() == SelfPropelledArtilleryMode.Move)
		{
			if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
			{
				SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
				if (skillCheckParam.SkillInfo.ID == 20100)
				{
					AddBuff(battleUnitActEndAddBuff.PerformData);
				}
			}
		}
		else if (battleUnitActEndAddBuff.Type == PerformProcessType.Idle)
		{
			AddBuff(battleUnitActEndAddBuff.PerformData);
		}
	}

	private void AddBuff(PerformData performData)
	{
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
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

	public int GetAddWarningRange()
	{
		return _addWarningRange;
	}

	public int GetAddWarningCount()
	{
		return _addWarningCount;
	}
}
