using System.Collections.Generic;

namespace CustomGamePlay;

public class InteractsConfig : IGameCfgScene
{
	public List<InteractSingalConfig> m_InteractsConfig = new List<InteractSingalConfig>();

	public EModuleCfgType ModuleCfgType => EModuleCfgType.Interact;
}
