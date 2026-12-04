using System;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
internal struct InstanceDefinitionData
{
	public int DefinitionId;

	public Vector3 LocalBoundsCenter;

	public Vector3 LocalBoundsExtents;

	public int RenderPartStart;

	public int RenderPartCount;

	public int ObbStart;

	public int ObbCount;

	public int SphereStart;

	public int SphereCount;
}
