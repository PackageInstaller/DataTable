using System;

namespace Flux.Ability;

[Serializable]
public abstract class XCAbilityDurationEvent : XCAbilityEvent
{
	public abstract override void InitializeFrom(FAbilityEvent fae);
}
