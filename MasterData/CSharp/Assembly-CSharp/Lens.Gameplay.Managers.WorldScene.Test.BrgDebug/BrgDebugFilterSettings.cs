using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.BrgDebug;

[Serializable]
public class BrgDebugFilterSettings
{
	[Header("距离")]
	public bool ByRange;

	public float Range;

	[Header("射线")]
	public bool RefreshRay;

	public bool ByRay;

	public float RayRadius;

	public Vector3 Origin = Vector3.zero;

	public Vector3 Direction = Vector3.forward;
}
