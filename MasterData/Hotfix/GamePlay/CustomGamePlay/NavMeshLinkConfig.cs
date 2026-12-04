using System.Collections.Generic;

namespace CustomGamePlay;

public class NavMeshLinkConfig : IGameCfgScene
{
	public List<NavMeshLinkSingalConfig> m_NavMeshLinkConfig = new List<NavMeshLinkSingalConfig>();

	public EModuleCfgType ModuleCfgType => EModuleCfgType.NavMeshData;
}
