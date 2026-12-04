using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class BurstSerializer
{
	public static void Read(this ref ParticleSystem.Burst burst, NativeByteReader reader)
	{
		float value = 0f;
		reader.Serialize(ref value);
		ParticleSystem.MinMaxCurve minMaxCurve = default;
		minMaxCurve.Read(reader);
		int value2 = 0;
		reader.Serialize(ref value2);
		float value3 = 0f;
		reader.Serialize(ref value3);
		float value4 = 0f;
		reader.Serialize(ref value4);
		burst = new ParticleSystem.Burst(value, minMaxCurve, value2, value3)
		{
			probability = value4
		};
	}
}
