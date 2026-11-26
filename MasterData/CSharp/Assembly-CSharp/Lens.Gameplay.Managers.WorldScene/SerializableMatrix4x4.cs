using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class SerializableMatrix4x4
{
	public SerializableVector4 column0;

	public SerializableVector4 column1;

	public SerializableVector4 column2;

	public SerializableVector4 column3;

	public SerializableMatrix4x4(Matrix4x4 matrix4x4)
	{
		column0 = new Vector4(matrix4x4.m00, matrix4x4.m10, matrix4x4.m20, matrix4x4.m30);
		column1 = new Vector4(matrix4x4.m01, matrix4x4.m11, matrix4x4.m21, matrix4x4.m31);
		column2 = new Vector4(matrix4x4.m02, matrix4x4.m12, matrix4x4.m22, matrix4x4.m32);
		column3 = new Vector4(matrix4x4.m03, matrix4x4.m13, matrix4x4.m23, matrix4x4.m33);
	}

	public static implicit operator SerializableMatrix4x4(Matrix4x4 matrix4x4)
	{
		return new SerializableMatrix4x4(matrix4x4);
	}

	public Matrix4x4 ToMatrix4x4()
	{
		return new Matrix4x4(column0.ToVector4(), column1.ToVector4(), column2.ToVector4(), column3.ToVector4());
	}
}
