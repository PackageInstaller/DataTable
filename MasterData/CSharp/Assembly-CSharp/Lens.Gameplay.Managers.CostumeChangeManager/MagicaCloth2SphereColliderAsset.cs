using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaCloth2SphereColliderAsset : MagicaCloth2ColliderAsset
{
	[Header("球形碰撞器参数")]
	public float radius = 0.1f;
}
