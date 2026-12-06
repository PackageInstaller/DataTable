using System.Collections.Generic;

public class Skill40090 : PassiveSkillCtrl
{
	public override void Start(PerformData performData)
	{
		base.Start(performData);
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _unit.model.dynamicId);
		if (allAliveUnitByTypeWithoutSelf.Count == 0)
		{
			return;
		}
		int count = _skill.skBase.BuffData.Count;
		for (int i = 0; i < count; i++)
		{
			StatusData status = _skill.skBase.BuffData.get_Item(i);
			for (int j = 0; j < allAliveUnitByTypeWithoutSelf.Count; j++)
			{
				RawAddBuffCommand.CreateAndExcute(performData, _unit, allAliveUnitByTypeWithoutSelf.get_Item(j), status);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _unit.model.dynamicId);
		if (allAliveUnitByTypeWithoutSelf.Count == 0)
		{
			return;
		}
		int count = _skill.skBase.BuffData.Count;
		for (int i = 0; i < count; i++)
		{
			StatusData statusData = _skill.skBase.BuffData.get_Item(i);
			for (int j = 0; j < allAliveUnitByTypeWithoutSelf.Count; j++)
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, allAliveUnitByTypeWithoutSelf.get_Item(j), null, statusData.Id);
			}
		}
	}

	public override void OnContinue(PerformData performData)
	{
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _unit.model.dynamicId);
		if (allAliveUnitByTypeWithoutSelf.Count == 0)
		{
			return;
		}
		int count = _skill.skBase.BuffData.Count;
		for (int i = 0; i < count; i++)
		{
			StatusData status = _skill.skBase.BuffData.get_Item(i);
			for (int j = 0; j < allAliveUnitByTypeWithoutSelf.Count; j++)
			{
				RawAddBuffCommand.CreateAndExcute(performData, _unit, allAliveUnitByTypeWithoutSelf.get_Item(j), status);
			}
		}
	}
}
