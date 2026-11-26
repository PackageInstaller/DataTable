using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class BoneTransform
{
	public bool isBaseBone;

	public Transform transform;

	public bool isSkinBone;

	public int nameHash;

	public int parentHash;
}
