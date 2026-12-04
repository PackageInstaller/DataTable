using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class AbilitySettingClientComponent : BaseComponent
{
	public bool SprintEndReload;

	public bool FireEndReload;

	public override void OnReset()
	{
		SprintEndReload = false;
		FireEndReload = false;
	}
}
