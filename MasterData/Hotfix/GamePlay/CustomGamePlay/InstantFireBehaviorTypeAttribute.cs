using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class InstantFireBehaviorTypeAttribute : Attribute
{
	public EInstantFireBehaviorType InstantFireBehaviorType;

	public int BehaviorFuncType;

	public InstantFireBehaviorTypeAttribute(EInstantFireBehaviorType instantFireBehaviorType, int behaviorFuncType)
	{
		InstantFireBehaviorType = instantFireBehaviorType;
		BehaviorFuncType = behaviorFuncType;
	}
}
