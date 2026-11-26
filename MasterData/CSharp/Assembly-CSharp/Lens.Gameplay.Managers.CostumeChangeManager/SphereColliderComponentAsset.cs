using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class SphereColliderComponentAsset : ColliderComponentAsset
{
	public Vector3 center;

	public float radius;
}
