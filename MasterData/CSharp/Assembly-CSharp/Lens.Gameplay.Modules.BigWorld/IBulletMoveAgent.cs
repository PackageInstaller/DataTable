using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IBulletMoveAgent
{
	void SetPosition(Vector3 _position);

	void SetRotation(Quaternion _rotation);

	void SetCurDir(Vector3 dir);

	void SetMoveDistance(float distance);

	bool GetTarget(out Vector3 _targetPos);

	bool GetTargetMatrix4x4(out Matrix4x4 _targetMatrix4x4, bool checkNearstSurface);

	Vector3 GetShooterPosition(Vector3 _offset);

	Vector3 GetShooterOwnerPosition(Vector3 _offset);

	void SetBulletMoveState(EBulletMoveState _bulletMoveState);

	void SetTrackPos(Vector3 pos);
}
