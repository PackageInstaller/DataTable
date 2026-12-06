public class Skill45278 : Skill45014Buff
{
	private int _summonId;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
		_summonId = int.Parse(_skill.skBase.SkillParameter[1]);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 119);
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == _dynamicId && battleUnitDeadEvtParam.PerformData != null)
		{
			RawSummonCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, _unit.model.pos, _skill.ID, _summonId, isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 119);
	}
}
