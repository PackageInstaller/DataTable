using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WorldInfo
{
	public int m_id;

	public int m_playerStayWayPointId;

	public ConfigDataWorldMapInfo m_config;

	public WorldInfo(int p1)
	{
		m_id = p1;
		m_config = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		m_playerStayWayPointId = m_config.StartWayPoint;
	}
}
