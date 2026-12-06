using System.Collections.Generic;

public class Skill45245 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _dynamicId);
		for (int i = 0; i < allAliveUnitByTypeWithoutSelf.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByTypeWithoutSelf.get_Item(i);
			if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Air) && baseUnitCtrl.model.ArmySpecify == ArmySpecify.Heavy)
			{
				RawAddBuffCommand.CreateAndExcute(performData, _unit, baseUnitCtrl, _skill.skBase.BuffData.get_Item(0));
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId && beforeDamageParam.Target.model.ArmySpecify != ArmySpecify.Light && beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Air) && beforeDamageParam.Type != DamageType.AttackBackDamage && beforeDamageParam.Type != DamageType.RecoverHp && beforeDamageParam.Type != DamageType.RecoverArmor && beforeDamageParam.Type != DamageType.SkillRecover && beforeDamageParam.Type != DamageType.NormalRecover)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId);
			previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(1));
			previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(2));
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

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
