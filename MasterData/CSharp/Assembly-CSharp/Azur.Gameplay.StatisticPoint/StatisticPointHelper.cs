using Azur.Gameplay.Core.Misc;
using UnityEngine;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticPointHelper
{
	public static string ToString(Vector2 vec3)
	{
		long arg = (long)(vec3.x * 100f);
		long arg2 = (long)(vec3.y * 100f);
		return StringTool.Format("{0}, {1}", arg, arg2);
	}

	public static string ToString(Vector3 vec3)
	{
		long arg = (long)(vec3.x * 100f);
		long arg2 = (long)(vec3.y * 100f);
		long arg3 = (long)(vec3.z * 100f);
		return StringTool.Format("{0}, {1}, {2}", arg, arg2, arg3);
	}
}
