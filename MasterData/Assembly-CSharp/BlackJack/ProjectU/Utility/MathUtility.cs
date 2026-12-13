using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class MathUtility
{
	public static float Mapping(float _1, float _1, float _1, float _1, float _1)
	{
		float t = Mathf.InverseLerp(_1, _1, _1);
		return Mathf.Lerp(_1, _1, t);
	}
}
