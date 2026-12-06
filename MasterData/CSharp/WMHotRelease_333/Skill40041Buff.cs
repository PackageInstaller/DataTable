public class Skill40041Buff : PassiveSkillCtrl
{
	private int _percent;

	private int _addCount;

	private int _warningDis;

	private int _fieldWidth;

	private int _fieldHeight;

	private int _buffId = 203;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		if (unit.model.CommandSkill != null)
		{
			ActiveSkillCtrl activeSkill = unit.skillCtrl.GetActiveSkill(unit.model.CommandSkill.ID);
			activeSkill.AddSkillRange(1);
		}
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addCount = int.Parse(_skill.skBase.SkillParameter[1]);
		_warningDis = int.Parse(_skill.skBase.SkillParameter[2]);
		_fieldWidth = int.Parse(_skill.skBase.SkillParameter[3]);
		_fieldHeight = int.Parse(_skill.skBase.SkillParameter[4]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId && onStatusAddParam.StatusId == _buffId)
		{
			WarningFieldStatus200 warningFieldStatus = _unit.BuffContainer.GetStatus(_buffId) as WarningFieldStatus200;
			warningFieldStatus.AddMaxCount(_addCount);
			warningFieldStatus.SetForcePercent(_percent);
			warningFieldStatus.ChangeWarningField(_warningDis, _fieldWidth, _fieldHeight);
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
		_skillEventListener.RawRemoveListener(performData, 67);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
