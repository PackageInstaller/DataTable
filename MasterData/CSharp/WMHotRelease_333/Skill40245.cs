public class Skill40245 : PassiveSkillCtrl
{
	private int _targetStatusId = 525;

	private int _extraAddLayer = 1;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_targetStatusId = int.Parse(skill.skBase.SkillParameter[0]);
		_extraAddLayer = int.Parse(skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && (beforeDamageParam.Type == DamageType.AttackDamage || beforeDamageParam.Type == DamageType.AttackBackDamage || beforeDamageParam.Type == DamageType.Warning))
		{
			StatusData statusData = new StatusData(_skill.skBase.BuffData.get_Item(0));
			if (_unit.BuffContainer.CheckHadBuff(_targetStatusId))
			{
				statusData.Layer += _extraAddLayer;
			}
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId);
			previewUnit.DamageAppendBuff.Add(statusData);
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
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
