using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class GradientAlphaKeySerializer
{
	public static void Read(this ref GradientAlphaKey gradientAlphaKey, NativeByteReader reader)
	{
		float value = 0f;
		reader.Serialize(ref value);
		float value2 = 0f;
		reader.Serialize(ref value2);
		gradientAlphaKey = new GradientAlphaKey(value2, value);
	}
}
