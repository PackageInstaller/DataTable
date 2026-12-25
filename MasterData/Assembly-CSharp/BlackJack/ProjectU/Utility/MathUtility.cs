using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class MathUtility
{
	public static float Mapping(float p1, float p2, float p3, float p4, float p5)
	{
		float t = Mathf.InverseLerp(p2, p3, p1);
		return Mathf.Lerp(p4, p5, t);
	}
}
