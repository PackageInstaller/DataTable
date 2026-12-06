public class Skill40185 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		BaseUnitCtrl attacker = battleUnitActEndAddBuff.Attacker;
		if (attacker.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_unit.model.pos);
		if (!(byPos.block == null) && byPos.block.model.cardId == 100072)
		{
			if (_unit.BuffContainer.CheckHadBuff(20))
			{
				RawRemoveBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, null, 20);
			}
			ChangeActiveSkillCDData.RawChangeActiveSkillCD(battleUnitActEndAddBuff.PerformData, _unit, 10139, -1);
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
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
