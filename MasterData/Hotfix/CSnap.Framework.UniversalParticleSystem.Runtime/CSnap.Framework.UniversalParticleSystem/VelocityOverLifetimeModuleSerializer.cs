using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class VelocityOverLifetimeModuleSerializer
{
	public static void Read(this ref ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime, NativeByteReader reader)
	{
		ParticleSystem.MinMaxCurve minMaxCurve = default;
		ParticleSystem.MinMaxCurve minMaxCurve2 = default;
		ParticleSystem.MinMaxCurve minMaxCurve3 = default;
		minMaxCurve.Read(reader);
		minMaxCurve2.Read(reader);
		minMaxCurve3.Read(reader);
		velocityOverLifetime.x = minMaxCurve;
		velocityOverLifetime.y = minMaxCurve2;
		velocityOverLifetime.z = minMaxCurve3;
		byte value = 0;
		reader.Serialize(ref value);
		velocityOverLifetime.space = (ParticleSystemSimulationSpace)value;
		ParticleSystem.MinMaxCurve minMaxCurve4 = default;
		ParticleSystem.MinMaxCurve minMaxCurve5 = default;
		ParticleSystem.MinMaxCurve minMaxCurve6 = default;
		minMaxCurve4.Read(reader);
		minMaxCurve5.Read(reader);
		minMaxCurve6.Read(reader);
		velocityOverLifetime.orbitalX = minMaxCurve4;
		velocityOverLifetime.orbitalY = minMaxCurve5;
		velocityOverLifetime.orbitalZ = minMaxCurve6;
		ParticleSystem.MinMaxCurve minMaxCurve7 = default;
		ParticleSystem.MinMaxCurve minMaxCurve8 = default;
		ParticleSystem.MinMaxCurve minMaxCurve9 = default;
		minMaxCurve7.Read(reader);
		minMaxCurve8.Read(reader);
		minMaxCurve9.Read(reader);
		velocityOverLifetime.orbitalOffsetX = minMaxCurve7;
		velocityOverLifetime.orbitalOffsetY = minMaxCurve8;
		velocityOverLifetime.orbitalOffsetZ = minMaxCurve9;
		ParticleSystem.MinMaxCurve minMaxCurve10 = default;
		minMaxCurve10.Read(reader);
		velocityOverLifetime.radial = minMaxCurve10;
		ParticleSystem.MinMaxCurve minMaxCurve11 = default;
		minMaxCurve11.Read(reader);
		velocityOverLifetime.speedModifier = minMaxCurve11;
	}
}
