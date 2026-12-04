using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public interface IHumanoidAnimData
{
	Vector3 GetDesiredVelocity();

	float GetDesiredMaxSpeed();

	Vector3 GetVelocity();

	float GetGameTime();

	Vector2 GetInput();

	float GetAnimTimeScale();

	float GetMoveSpeedRate();

	EAnimURO GetCurAnimURO();

	Vector3 GetPawnScale();

	Vector3 GetTheoryAcceleration();

	Vector3 GetActualAcceleration();

	bool GetShouldMove();

	VectorStruct GetVectorStruct();

	bool GetIsFireState();

	bool GetIsEnterAdsState();

	bool GetIsStunState();

	bool GetIsImprisonState();

	float GetStunDuration();

	bool GetIsFrozenState();

	float GetReloadSpeed();

	bool GetIsReloadState(bool fromFsm = false);

	bool GetIsEmptyReloadState();

	bool GetIsShotGunReload();

	bool GetIsSniperGunReload();

	EShotGunReloadState GetShotGunReloadState();

	ESniperReloadState GetSniperReloadState();

	EWeaponBattleState GetBattleState();

	bool GetIsRaisingGun();

	bool GetIsGeneralAimOrAdsState();

	bool GetIsDieState();

	DeathAnimInfo GetDeathAnimInfo();

	bool GetIsOrientToMove();

	Vector3 GetPosition();

	ERotationMode GetRotationMode();

	Vector3 GetControlRotationEulerAngles();

	Quaternion GetAdjustAimRotation();

	EAirState GetAirState();

	float GetLandHeight();

	ESubMoveState GetSubMoveState();

	EMoveState GetMoveState();

	bool GetIsLocalPlayer();

	bool GetIsCameraOwner();

	bool GetIsPlayer();

	bool GetIsMonster();

	float GetCameraSide();

	bool GetIsAirDash();

	EAnimCombatState GetAnimCombatState();

	EAnimAimState GetAnimAimState();

	bool GetIsFlying();

	bool GetIsLanding();
}
