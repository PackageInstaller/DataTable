using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public static class LevelShareEntityUtil
{
	public static float GetEntityRotateSpeed(this CfgPhysicalEntity cfgEntity)
	{
		float num = cfgEntity.RotationTime.MillisecToSec();
		return 90f / num;
	}
}
