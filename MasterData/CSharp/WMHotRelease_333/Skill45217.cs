public class Skill45217 : PassiveSkillCtrl
{
	private int _statusId;

	private int _addPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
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
		if (DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			if (beforeDamageParam.AttackerId == _unit.model.dynamicId && beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Air))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId);
				previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(0));
			}
		}
		else
		{
			if (beforeDamageParam.Type != DamageType.AttackBackDamage || beforeDamageParam.Target.model.dynamicId != _dynamicId)
			{
				return;
			}
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
			if (!(unitCtrl == null))
			{
				BaseSkillStatus status = unitCtrl.BuffContainer.GetStatus(_statusId);
				if (status != null)
				{
					PreviewUnit previewUnit2 = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
					previewUnit2.DamageChangePercent -= _addPercent;
				}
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
