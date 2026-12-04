using System.Collections.Generic;

namespace CustomGamePlay;

public class CompositeOrganConfigCollector : IGameCfgScene
{
	public List<CompositeOrganSingleConfig> SingleConfigList;

	public EModuleCfgType ModuleCfgType => EModuleCfgType.CompositeOrgan;
}
