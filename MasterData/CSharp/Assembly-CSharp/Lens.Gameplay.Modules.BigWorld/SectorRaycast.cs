using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Obsolete("弃用了,使用SectorRaycastInfo")]
public struct SectorRaycast
{
	public Vector3 center;

	public float radius;

	public Vector3 dir;

	public float angle;
}
