using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class AoeBehaviorTypeAttribute : Attribute
{
	public EAoeBehaviorType AoeBehaviorType;

	public int BehaviorTypeIndex;

	public int InitialCount { get; }

	public AoeBehaviorTypeAttribute(EAoeBehaviorType aoeBehaviorType, int behaviorTypeIndex, int initialCount = 10)
	{
		AoeBehaviorType = aoeBehaviorType;
		BehaviorTypeIndex = behaviorTypeIndex;
		InitialCount = initialCount;
	}
}
