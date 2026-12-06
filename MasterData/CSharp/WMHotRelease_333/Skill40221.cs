using UnityEngine;

public class Skill40221 : PassiveSkillCtrl
{
	private int _subArmorPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_subArmorPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		foreach (StatusData buffDatum in _skill.skBase.BuffData)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, buffDatum);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == _dynamicId && (int)_unit.model.Armor >= (int)_unit.model.MaxArmor)
		{
			int num = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _subArmorPercent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(beforeDamageParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.Armor, -num);
			RefreshHpBarData.RawRefreshHpBar(beforeDamageParam.PerformData, _unit);
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.IsImmune = true;
			RawAddBuffCommand.CreateAndExcute(beforeDamageParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(2));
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
