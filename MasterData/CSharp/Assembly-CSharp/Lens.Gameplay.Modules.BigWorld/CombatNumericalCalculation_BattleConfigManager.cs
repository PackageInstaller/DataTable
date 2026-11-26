using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class CombatNumericalCalculation_BattleConfigManager : IBattleConfigManager
{
	public float GetMiscellaneous()
	{
		return BattleConfigManager.Data.miscellaneous;
	}

	public float GetWeaknessRatio(int hitLocationType, int unitConfigId)
	{
		return BattleConfigManager.GetWeaknessRatio((PreciseCollisionType)hitLocationType, unitConfigId);
	}
}
