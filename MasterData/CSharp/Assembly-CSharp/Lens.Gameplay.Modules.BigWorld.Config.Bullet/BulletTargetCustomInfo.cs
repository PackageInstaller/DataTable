using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Serializable]
public class BulletTargetCustomInfo
{
	public EBulletTargetLocateType bulletTargetLocateType;

	public EBulletTargetRotateType bulletTargetRotateType;

	public Vector3 bulletTargetPosition;

	public string bulletTargetLocationID;
}
