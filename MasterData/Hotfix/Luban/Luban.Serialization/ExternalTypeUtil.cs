using UnityEngine;
using cfg;

namespace Luban.Serialization;

public static class ExternalTypeUtil
{
	public static Vector2 NewVector2(vec2 vec)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(vec.X, vec.Y);
	}

	public static Vector3 NewVector3(vec3 vec)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(vec.X, vec.Y, vec.Z);
	}

	public static Vector4 NewVector3(vec4 vec)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return new Vector4(vec.X, vec.Y, vec.Z, vec.W);
	}
}
