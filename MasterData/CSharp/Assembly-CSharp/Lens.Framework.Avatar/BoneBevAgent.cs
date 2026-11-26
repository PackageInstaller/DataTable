using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Framework.Avatar;

public class BoneBevAgent : IBevAgent, IAvatarAgent, IClass
{
	private Lens.Gameplay.Modules.BigWorld.BoneTransformHashList m_boneMap;

	public IAvatar avatar { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public Lens.Gameplay.Modules.BigWorld.BoneTransformHashList boneMap => m_boneMap ?? (m_boneMap = RefreshBoneMap());

	public Transform globalRoot => GetBone(BoneInfo.GLOBAL.hash);

	public Transform rootRecordRoot => GetBone(BoneInfo.ROOT_RECORD.hash);

	public Transform headRoot => GetBone(BoneInfo.HEAD.hash);

	public Transform hipsRoot => GetBone(BoneInfo.HIPS.hash);

	public int boneCount => boneMap.Count;

	public void OnInit(IAvatar avatar)
	{
		this.avatar = avatar;
	}

	public void OnReset()
	{
		avatar = null;
		m_boneMap = null;
	}

	public Lens.Gameplay.Modules.BigWorld.BoneTransformHashList RefreshBoneMap()
	{
		Lens.Gameplay.Modules.BigWorld.BoneTransformHashList boneTransformHashList = new Lens.Gameplay.Modules.BigWorld.BoneTransformHashList();
		BiologyAvatar componentInChildren = avatar.gameObject.GetComponentInChildren<BiologyAvatar>();
		if ((bool)componentInChildren)
		{
			foreach (Lens.Gameplay.Managers.CostumeChangeManager.BoneTransform value in componentInChildren.bone.boneMap.Values)
			{
				if ((bool)value.transform)
				{
					Lens.Gameplay.Modules.BigWorld.BoneTransform boneTransform = new Lens.Gameplay.Modules.BigWorld.BoneTransform
					{
						transform = value.transform,
						nameHash = value.nameHash,
						parentHash = value.parentHash
					};
					if (value.isBaseBone)
					{
						boneTransform.type = EBoneType.Base;
					}
					else if (value.isSkinBone)
					{
						boneTransform.type = EBoneType.Skin;
					}
					boneTransformHashList.Add(boneTransform);
				}
			}
		}
		return boneTransformHashList;
	}

	public Transform GetBone(int boneHash)
	{
		if (boneHash != 0 && boneMap.TryGetValue(boneHash, out var value))
		{
			return value.transform;
		}
		return null;
	}

	public Transform GetBoneByIndex(int index)
	{
		if (boneMap.TryGetValueByIndex(index, out var value))
		{
			return value.transform;
		}
		return null;
	}

	public void GetAllBonesNoAlloc(List<Transform> trans)
	{
		trans.Clear();
		foreach (Lens.Gameplay.Modules.BigWorld.BoneTransform value in boneMap.Values)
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
				trans[i] = value.transform;
				continue;
			}
			return false;
		}
		return true;
	}

	public Lens.Gameplay.Modules.BigWorld.BoneTransform GetBoneTransform(int boneHash)
	{
		if (boneHash != 0 && boneMap.TryGetValue(boneHash, out var value))
		{
			return value;
		}
		return null;
	}

	public Lens.Gameplay.Modules.BigWorld.BoneTransform GetBoneTransformByIndex(int index)
	{
		if (boneMap.TryGetValueByIndex(index, out var value))
		{
			return value;
		}
		return null;
	}

	public bool GetAndCreateBaseBone(BoneInfo info, Transform root, out Lens.Gameplay.Modules.BigWorld.BoneTransform boneTransform)
	{
		bool flag = !boneMap.TryGetValue(info.hash, out boneTransform);
		if (flag)
		{
			Transform transform = root.Find(info.name);
			if (!transform)
			{
				transform = BiologyUtility.CreateTransform(info.name);
			}
			boneTransform = AddCustomBone(transform, info.hash, 0, isBase: true);
			transform.Reset(root, isResetScale: true);
		}
		return flag;
	}

	public Lens.Gameplay.Modules.BigWorld.BoneTransform AddCustomBone(Transform trans, int nameHash, int parentHash = 0, bool isBase = false)
	{
		trans.gameObject.layer = avatar.gameObject.layer;
		Transform bone = GetBone(parentHash);
		if ((bool)bone)
		{
			trans.SetParent(bone);
		}
		Lens.Gameplay.Modules.BigWorld.BoneTransform boneTransform = new Lens.Gameplay.Modules.BigWorld.BoneTransform();
		boneTransform.nameHash = nameHash;
		boneTransform.parentHash = parentHash;
		boneTransform.transform = trans;
		if (isBase)
		{
			boneTransform.type = EBoneType.Base;
		}
		boneMap.Add(boneTransform);
		return boneTransform;
	}

	public bool AddBone(BoneData boneData, bool isBaseBone = false, bool isUpdateBonePos = false)
	{
		bool flag = boneMap.TryGetValue(boneData.boneHash, out var value);
		if (!flag)
		{
			if (!boneMap.ContainsKey(boneData.parentHash))
			{
				return false;
			}
			GameObject gameObject = new GameObject(boneData.boneName);
			value = AddCustomBone(gameObject.transform, boneData.boneHash, boneData.parentHash, isBaseBone);
			isUpdateBonePos = true;
		}
		if (isUpdateBonePos)
		{
			Transform transform = value.transform;
			transform.localPosition = boneData.localPosition;
			transform.localEulerAngles = boneData.localEulerAngles;
			transform.localScale = boneData.localScale;
		}
		return !flag;
	}

	public void ClearAdditionBone()
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (Lens.Gameplay.Modules.BigWorld.BoneTransform value in boneMap.Values)
		{
			if (value.type != EBoneType.Base)
			{
				BiologyUtility.DestroyObject(value.transform);
				list.Add(value.nameHash);
			}
		}
		foreach (int item in list)
		{
			boneMap.Remove(item);
		}
		CollectionPool<List<int>, int>.Release(list);
	}
}
