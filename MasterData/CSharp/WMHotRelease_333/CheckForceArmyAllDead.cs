using System.Collections.Generic;

public class CheckForceArmyAllDead
{
	private bool _exceptBlock;

	public CheckForceArmyAllDead(bool exceptBlock = true)
	{
		_exceptBlock = exceptBlock;
	}

	public bool CheckArmyAllDead(int corpsIndex)
	{
		foreach (KeyValuePair<int, BaseUnitModel> dicUnitModel in UnitManager.Inst.DicUnitModels)
		{
			if (dicUnitModel.Value.unitForcesData.corpsIndex == corpsIndex && !dicUnitModel.Value.IsDead)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckGroupArmyAllDead(int group)
	{
		foreach (KeyValuePair<int, BaseUnitModel> dicUnitModel in UnitManager.Inst.DicUnitModels)
		{
			if (dicUnitModel.Value.counterGroupdId == group && !dicUnitModel.Value.IsDead)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckArmyAllDead(UnitForces force)
	{
		foreach (KeyValuePair<int, BaseUnitModel> dicUnitModel in UnitManager.Inst.DicUnitModels)
		{
			if (dicUnitModel.Value.unitForce != force || dicUnitModel.Value.IsDead || NeedSkipCheck(dicUnitModel.Value))
			{
				continue;
			}
			return false;
		}
		return true;
	}

	private bool NeedSkipCheck(BaseUnitModel model)
	{
		if (_exceptBlock && model.isBlock)
		{
			return true;
		}
		if (model.isOriginNeutral)
		{
			return true;
		}
		return false;
	}
}
