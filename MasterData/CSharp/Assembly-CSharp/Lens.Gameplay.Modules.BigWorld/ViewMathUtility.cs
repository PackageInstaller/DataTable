using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ViewMathUtility
{
	public static MyVector3 ToMyVector3(Vector3 p)
	{
		return new MyVector3(p.x, p.y, p.z);
	}
}
