using System.Collections.Generic;

namespace CustomGamePlay;

public class AISpawnConfig : IGameCfgScene
{
	public List<SceneAIConfig> m_StaticSpawnPoint;

	public List<SceneAIConfig> m_DynamicSpawnPoint;

	public List<SceneAIGroupConfig> m_GroupSpawnPointData;

	public List<SceneAILineConfig> m_LineSpawnPointData;

	public List<SceneSplineDataConfig> m_SplineLineData;

	public List<SceneAIDodgePointConfig> m_AIDodgeData;

	public EModuleCfgType ModuleCfgType => EModuleCfgType.AI;
}
