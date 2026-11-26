using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public struct MyColor(float _r, float _g, float _b, float _a)
{
	public float r = _r;

	public float g = _g;

	public float b = _b;

	public float a = _a;

	public Color ToUnityColor()
	{
		return new Color(r, g, b, a);
	}

	public Vector4 ToVector4()
	{
		return new Vector4(r, g, b, a);
	}
}
