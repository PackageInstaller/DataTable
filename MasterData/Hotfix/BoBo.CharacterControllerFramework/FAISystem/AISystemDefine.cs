using EAIOptionFlag;
using UnityEngine;

namespace FAISystem;

public class AISystemDefine
{
	public static Vector3 InvalidLocation = Vector3.positiveInfinity;

	public static bool IsValidLocation(Vector3 TestLocation)
	{
		if (0f - InvalidLocation.x < TestLocation.x && TestLocation.x < InvalidLocation.x && 0f - InvalidLocation.y < TestLocation.y && TestLocation.y < InvalidLocation.y && 0f - InvalidLocation.z < TestLocation.z)
		{
			return TestLocation.z < InvalidLocation.z;
		}
		return false;
	}

	public static bool PickAIOption(Type Option, bool DefaultOption)
	{
		if (Option != Type.Default)
		{
			return Option == Type.Enable;
		}
		return DefaultOption;
	}
}
