using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class BulletBehaviorTypeAttribute : Attribute
{
	public EBulletBehaviorType BulletBehaviorType;

	public int BehaviorTypeIndex;

	public int InitialCount { get; }

	public BulletBehaviorTypeAttribute(EBulletBehaviorType bulletBehaviorType, int behaviorTypeIndex, int initialCount = 10)
	{
		BulletBehaviorType = bulletBehaviorType;
		BehaviorTypeIndex = behaviorTypeIndex;
		InitialCount = initialCount;
	}
}
