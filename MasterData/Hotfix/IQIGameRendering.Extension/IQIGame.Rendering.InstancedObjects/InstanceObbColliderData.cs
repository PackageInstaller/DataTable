using System;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
internal struct InstanceObbColliderData
{
	public Vector3 Center;

	public Vector3 HalfAxisX;

	public Vector3 HalfAxisY;

	public Vector3 HalfAxisZ;

	public int Layer;

	public int ColliderIndex;
}
