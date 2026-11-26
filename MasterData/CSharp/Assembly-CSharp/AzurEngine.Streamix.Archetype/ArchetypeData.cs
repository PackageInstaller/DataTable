using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.Streamix.Archetype;

public abstract class ArchetypeData
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("ArchetypeData");

	public Bounds LocalBounds;

	private readonly HashSet<int> m_Referencers = new HashSet<int>();

	public int ArchetypeId { get; private set; }

	public string Name { get; private set; }

	public int LodCount { get; private set; }

	public int RefCount => m_Referencers.Count;

	public int InstCount { get; private set; }

	public ArchetypeData(int archetypeId, string name, int lodCount, in Bounds localBounds)
	{
		ArchetypeId = archetypeId;
		Name = name;
		LocalBounds = NormalizeBounds(in localBounds);
		LodCount = lodCount;
		InstCount = 0;
	}

	private static Bounds NormalizeBounds(in Bounds bounds)
	{
		Bounds result = bounds;
		Vector3 extents = result.extents;
		extents.x = Mathf.Abs(extents.x);
		extents.y = Mathf.Abs(extents.y);
		extents.z = Mathf.Abs(extents.z);
		result.extents = extents;
		return result;
	}

	public void AddRef(int referencerId)
	{
		if (!m_Referencers.Add(referencerId))
		{
			sLog.Warn("referencerId {0} already exists for archetype '{1}' (id={2})", referencerId, Name, ArchetypeId);
		}
	}

	public void RemoveRef(int referencerId)
	{
		if (!m_Referencers.Remove(referencerId))
		{
			sLog.Warn("referencerId {0} not found for archetype '{1}' (id={2})", referencerId, Name, ArchetypeId);
		}
	}

	public void IncrementInstCount()
	{
		InstCount++;
	}

	public void DecrementInstCount()
	{
		InstCount--;
		if (InstCount < 0)
		{
			sLog.Error("InstanceCount went negative ({0}) for archetype '{1}' (id={2}). Possible double-unregister.", InstCount, Name, ArchetypeId);
		}
	}

	public abstract bool ShouldDraw();

	public virtual void Dispose()
	{
		InstCount = 0;
		m_Referencers.Clear();
	}
}
