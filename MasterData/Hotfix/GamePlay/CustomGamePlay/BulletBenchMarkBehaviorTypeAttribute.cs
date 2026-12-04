using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class BulletBenchMarkBehaviorTypeAttribute : Attribute
{
	public EBulletBenchMarkBehaviorType BulletBehaviorType;

	public int InitialCount { get; }

	public BulletBenchMarkBehaviorTypeAttribute(EBulletBenchMarkBehaviorType bulletBehaviorType, int initialCount = 10)
	{
		BulletBehaviorType = bulletBehaviorType;
		InitialCount = initialCount;
	}
}
