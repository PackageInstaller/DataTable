using System.Collections.Generic;

namespace CustomGamePlay;

public class ScenePlayerConfig : IGameCfgScene
{
	public List<SingalPlayerConfig> m_PlayerConfig = new List<SingalPlayerConfig>();

	public EModuleCfgType ModuleCfgType => EModuleCfgType.Pawn;
}
