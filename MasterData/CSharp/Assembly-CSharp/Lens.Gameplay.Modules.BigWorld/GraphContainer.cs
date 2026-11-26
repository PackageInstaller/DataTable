using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class GraphContainer
{
	private List<GraphOwner> m_graphOwners = new List<GraphOwner>();

	public void AddGraphOwner(GraphOwner graphOwner)
	{
		if (m_graphOwners == null)
		{
			m_graphOwners = new List<GraphOwner>();
		}
		m_graphOwners.Add(graphOwner);
	}

	public void Reset()
	{
		m_graphOwners.Clear();
	}
}
