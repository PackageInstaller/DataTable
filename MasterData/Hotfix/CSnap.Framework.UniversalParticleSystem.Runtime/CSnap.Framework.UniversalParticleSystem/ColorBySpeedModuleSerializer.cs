using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class ColorBySpeedModuleSerializer
{
	public static void Read(this ref ParticleSystem.ColorBySpeedModule colorBySpeed, NativeByteReader reader)
	{
		ParticleSystem.MinMaxGradient minMaxGradient = default;
		minMaxGradient.Read(reader);
		colorBySpeed.color = minMaxGradient;
		Vector2 value = Vector2.zero;
		reader.Serialize(ref value);
		colorBySpeed.range = value;
	}
}
