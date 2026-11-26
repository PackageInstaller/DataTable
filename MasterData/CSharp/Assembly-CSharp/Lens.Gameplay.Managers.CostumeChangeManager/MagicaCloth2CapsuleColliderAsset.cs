using System;
using MagicaCloth2;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaCloth2CapsuleColliderAsset : MagicaCloth2ColliderAsset
{
	[Header("胶囊碰撞器参数")]
	public MagicaCapsuleCollider.Direction direction;

	public float length = 0.2f;

	public float startRadius = 0.1f;

	public float endRadius = 0.1f;

	[Header("胶囊碰撞器选项")]
	public bool reverseDirection;

	public bool radiusSeparation;

	public bool alignedOnCenter = true;
}
