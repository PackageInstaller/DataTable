using UnityEngine;

namespace Lens.Framework.Extension;

public static class Hash128Extension
{
	public static void Append(this Hash128 hash128, Vector3 data)
	{
		hash128.Append(data.x);
		hash128.Append(data.y);
		hash128.Append(data.z);
	}

	public static void Append(this Hash128 hash128, Quaternion data)
	{
		hash128.Append(data.x);
		hash128.Append(data.y);
		hash128.Append(data.z);
		hash128.Append(data.w);
	}

	public static void Append(this Hash128 hash128, Bounds data)
	{
		hash128.Append(data.center);
		hash128.Append(data.extents);
	}
}
