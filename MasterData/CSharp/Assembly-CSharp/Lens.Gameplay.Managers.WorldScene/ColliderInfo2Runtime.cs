using System.Runtime.InteropServices;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ColliderInfo2Runtime
{
	public byte eventNameEnterIndex;

	public byte eventNameExitIndex;

	public byte auxBusNameEnterIndex;

	public byte auxBusNameExitIndex;

	public byte groupNameEnterIndex;

	public byte groupNameExitIndex;

	public byte stateNameEnterIndex;

	public byte stateNameExitIndex;

	public byte soundNameIndex;

	public EColliderType colliderType;

	public byte direction;

	public EColliderDefinitionType colliderCategory;

	public float radius;

	public float height;

	public int layer;

	public uint attribBits;

	public ECollisionForceBehavior collisionForceBehavior;

	public Vector3 position;

	public Vector3 eulerAngles;

	public Vector3 lossyScale;

	public Vector3 center;

	public Vector3 size;

	public bool isTerrain => (attribBits & 1) != 0;

	public bool convex => (attribBits & 2) != 0;

	public bool isTrigger => (attribBits & 4) != 0;
}
