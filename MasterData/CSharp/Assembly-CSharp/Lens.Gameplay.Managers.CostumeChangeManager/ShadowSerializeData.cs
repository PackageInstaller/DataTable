using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class ShadowSerializeData
{
	public Vector3 centerOffset = new Vector3(0f, 1f, 0f);

	public float shadowHalfLength = 1.5f;

	[Range(0f, 100f)]
	public int priority;

	public bool enableShadow = true;

	public bool enableSelfShadow;

	public Bounds characterBounds;

	public bool canFrustumCull = true;

	public void Reset()
	{
		centerOffset = new Vector3(0f, 1f, 0f);
		priority = 0;
		canFrustumCull = true;
	}
}
