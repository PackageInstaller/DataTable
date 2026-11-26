using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class BoneSerializeData
{
	public bool isUpdateBone = true;

	public BoneTransformHashList boneMap = new BoneTransformHashList();

	public UnityEvent<BiologyAvatar, bool> boneUpdatedEvent = new UnityEvent<BiologyAvatar, bool>();

	public Transform globalRoot => GetBone(BoneInfo.GLOBAL.hash);

	public Transform rootRecordRoot => GetBone(BoneInfo.ROOT_RECORD.hash);

	public Transform headRoot => GetBone(BoneInfo.HEAD.hash);

	public Transform hipsRoot => GetBone(BoneInfo.HIPS.hash);

	public Transform GetBone(int boneHash)
	{
		if (boneHash != 0 && boneMap.TryGetValue(boneHash, out var value))
		{
			return value.transform;
		}
		return null;
	}

	public void GetAllBonesNoAlloc(List<Transform> trans)
	{
		trans.Clear();
		if (trans.Capacity < boneMap.Count)
		{
			trans.Capacity = Math.Max(Math.Max(boneMap.Count, trans.Capacity << 1), 4);
		}
		foreach (BoneTransform value in boneMap.Values)
		{
			trans.Add(value.transform);
		}
	}

	public bool FindBonesNoAlloc(int[] boneHashes, out Transform[] trans)
	{
		trans = new Transform[boneHashes.Length];
		for (int i = 0; i < boneHashes.Length; i++)
		{
			if (boneMap.TryGetValue(boneHashes[i], out var value))
			{
				if ((bool)value.transform)
				{
					trans[i] = value.transform;
					continue;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	public Transform GetBoneByIndex(int index)
	{
		if (boneMap.TryGetValueByIndex(index, out var value))
		{
			return value.transform;
		}
		return null;
	}

	public void Reset()
	{
		boneMap.Clear();
	}
}
