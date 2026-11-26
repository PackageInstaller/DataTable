using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct BulletBornInfo
{
	public Vector3 bornPosition;

	public Vector3 bornDir;

	public int bulletId;

	public int shotIndex;

	public int linkGroupId;

	public int linkTargetCount;

	public Quaternion bornRotation;

	public Matrix4x4 bornShootMatrix;

	public Matrix4x4 bornShootOwnerMatrix;

	public BulletShootManager.BulletSourceInfo sourceInfo;

	public int shootTargetEntityId;

	public bool isLogicVisualDivide;

	public Vector3 visualBornPosition;
}
