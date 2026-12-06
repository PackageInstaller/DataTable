public class Skill45251 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(39, OnBeforeDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 39);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 39);
	}

	private void OnBeforeDead(int id, IParam param)
	{
		BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
		if (beforeUnitDeadEvtParam.dynamicId == _dynamicId)
		{
			RawSetAttributeCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _dynamicId, _unit, AttributeType.Hp, 1);
			RawAddBuffCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
