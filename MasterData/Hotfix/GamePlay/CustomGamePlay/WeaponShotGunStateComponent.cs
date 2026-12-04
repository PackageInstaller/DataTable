using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class WeaponShotGunStateComponent : BaseComponent
{
	public float NextTargetTime;

	public float NextReloadTime;

	public float NextInputEnableTime;

	public bool DelayEndReloadMark;

	public bool InstantEndReloadMark;

	public EShotGunReloadState ShotGunReloadState;

	public override void OnReset()
	{
		NextTargetTime = 0f;
		NextReloadTime = float.PositiveInfinity;
		ShotGunReloadState = EShotGunReloadState.None;
		DelayEndReloadMark = false;
		InstantEndReloadMark = false;
	}
}
