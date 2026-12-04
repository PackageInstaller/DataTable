using System.Collections.Generic;

namespace CustomGamePlay;

public class DriftPlatformConfigCollector : IGameCfgScene
{
	public List<SingleDriftPlatformConfig> Configs = new List<SingleDriftPlatformConfig>();

	public EModuleCfgType ModuleCfgType => EModuleCfgType.DriftPlatform;
}
