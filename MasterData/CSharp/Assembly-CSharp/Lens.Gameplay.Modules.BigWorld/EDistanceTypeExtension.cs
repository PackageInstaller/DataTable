namespace Lens.Gameplay.Modules.BigWorld;

public static class EDistanceTypeExtension
{
	public static string GetDescription(this EDistanceType type)
	{
		return type switch
		{
			EDistanceType.AbsDistance => "绝对距离", 
			EDistanceType.HitDistance => "命中距离", 
			EDistanceType.CollisionDistance => "碰撞距离", 
			_ => "距离", 
		};
	}
}
