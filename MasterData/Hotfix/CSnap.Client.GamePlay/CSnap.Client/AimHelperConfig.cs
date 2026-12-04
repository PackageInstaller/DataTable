using System;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
[CreateAssetMenu(fileName = "AimHelperConfig_Default.asset", menuName = "ProjectX/AimHelper")]
public class AimHelperConfig : ScriptableObject
{
	public AimHelperStateConfig PreAim_StateConfigs = new AimHelperStateConfig();

	public AimHelperStateConfig Fire_StateConfigs = new AimHelperStateConfig();

	public AimHelperStateConfig AfterFire_StateConfigs = new AimHelperStateConfig();

	public float FirstAimCD = 2f;

	public float IgnoreAimTime = 0.2f;

	public float MaxWorkDistance = 20f;

	public float LockTargetTime = 1f;

	public float LockAngleLimit = 30f;

	public EAimAimAssistCondition AimAimAssistCondition;

	public ENotAimAimAssistCondition NotAimAimAssistCondition = ENotAimAimAssistCondition.Fire;

	public float RotateInputSpeedThreshold_Aim = 10f;

	public float RotateInputSpeedThreshold_NotAim = 10f;

	public float PauseHelpTime = 10f;

	public float GetRotateInputSpeedThreshold(EWeaponUpperAdditiveStateType state)
	{
		return state switch
		{
			EWeaponUpperAdditiveStateType.Aim => RotateInputSpeedThreshold_Aim, 
			EWeaponUpperAdditiveStateType.Zooming => RotateInputSpeedThreshold_Aim, 
			EWeaponUpperAdditiveStateType.AdsActive => RotateInputSpeedThreshold_Aim, 
			EWeaponUpperAdditiveStateType.ZoomingRecover => RotateInputSpeedThreshold_NotAim, 
			EWeaponUpperAdditiveStateType.None => RotateInputSpeedThreshold_NotAim, 
			_ => RotateInputSpeedThreshold_Aim, 
		};
	}
}
