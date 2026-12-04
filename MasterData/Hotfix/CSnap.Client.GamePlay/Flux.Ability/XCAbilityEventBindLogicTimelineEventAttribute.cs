using System;

namespace Flux.Ability;

[AttributeUsage(AttributeTargets.Class)]
public class XCAbilityEventBindLogicTimelineEventAttribute : Attribute
{
	public Type logicTimelineType;

	public XCAbilityEventBindLogicTimelineEventAttribute(Type logicTimelineType)
	{
		this.logicTimelineType = logicTimelineType;
	}
}
