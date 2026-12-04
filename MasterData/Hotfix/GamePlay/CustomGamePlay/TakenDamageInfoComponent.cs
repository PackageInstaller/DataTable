using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class TakenDamageInfoComponent : BaseComponent
{
	public DamageInfoContainer LastDamageInfoContainer = new DamageInfoContainer();

	public override void OnReset()
	{
		LastDamageInfoContainer.Reset();
	}
}
