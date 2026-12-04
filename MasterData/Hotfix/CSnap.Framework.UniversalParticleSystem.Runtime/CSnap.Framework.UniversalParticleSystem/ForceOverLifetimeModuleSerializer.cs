using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class ForceOverLifetimeModuleSerializer
{
	public static void Read(this ref ParticleSystem.ForceOverLifetimeModule forceOverLifetimeModule, NativeByteReader reader)
	{
		ParticleSystem.MinMaxCurve minMaxCurve = default;
		ParticleSystem.MinMaxCurve minMaxCurve2 = default;
		ParticleSystem.MinMaxCurve minMaxCurve3 = default;
		minMaxCurve.Read(reader);
		minMaxCurve2.Read(reader);
		minMaxCurve3.Read(reader);
		forceOverLifetimeModule.x = minMaxCurve;
		forceOverLifetimeModule.y = minMaxCurve2;
		forceOverLifetimeModule.z = minMaxCurve3;
		byte value = 0;
		reader.Serialize(ref value);
		forceOverLifetimeModule.space = (ParticleSystemSimulationSpace)value;
		if (forceOverLifetimeModule.x.mode == ParticleSystemCurveMode.TwoCurves || forceOverLifetimeModule.x.mode == ParticleSystemCurveMode.TwoConstants)
		{
			bool value2 = false;
			reader.Serialize(ref value2);
			forceOverLifetimeModule.randomized = value2;
		}
	}
}
