using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class RotationOverLifetimeModuleSerializer
{
	public static void Read(this ref ParticleSystem.RotationOverLifetimeModule rotationOverLifetime, NativeByteReader reader)
	{
		bool value = false;
		reader.Serialize(ref value);
		rotationOverLifetime.separateAxes = value;
		if (value)
		{
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			ParticleSystem.MinMaxCurve minMaxCurve2 = default;
			ParticleSystem.MinMaxCurve minMaxCurve3 = default;
			minMaxCurve.Read(reader);
			minMaxCurve2.Read(reader);
			minMaxCurve3.Read(reader);
			rotationOverLifetime.x = minMaxCurve;
			rotationOverLifetime.y = minMaxCurve2;
			rotationOverLifetime.z = minMaxCurve3;
		}
		else
		{
			ParticleSystem.MinMaxCurve minMaxCurve4 = default;
			minMaxCurve4.Read(reader);
			rotationOverLifetime.z = minMaxCurve4;
		}
	}
}
