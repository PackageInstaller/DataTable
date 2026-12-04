using System;

namespace Flux.Ability;

[Serializable]
public abstract class XCAbilityInstantEvent : XCAbilityEvent
{
	public abstract override void InitializeFrom(FAbilityEvent fae);
}
