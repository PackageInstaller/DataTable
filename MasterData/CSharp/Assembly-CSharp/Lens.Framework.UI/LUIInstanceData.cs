using UnityEngine;

namespace Lens.Framework.UI;

public struct LUIInstanceData
{
	public Vector3 position;

	public Vector3 rotation;

	public Vector3 scale;

	public LUIInstanceData(Vector3 pos)
	{
		position = pos;
		rotation = Vector3.zero;
		scale = Vector3.one;
	}

	public LUIInstanceData(Vector3 pos, Vector3 rotation)
	{
		position = pos;
		this.rotation = rotation;
		scale = Vector3.one;
	}

	public LUIInstanceData(Vector3 pos, Vector3 rotation, Vector3 scale)
	{
		position = pos;
		this.rotation = rotation;
		this.scale = scale;
	}

	public Matrix4x4 GetLocalMatrix()
	{
		return Matrix4x4.TRS(position, Quaternion.Euler(rotation), scale);
	}
}
