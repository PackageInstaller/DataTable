public class Skill40206 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(47, OnProcessEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 47);
	}

	private void OnProcessEnd(int eventId, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		if (battleProcessEndParam.Actor.model.dynamicId == _dynamicId && battleProcessEndParam.Type == PerformProcessType.Skill && battleProcessEndParam.SkillId == 10001)
		{
			for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(battleProcessEndParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 47);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
