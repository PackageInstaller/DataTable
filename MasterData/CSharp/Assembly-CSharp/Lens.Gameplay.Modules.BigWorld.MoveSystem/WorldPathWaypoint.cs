using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

[Serializable]
public struct WorldPathWaypoint
{
	public const float DefaultJumpHeight = 0.5f;

	public const float DefaultGravity = 0.5f;

	public Vector3 Position;

	public EWorldPathSegmentType IncomingSegmentType;

	[ShowIf("IncomingSegmentType", 1, false)]
	public float JumpHeight;

	[ShowIf("IncomingSegmentType", 1, false)]
	public float Gravity;

	public static WorldPathWaypoint NavMesh(Vector3 position)
	{
		return new WorldPathWaypoint
		{
			Position = position,
			IncomingSegmentType = EWorldPathSegmentType.NavMesh
		};
	}

	public static WorldPathWaypoint Jump(Vector3 position, float jumpHeight = 0.5f, float gravity = 0.5f)
	{
		return new WorldPathWaypoint
		{
			Position = position,
			IncomingSegmentType = EWorldPathSegmentType.Jump,
			JumpHeight = jumpHeight,
			Gravity = gravity
		};
	}

	internal bool HasValidJumpSettings()
	{
		if (float.IsFinite(JumpHeight) && JumpHeight > 0f && float.IsFinite(Gravity))
		{
			return Gravity > 0f;
		}
		return false;
	}
}
