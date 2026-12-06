using UnityEngine;

public class LandAntiAirGunPassiveSkill : PassiveSkillCtrl
{
	private int _addCausalPercent;

	private int _addDamagePercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addCausalPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addDamagePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type) && beforeDamageParam.AttackerId == _dynamicId && beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Air))
		{
			int num = Mathf.FloorToInt((int)_unit.model.Causal * _addCausalPercent);
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.AttributeDic.get_Item(AttributeType.FireCtrl) += num;
			previewUnit.DamageChangePercent += _addDamagePercent;
		}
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
