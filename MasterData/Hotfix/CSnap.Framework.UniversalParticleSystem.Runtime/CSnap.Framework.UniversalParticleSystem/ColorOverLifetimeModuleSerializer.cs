using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class ColorOverLifetimeModuleSerializer
{
	public static void Read(this ref ParticleSystem.ColorOverLifetimeModule colorOverLifetime, NativeByteReader reader)
	{
		ParticleSystem.MinMaxGradient minMaxGradient = default;
		minMaxGradient.Read(reader);
		colorOverLifetime.color = minMaxGradient;
	}
}
