using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class WeaponReloadPercentComponent : BaseComponent
{
	public float ReloadStartTime;

	public float ReloadCurTime;

	public float ReloadNextTime;

	public override void OnReset()
	{
		ReloadStartTime = 0f;
		ReloadCurTime = 0f;
		ReloadNextTime = 0f;
	}
}
