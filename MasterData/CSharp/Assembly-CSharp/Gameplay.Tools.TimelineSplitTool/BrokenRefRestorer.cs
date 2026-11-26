using System;
using System.Collections.Generic;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Gameplay.Tools.TimelineSplitTool;

public static class BrokenRefRestorer
{
	public static void RestoreAll(Transform baseRoot, BrokenRefData data)
	{
		if (!(baseRoot == null) && data != null)
		{
			if (data.smrRefs != null && data.smrRefs.Count > 0)
			{
				RestoreSkinnedMeshRefs(baseRoot, data.smrRefs);
			}
			if (data.followTargetRefs != null && data.followTargetRefs.Count > 0)
			{
				RestoreFollowTargetRefs(baseRoot, data.followTargetRefs);
			}
			if (data.shadowSetterRefs != null && data.shadowSetterRefs.Count > 0)
			{
				RestoreCharacterShadowRefs(baseRoot, data.shadowSetterRefs);
			}
			if (data.followTargetListRefs != null && data.followTargetListRefs.Count > 0)
			{
				RestoreFollowTargetListRefs(baseRoot, data.followTargetListRefs);
			}
		}
	}

	private static void RestoreSkinnedMeshRefs(Transform baseRoot, List<SkinnedMeshRefRecord> records)
	{
		foreach (SkinnedMeshRefRecord record in records)
		{
			Transform transform = (string.IsNullOrEmpty(record.componentPath) ? baseRoot : baseRoot.Find(record.componentPath));
			if (transform == null)
			{
				continue;
			}
			SkinnedMeshRenderer component = transform.GetComponent<SkinnedMeshRenderer>();
			if (component == null)
			{
				continue;
			}
			if (!string.IsNullOrEmpty(record.rootBonePath))
			{
				Transform transform2 = baseRoot.Find(record.rootBonePath);
				if (transform2 != null)
				{
					component.rootBone = transform2;
				}
			}
			if (record.bonePaths == null || record.bonePaths.Count <= 0)
			{
				continue;
			}
			Transform[] bones = component.bones;
			Transform[] array = new Transform[Mathf.Max(record.bonePaths.Count, bones?.Length ?? 0)];
			if (bones != null)
			{
				Array.Copy(bones, array, bones.Length);
			}
			for (int i = 0; i < record.bonePaths.Count; i++)
			{
				if (!string.IsNullOrEmpty(record.bonePaths.get_Item(i)))
				{
					Transform transform3 = baseRoot.Find(record.bonePaths.get_Item(i));
					if (transform3 != null && i < array.Length)
					{
						array[i] = transform3;
					}
					else
					{
						_ = transform3 == null;
					}
				}
			}
			component.bones = array;
		}
	}

	private static void RestoreFollowTargetRefs(Transform baseRoot, List<FollowTargetRefRecord> records)
	{
		foreach (FollowTargetRefRecord record in records)
		{
			Transform transform = (string.IsNullOrEmpty(record.componentPath) ? baseRoot : baseRoot.Find(record.componentPath));
			if (transform == null)
			{
				continue;
			}
			FollowTarget component = transform.GetComponent<FollowTarget>();
			if (!(component == null))
			{
				Transform transform2 = baseRoot.Find(record.targetPath);
				if (transform2 != null)
				{
					component.target = transform2;
				}
			}
		}
	}

	private static void RestoreCharacterShadowRefs(Transform baseRoot, List<CharacterShadowRefRecord> records)
	{
		foreach (CharacterShadowRefRecord record in records)
		{
			Transform transform = (string.IsNullOrEmpty(record.componentPath) ? baseRoot : baseRoot.Find(record.componentPath));
			if (transform == null)
			{
				continue;
			}
			CharacterShadowReceiveSetter component = transform.GetComponent<CharacterShadowReceiveSetter>();
			if (component == null || record.entries == null)
			{
				continue;
			}
			foreach (CharacterShadowEntry entry in record.entries)
			{
				Transform transform2 = baseRoot.Find(entry.targetPath);
				if (transform2 != null && entry.index >= 0 && entry.index < component.characterList.Count)
				{
					component.characterList.set_Item(entry.index, transform2.gameObject);
				}
				else
				{
					_ = transform2 == null;
				}
			}
		}
	}

	private static void RestoreFollowTargetListRefs(Transform baseRoot, List<FollowTargetListRefRecord> records)
	{
		foreach (FollowTargetListRefRecord record in records)
		{
			Transform transform = (string.IsNullOrEmpty(record.componentPath) ? baseRoot : baseRoot.Find(record.componentPath));
			if (transform == null)
			{
				continue;
			}
			FollowTargetList component = transform.GetComponent<FollowTargetList>();
			if (component == null || record.entries == null)
			{
				continue;
			}
			foreach (FollowTargetListEntry entry in record.entries)
			{
				Transform transform2 = baseRoot.Find(entry.targetPath);
				if (transform2 != null && entry.index >= 0 && entry.index < component.targets.Length)
				{
					component.targets[entry.index] = transform2;
				}
				else
				{
					_ = transform2 == null;
				}
			}
		}
	}
}
