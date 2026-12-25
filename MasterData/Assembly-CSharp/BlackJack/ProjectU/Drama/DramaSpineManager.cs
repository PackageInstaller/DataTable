using System.Collections.Generic;

namespace BlackJack.ProjectU.Drama;

public class DramaSpineManager : Singleton<DramaSpineManager>
{
	public List<DramaSpineContainer> m_containers;

	protected override void Init()
	{
		m_containers = new List<DramaSpineContainer>();
	}

	public void AddContainer(DramaSpineContainer p1)
	{
		m_containers.Add(p1);
	}

	public void RemoveContainer(DramaSpineContainer p1)
	{
		m_containers.Remove(p1);
	}

	public DramaSpineContainer GetContainer(int p1)
	{
		foreach (DramaSpineContainer container in m_containers)
		{
			if (container.DramaSpineId == p1)
			{
				return container;
			}
		}
		return null;
	}

	public void RefreshAllContainersData()
	{
		foreach (DramaSpineContainer container in m_containers)
		{
			container.RefreshData();
		}
	}
}
