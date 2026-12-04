using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class RotationBySpeedModuleSerializer
{
	public static void Read(this ref ParticleSystem.RotationBySpeedModule rotationBySpeed, NativeByteReader reader)
	{
		bool value = false;
		reader.Serialize(ref value);
		if (value)
		{
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			ParticleSystem.MinMaxCurve minMaxCurve2 = default;
			ParticleSystem.MinMaxCurve minMaxCurve3 = default;
			minMaxCurve.Read(reader);
			minMaxCurve2.Read(reader);
			minMaxCurve3.Read(reader);
			rotationBySpeed.x = minMaxCurve;
			rotationBySpeed.y = minMaxCurve2;
			rotationBySpeed.z = minMaxCurve3;
		}
		else
		{
			ParticleSystem.MinMaxCurve minMaxCurve4 = default;
			minMaxCurve4.Read(reader);
			rotationBySpeed.z = minMaxCurve4;
		}
		if (rotationBySpeed.z.mode == ParticleSystemCurveMode.Curve || rotationBySpeed.z.mode == ParticleSystemCurveMode.TwoCurves)
		{
			Vector2 value2 = default;
			reader.Serialize(ref value2);
			rotationBySpeed.range = value2;
		}
	}
}
