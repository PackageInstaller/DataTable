using UnityEngine;

public class Skill45247 : PassiveSkillCtrl
{
	private int _percent;

	private int _repairPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_repairPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 59);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			int num = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.Destroy) * _percent) * 0.01f);
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num;
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (DamageHelper.CheckIsActiveDamage(onAfterDamageEventParam.damageType) && onAfterDamageEventParam.attacker.model.dynamicId == _dynamicId)
		{
			int num = _repairPercent;
			if (onAfterDamageEventParam.target.model.IsDead)
			{
				num = _repairPercent * 2;
			}
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * num) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, _unit, value, onlyArmor: true);
			RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(1).Id);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
