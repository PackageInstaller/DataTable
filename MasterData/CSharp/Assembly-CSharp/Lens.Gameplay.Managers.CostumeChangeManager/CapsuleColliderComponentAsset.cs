using System;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class CapsuleColliderComponentAsset : ColliderComponentAsset
{
	public Vector3 center;

	public MagicaCapsuleCollider.Axis axis;

	public float length;

	public float startRadius;

	public float endRadius;
}
