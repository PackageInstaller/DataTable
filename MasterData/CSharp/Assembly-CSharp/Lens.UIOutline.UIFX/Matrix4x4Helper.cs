using UnityEngine;

namespace Lens.UIOutline.UIFX;

public static class Matrix4x4Helper
{
	public static Matrix4x4 Rotate(Quaternion rotation)
	{
		return Matrix4x4.Rotate(rotation);
	}
}
