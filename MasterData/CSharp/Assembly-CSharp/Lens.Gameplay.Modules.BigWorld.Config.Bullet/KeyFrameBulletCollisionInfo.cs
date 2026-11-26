using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Serializable]
public struct KeyFrameBulletCollisionInfo
{
	public float radius;

	public float innerRadius;

	public float height;

	public Vector3 collisionSize;

	public Vector3 dir;

	public float angle;

	public Vector3 offset;

	public int time;
}
