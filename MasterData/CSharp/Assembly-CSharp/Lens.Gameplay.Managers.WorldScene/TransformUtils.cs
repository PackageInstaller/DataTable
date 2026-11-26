using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public static class TransformUtils
{
	public static void UpdateTransform(Transform transform, Matrix4x4 matrix4X4)
	{
		transform.localScale = matrix4X4.lossyScale;
		if (matrix4X4.lossyScale.x * matrix4X4.lossyScale.y * matrix4X4.lossyScale.z == 0f)
		{
			transform.rotation = matrix4X4.rotation;
		}
		else
		{
			Matrix4x4 inverse = Matrix4x4.Scale(matrix4X4.lossyScale).inverse;
			transform.rotation = (matrix4X4 * inverse).rotation;
		}
		transform.localPosition = new Vector3(matrix4X4.m03, matrix4X4.m13, matrix4X4.m23);
	}
}
