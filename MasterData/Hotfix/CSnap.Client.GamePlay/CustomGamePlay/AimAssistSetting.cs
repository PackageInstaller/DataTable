namespace CustomGamePlay;

public class AimAssistSetting
{
	public ENotAimAimAssistCondition NotAimAimAssistCondition;

	public EAimAimAssistCondition AimAimAssistCondition;

	public float AimAssistStrength;

	public EAimAssistInterruptCondition AimAssistInterruptCondition;

	public float RotateInputSpeedThreshold_Aim;

	public float RotateInputSpeedThreshold_NotAim;

	public float MaxWorkDistance;

	public float LockTargetTime;

	public float AfterEscapeDontLockTime;

	public float YAxisReduceToPercent;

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

	public AimAssistSetting()
	{
		AimAimAssistCondition = EAimAimAssistCondition.Fire;
		NotAimAimAssistCondition = ENotAimAimAssistCondition.Never;
		AimAssistStrength = 1f;
		AimAssistInterruptCondition = EAimAssistInterruptCondition.RotateInputSpeed;
		RotateInputSpeedThreshold_Aim = 100f;
		RotateInputSpeedThreshold_NotAim = 100f;
		MaxWorkDistance = 100f;
		LockTargetTime = 1f;
		AfterEscapeDontLockTime = 1f;
		YAxisReduceToPercent = 1f;
	}
}
