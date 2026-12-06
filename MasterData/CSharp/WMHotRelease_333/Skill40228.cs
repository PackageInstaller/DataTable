public class Skill40228 : PassiveSkillCtrl
{
	private int _addDamagePercent = 10;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addDamagePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if ((beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.SkillDamage) || beforeDamageParam.AttackerId == -1 || !beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Air))
		{
			return;
		}
		BaseUnitCtrl unit = _unit;
		if (beforeDamageParam.AttackerId != _dynamicId)
		{
			unit = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
			if (unit == null || _unit.model.IsEnemyForce(unit.model) || unit.model.ArmySpecify != ArmySpecify.Light || unit.model.ArmySoldier != ArmySoldier.LandAntiAirGun)
			{
				return;
			}
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		previewUnit.AttributeDic.get_Item(AttributeType.FireCtrl) += previewUnit.AttributeDic.get_Item(AttributeType.FireCtrl);
		previewUnit.DamageChangePercent += _addDamagePercent;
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
