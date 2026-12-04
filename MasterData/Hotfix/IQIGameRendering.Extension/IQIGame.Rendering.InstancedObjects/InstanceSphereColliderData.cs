using System;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
internal struct InstanceSphereColliderData
{
	public Vector3 Center;

	public float Radius;

	public int Layer;

	public int ColliderIndex;
}
