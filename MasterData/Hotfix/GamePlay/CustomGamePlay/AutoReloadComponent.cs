using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class AutoReloadComponent : BaseComponent
{
	public enum AutoReloadModes
	{
		Disabled,
		EnabledForAll,
		CustomByWeaponType
	}

	public AutoReloadModes AutoReloadMode { get; set; }

	public float ClipAmmoCountThresholdPercentage { get; set; }

	public float InactivityTimeThreshold { get; set; }

	public float LastActionTime { get; set; }

	public override void OnReset()
	{
		AutoReloadMode = AutoReloadModes.Disabled;
		ClipAmmoCountThresholdPercentage = 0.3f;
		InactivityTimeThreshold = 2f;
		LastActionTime = 0f;
	}
}
