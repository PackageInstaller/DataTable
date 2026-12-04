using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public class LevelRegionPackConfig
{
	public LevelGamePlayConfig gamePlayConfig { get; set; }

	public CfgRegionInstance cfgRegionInstance { get; set; }

	public CfgScene cfgScene { get; set; }
}
