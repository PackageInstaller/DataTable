public class Skill45290 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private int[] _monsterArr = new int[2] { 10111, 10028 };

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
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
			SummonUnit(battleUnitDeadEvtParam.PerformData, _unit.model.pos);
		}
	}

	protected void SummonUnit(PerformData data, GridVector pos)
	{
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
		int recommendElite = GameCtrl.inst.MapInfo.recommendElite;
		int recommendLevel = GameCtrl.inst.MapInfo.recommendLevel;
		int cardId = _monsterArr[probabilityTriggerData.GetRandomInt(0, _monsterArr.Length)];
		RawSummonCommand.CreateAndExcute(data, _unit, pos, _skill.ID, cardId, isMonster: true, recommendElite, recommendLevel);
	}

	public override void OnPause(PerformData performData)
	{
	}

	public override void OnContinue(PerformData performData)
	{
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 119);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
