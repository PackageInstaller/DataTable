using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class CapsuleUtils
{
	public static Vector3 GetLocalLowerCenter_YAxis(float radius, float height, Vector3 localCenter)
	{
		return new Vector3(localCenter.x, localCenter.y - 0.5f * height + radius, localCenter.z);
	}

	public static Vector3 GetLocalUpperCenter_YAxis(float radius, float height, Vector3 localCenter)
	{
		return new Vector3(localCenter.x, localCenter.y + 0.5f * height - radius, localCenter.z);
	}
}
