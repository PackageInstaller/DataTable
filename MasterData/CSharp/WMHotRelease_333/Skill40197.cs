using System.Collections.Generic;

public class Skill40197 : PassiveSkillCtrl
{
	public int _addToBeHurtPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addToBeHurtPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		if (_addToBeHurtPercent != 0)
		{
			BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
			if (!UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, beforeDamageParam.Target.model.unitForce) && beforeDamageParam.Target.model.ArmySpecify == ArmySpecify.Heavy && beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Land))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent += _addToBeHurtPercent;
			}
		}
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			if ((allAliveUnitByType.get_Item(i).model.ArmySpecify != ArmySpecify.Light && allAliveUnitByType.get_Item(i).model.ArmySpecify != ArmySpecify.Medium) || !allAliveUnitByType.get_Item(i).model.ArmyTypes.Contains(ArmyType.Land))
			{
				continue;
			}
			foreach (StatusData buffDatum in _skill.skBase.BuffData)
			{
				RawAddBuffCommand.CreateAndExcute(performData, null, allAliveUnitByType.get_Item(i), buffDatum);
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
