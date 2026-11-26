using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class ColliderInfo2
{
	public byte eventNameEnterIndex = byte.MaxValue;

	public byte eventNameExitIndex = byte.MaxValue;

	public byte auxBusNameEnterIndex = byte.MaxValue;

	public byte auxBusNameExitIndex = byte.MaxValue;

	public byte groupNameEnterIndex = byte.MaxValue;

	public byte groupNameExitIndex = byte.MaxValue;

	public byte stateNameEnterIndex = byte.MaxValue;

	public byte stateNameExitIndex = byte.MaxValue;

	public byte soundNameIndex = byte.MaxValue;

	public EColliderType colliderType = EColliderType.Mesh;

	public byte direction;

	public EColliderDefinitionType colliderCategory = EColliderDefinitionType.Default;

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

	public int[] lodMeshes;

	public bool isTerrain
	{
		get
		{
			return (attribBits & 1) != 0;
		}
		set
		{
			attribBits = (value ? (attribBits | 1) : (attribBits & 0xFFFFFFFEu));
		}
	}

	public bool convex
	{
		get
		{
			return (attribBits & 2) != 0;
		}
		set
		{
			attribBits = (value ? (attribBits | 2) : (attribBits & 0xFFFFFFFDu));
		}
	}

	public bool isTrigger
	{
		get
		{
			return (attribBits & 4) != 0;
		}
		set
		{
			attribBits = (value ? (attribBits | 4) : (attribBits & 0xFFFFFFFBu));
		}
	}
}
