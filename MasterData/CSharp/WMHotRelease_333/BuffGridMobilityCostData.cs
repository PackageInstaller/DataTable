public class BuffGridMobilityCostData
{
	private int _specialCost = 1;

	private UnitForces _casterUnitForces;

	private ArmyType _casterArmyType;

	public int dynamicId;

	public BuffGridMobilityCostData(BaseUnitModel caster, int cost)
	{
		dynamicId = caster.dynamicId;
		_specialCost = cost;
		_casterUnitForces = caster.unitForce;
		_casterArmyType = caster.ArmyTypes.get_Item(0);
	}

	public int GetCost(UnitForces unitForces, ArmyType armyType, bool isDebuff, int targetDynamicId)
	{
		if (isDebuff)
		{
			if (!UnitForcesManager.Inst.IsEnemy(unitForces, _casterUnitForces) || armyType != _casterArmyType)
			{
				return 1;
			}
		}
		else if (targetDynamicId == dynamicId || UnitForcesManager.Inst.IsEnemy(unitForces, _casterUnitForces) || armyType != ArmyType.Land)
		{
			return int.MaxValue;
		}
		return _specialCost;
	}

	public bool IsCaster(BaseUnitModel caster)
	{
		if (caster == null)
		{
			return false;
		}
		return caster.dynamicId == dynamicId;
	}
}
