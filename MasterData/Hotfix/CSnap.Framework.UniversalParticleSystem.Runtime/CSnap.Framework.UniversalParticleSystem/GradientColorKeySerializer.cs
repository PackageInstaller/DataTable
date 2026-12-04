using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class GradientColorKeySerializer
{
	public static void Read(this ref GradientColorKey gradientColorKey, NativeByteReader reader)
	{
		float value = 0f;
		reader.Serialize(ref value);
		float value2 = 0f;
		float value3 = 0f;
		float value4 = 0f;
		reader.Serialize(ref value2);
		reader.Serialize(ref value3);
		reader.Serialize(ref value4);
		gradientColorKey = new GradientColorKey(new Color(value2, value3, value4), value);
	}
}
