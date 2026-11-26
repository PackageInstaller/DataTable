using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline.PrefabBrush;

public class PatchData : ScriptableObject
{
	public List<PatchGroup> groups;

	public PatchGroup GetGroup(Unit unit)
	{
		return GetGroup(unit.prefab, createIfMissing: true);
	}

	public PatchGroup GetGroup(GameObject prefab, bool createIfMissing)
	{
		foreach (PatchGroup group in groups)
		{
			if (group.prefab == prefab)
			{
				return group;
			}
		}
		if (createIfMissing)
		{
			PatchGroup patchGroup = new PatchGroup
			{
				prefab = prefab,
				objects = new List<PatchObject>()
			};
			groups.Add(patchGroup);
			return patchGroup;
		}
		return null;
	}

	public void RemoveGroup(Unit unit)
	{
		for (int num = groups.Count - 1; num >= 0; num--)
		{
			if (groups.get_Item(num).prefab == unit.prefab)
			{
				groups.RemoveAt(num);
				break;
			}
		}
	}
}
