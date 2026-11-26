namespace Lens.Framework.Utility;

public interface IBattleConfigManager
{
	float GetMiscellaneous();

	float GetWeaknessRatio(int hitLocationType, int unitConfigId);
}
