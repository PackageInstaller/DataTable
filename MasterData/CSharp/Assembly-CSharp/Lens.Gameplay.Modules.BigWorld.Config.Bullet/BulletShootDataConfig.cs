using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Serializable]
public class BulletShootDataConfig
{
	public EBulletShootLookAtType lookAtType;

	public bool buildLink;

	public int linkBulletId;

	public Vector3 shootOffset;

	public Vector3 shootDir;

	public bool ignoreScale;

	public bool worldCenter;

	public string boneName;

	public bool bindBone;

	public bool followBinePos = true;

	public bool horizontalY;

	public bool followBindRot;

	public bool isBakeBones;

	public Vector3 boneOffsetPosition;

	public Quaternion boneOffsetRotation;

	public List<BulletBornConfig> bullets;

	public int bulletCount;

	public EShotLayoutType shotLayoutType;

	public EPositionType positionType;

	public string recordPositionIndex;

	public float horDistance = 0.1f;

	public float radius;

	public float angle;

	public float bulletCircleAngle = 20f;

	public bool isLocalRotation;

	public RingShootDataConfig ringShootDataConfig;
}
