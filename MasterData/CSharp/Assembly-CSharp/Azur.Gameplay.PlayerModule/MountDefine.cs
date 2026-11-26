using Azur.Gameplay.Table;

namespace Azur.Gameplay.PlayerModule;

public static class MountDefine
{
	public static uint MAX_ROULETTE_COUNT = 8u;

	public static int SpeedAttrId = 35;

	public static double MOUNT_CD_TIME => (double)TDGameTable.QueryInt(ConstType.SCAN_MOUNT_CD, 50000) * 0.0001;
}
