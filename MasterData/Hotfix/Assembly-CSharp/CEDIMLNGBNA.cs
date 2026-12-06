using System;
using System.Collections.Generic;
using UnityEngine;

public static class CEDIMLNGBNA
{
	[PBBMLNLLLMK(LCODIFNNOBG.Default)]
	private static List<Type> BFDFBAONNOM => new List<Type>
	{
		typeof(Vector2),
		typeof(Vector3),
		typeof(Vector4),
		typeof(Color),
		typeof(Quaternion),
		typeof(Ray),
		typeof(Bounds),
		typeof(Ray2D)
	};

	[DCOBBADEOJG]
	private static Dictionary<Type, List<string>> DKOILPKHAAA => new Dictionary<Type, List<string>>
	{
		{
			typeof(Ray),
			new List<string> { "origin", "direction" }
		},
		{
			typeof(Ray2D),
			new List<string> { "origin", "direction" }
		},
		{
			typeof(Bounds),
			new List<string> { "center", "extents" }
		}
	};
}
