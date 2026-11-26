using System.Collections.Generic;

namespace Lens.Gameplay.Home;

public class AOIEntityData
{
	private List<IHomeAOI> m_AllObjects;

	public EAOIEntityType EntityType { get; private set; }

	public EAOIGroupType GroupType { get; private set; }

	public int Priority { get; private set; }

	public int MaxCount { get; private set; }

	public int MaxCountOrig { get; private set; }

	public int TotalCount => m_AllObjects.Count;

	public AOIEntityData(AOIEntityConfig config)
	{
		EntityType = config.EntityType;
		GroupType = config.GroupType;
		Priority = config.Priority;
		MaxCount = config.MaxCount;
		MaxCountOrig = MaxCount;
		m_AllObjects = new List<IHomeAOI>();
	}

	public bool AddObject(IHomeAOI obj)
	{
		if (obj == null || m_AllObjects.Contains(obj))
		{
			return false;
		}
		m_AllObjects.Add(obj);
		return true;
	}

	public bool RemoveObject(IHomeAOI obj)
	{
		if (obj == null)
		{
			return false;
		}
		return m_AllObjects.Remove(obj);
	}

	public void ClearAll()
	{
		m_AllObjects.Clear();
	}

	public List<IHomeAOI> GetAllObjects()
	{
		return new List<IHomeAOI>(m_AllObjects);
	}

	public void SetMaxCount(int maxCount)
	{
		MaxCount = maxCount;
	}
}
