public class Skill40029 : PassiveSkillCtrl
{
	private int _probability = 50;

	private int _buffId = 494;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_probability = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 68);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnStatusEnd(int eventId, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.Target == null || onStatusEndParam.Target.model.dynamicId != _dynamicId || onStatusEndParam.StatusId != _buffId || !_unit.BuffContainer.CheckHadBuff(_skill.skBase.BuffData.get_Item(0).Id))
		{
			return;
		}
		if (_probability < 100)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(onStatusEndParam.PerformData);
			if (!probabilityTriggerData.GetIsTriggerByProbability(_probability))
			{
				return;
			}
		}
		RawRemoveBuffCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 68);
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
