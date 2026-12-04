using CSnap.Util;
using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class EmissionModuleSerializer
{
	public static void Read(this ref ParticleSystem.EmissionModule emission, NativeByteReader reader)
	{
		ParticleSystem.MinMaxCurve minMaxCurve = default;
		minMaxCurve.Read(reader);
		emission.rateOverTime = minMaxCurve;
		ParticleSystem.MinMaxCurve minMaxCurve2 = default;
		minMaxCurve2.Read(reader);
		emission.rateOverDistance = minMaxCurve2;
		int value = 0;
		reader.Serialize(ref value);
		if (value > 0)
		{
			ParticleSystem.Burst[] array = SizedArrayPool<ParticleSystem.Burst>.Shared.Rent(value);
			for (int i = 0; i < value; i++)
			{
				array[i].Read(reader);
			}
			emission.SetBursts(array);
			SizedArrayPool<ParticleSystem.Burst>.Shared.Return(array);
		}
	}
}
