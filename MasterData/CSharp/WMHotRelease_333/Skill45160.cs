public class Skill45160 : Skill45157
{
	private int _summonBossId;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
		_summonBossId = int.Parse(_skill.skBase.SkillParameter[0]);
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
			RawSummonCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, _unit.model.pos, _skill.ID, _summonBossId, isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
			SummonQiShi(battleUnitDeadEvtParam.PerformData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 119);
	}
}
