using System.Collections.Generic;

namespace BlackJack.ProjectU.Drama;

public class DramaSpineManager : Singleton<DramaSpineManager>
{
	public List<DramaSpineContainer> m_containers;

	protected override void Init()
	{
		m_containers = new List<DramaSpineContainer>();
	}

	public void AddContainer(DramaSpineContainer _1)
	{
		m_containers.Add(_1);
	}

	public void RemoveContainer(DramaSpineContainer _1)
	{
		m_containers.Remove(_1);
	}

	public DramaSpineContainer GetContainer(int _1)
	{
		foreach (DramaSpineContainer container in m_containers)
		{
			if (container.DramaSpineId == _1)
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
