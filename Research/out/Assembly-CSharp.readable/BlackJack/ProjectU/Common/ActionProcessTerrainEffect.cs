using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessTerrainEffect : ActionProcess
{
	public int m_effectId;

	public int m_effectInstance;

	public List<GridPosition> m_locations;

	public List<GridPosition> m_directLocations;

	public float m_delayEndTime;

	public ActionProcessTerrainEffect(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_TerrainEffect;
	}
}
