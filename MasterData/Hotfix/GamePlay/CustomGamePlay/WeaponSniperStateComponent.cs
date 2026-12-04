using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class WeaponSniperStateComponent : BaseComponent
{
	public float NextTargetTime;

	public float NextReloadTime;

	public float NextInputEnableTime;

	public bool DelayEndReloadMark;

	public bool InstantEndReloadMark;

	public ESniperReloadState SniperReloadState;

	public override void OnReset()
	{
		NextTargetTime = 0f;
		NextReloadTime = float.PositiveInfinity;
		SniperReloadState = ESniperReloadState.None;
		DelayEndReloadMark = false;
		InstantEndReloadMark = false;
	}
}
