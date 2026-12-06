public class Skill40243 : PassiveSkillCtrl
{
	private int _targetStatusId = 521;

	private int _addDamagePercent = 9;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_targetStatusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_addDamagePercent = int.Parse(_skill.skBase.SkillParameter[1]);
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
		if (beforeDamageParam.AttackerId != _unit.model.dynamicId || (beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.AttackBackDamage))
		{
			return;
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		previewUnit.DamageChangePercent += _addDamagePercent;
		if (_unit.BuffContainer.CheckHadBuff(_targetStatusId))
		{
			previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(0));
			if (_unit.BuffContainer.GetStatus(_targetStatusId).GetLayer() >= 2)
			{
				beforeDamageParam.PerformData.CanAttackBack = false;
			}
			if (_unit.BuffContainer.GetStatus(_targetStatusId).GetLayer() >= 3)
			{
				previewUnit.IgnoreDodge = true;
			}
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
