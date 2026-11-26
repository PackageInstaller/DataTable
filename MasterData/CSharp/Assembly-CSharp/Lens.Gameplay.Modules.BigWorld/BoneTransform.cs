using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BoneTransform
{
	public Transform transform;

	public EBoneType type;

	public int nameHash;

	public int parentHash;
}
