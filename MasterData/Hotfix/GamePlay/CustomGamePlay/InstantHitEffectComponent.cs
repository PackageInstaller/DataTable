using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class InstantHitEffectComponent : BaseComponent
{
	public List<InstantHitEvent> RequestFireEffects = new List<InstantHitEvent>();

	public override void OnReset()
	{
		RequestFireEffects.Clear();
	}
}
