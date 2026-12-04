using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class LaserBehaviorTypeAttribute : Attribute
{
	public ELaserBehaviorType LaserBehaviorType;

	public int BehaviorTypeIndex;

	public LaserBehaviorTypeAttribute(ELaserBehaviorType laserBehaviorType, int behaviorTypeIndex)
	{
		LaserBehaviorType = laserBehaviorType;
		BehaviorTypeIndex = behaviorTypeIndex;
	}
}
