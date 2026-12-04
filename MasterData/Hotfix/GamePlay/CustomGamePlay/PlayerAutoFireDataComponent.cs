using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PlayerAutoFireDataComponent : BaseComponent
{
	public bool bFoundTarget;

	public bool bAutoFiring;

	public bool bAutoFiringStopped;

	public bool bDelayFireTimeChecking;

	public bool bDelayEndTimeChecking;

	public bool FireTimeCheckingCompleted;

	public float CurrentDelayFireTime;

	public float CurrentDelayEndTime;

	public bool isStartFire;

	public bool isFiring;

	public bool isStopFire;

	public override void OnReset()
	{
		bFoundTarget = false;
		bAutoFiring = false;
		bAutoFiringStopped = false;
		bDelayFireTimeChecking = false;
		bDelayEndTimeChecking = false;
		FireTimeCheckingCompleted = false;
		CurrentDelayFireTime = 0f;
		CurrentDelayEndTime = 0f;
		isStartFire = false;
		isFiring = false;
		isStopFire = false;
	}
}
