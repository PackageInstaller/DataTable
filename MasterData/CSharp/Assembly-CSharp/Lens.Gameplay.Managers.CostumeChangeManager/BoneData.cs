using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class BoneData
{
	public string boneName;

	public int boneHash;

	public int parentHash;

	public Vector3 localPosition;

	public Vector3 localEulerAngles;

	public Vector3 localScale;

	public BoneData(Transform transform, int nameHash, int parentHash)
	{
		localPosition = transform.localPosition;
		localEulerAngles = transform.localEulerAngles;
		localScale = transform.localScale;
		boneName = transform.name;
		boneHash = nameHash;
		this.parentHash = parentHash;
	}

	public BoneData(string boneName, int boneHash, int parentHash)
	{
		this.boneName = boneName;
		this.boneHash = boneHash;
		this.parentHash = parentHash;
		localPosition = Vector3.zero;
		localEulerAngles = Vector3.zero;
		localScale = Vector3.one;
	}
}
