using System.Collections.Generic;

namespace CustomGamePlay;

public class GuideConfig : IGameCfgScene
{
	public string m_flowGraphName;

	public Dictionary<int, List<int>> m_guideRelationList;

	public EModuleCfgType ModuleCfgType => EModuleCfgType.Guide;
}
