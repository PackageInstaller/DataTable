using UnityEngine;

namespace behaviac;

public class CompareValue_UnityEngine_Vector3 : ICompareValue<Vector3>
{
	public override bool Equal(Vector3 lhs, Vector3 rhs)
	{
		if (lhs.x == rhs.x && lhs.y == rhs.y)
		{
			return lhs.z == rhs.z;
		}
		return false;
	}

	public override bool NotEqual(Vector3 lhs, Vector3 rhs)
	{
		return !Equal(lhs, rhs);
	}
}
