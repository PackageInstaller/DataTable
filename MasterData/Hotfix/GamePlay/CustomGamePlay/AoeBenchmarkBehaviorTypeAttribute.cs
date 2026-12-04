using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class AoeBenchmarkBehaviorTypeAttribute : Attribute
{
	public EAoeBenchMarkBehaviorType AoeBenchMarkBehaviorType;

	public AoeBenchmarkBehaviorTypeAttribute(EAoeBenchMarkBehaviorType aoeBenchMarkBehaviorType)
	{
		AoeBenchMarkBehaviorType = aoeBenchMarkBehaviorType;
	}
}
