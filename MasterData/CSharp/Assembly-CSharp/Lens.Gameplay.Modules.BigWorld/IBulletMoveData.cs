using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IBulletMoveData
{
	float surroundRadius { get; }

	Vector3 surroundOffset { get; }

	string surroundBoneName { get; }

	bool bornToSurroundDir { get; }

	BulletConfig.ESurroundRotationType surroundRotationType { get; }

	Quaternion initMoveRotation { get; }

	BulletConfig.ESurroundRotationDir surroundRotationDir { get; }

	BulletConfig.ESurroundTargetType surroundTargetType { get; }

	BulletConfig.ESurroundCenterType surroundCenterType { get; }

	Vector3 curRotationAxis { get; }

	float curG { get; }

	float minParabolaHeight { get; }

	float curStartRotateSpeed { get; }

	float curRotateAcceleratedSpeed { get; }

	EBulletTargetType curBulletTargetType { get; }

	EBulletMoveType curBulletMoveType { get; }

	float curCaptureDistance { get; }

	bool keepHorizontal { get; }

	Vector3 bornDir { get; }

	Quaternion bornRotation { get; }

	Vector3 bornPosition { get; }

	Vector3 targetOffset { get; }

	Vector3 targetEur { get; }

	Vector3 curDir { get; }

	Vector3 curPos { get; }

	float lockRange { get; }

	float parabolaHeight { get; }

	float surroundEnterTrackSpeed { get; }

	Vector3 shooterOffset { get; }

	float curMoveLifeTime { get; }

	float maxTransferdistance { get; }

	float decoyTargetDistance { get; }

	BulletConfig.EBulletTransformTargetType bulletTransformTargetType { get; }

	BulletConfig.EBulletRotateTargetType bulletRotateTargetType { get; }

	BulletAdGroundParameter.EAdhereGroundType adhereGroundType { get; }

	float groundHeightUpRange { get; }

	float groundHeightDownRange { get; }

	float groundHeight { get; }

	float allowGroundHeightDifference { get; }

	float adhereToTheGroundVecSpeed { get; }

	bool forceAdGroundIgnoreRot { get; }

	bool baseShooter { get; }

	bool forceToDecoyTarget { get; }

	Quaternion curRotation { get; }

	Vector3 followOffset { get; }

	Vector3 followRotation { get; }

	float curSpeed(float _time);

	float curAngularSpeed(float _time);

	bool GetShootOwnerBonePos(string boneName, out Matrix4x4 localToWorld);

	bool GetOwnerBonePos(string boneName, out Matrix4x4 localToWorld);
}
