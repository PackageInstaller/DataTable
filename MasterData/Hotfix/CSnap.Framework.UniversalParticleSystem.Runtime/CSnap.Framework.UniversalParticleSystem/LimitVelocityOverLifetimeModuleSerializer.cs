using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class LimitVelocityOverLifetimeModuleSerializer
{
	public static void Read(this ref ParticleSystem.LimitVelocityOverLifetimeModule limitVelocityOverLifetimeModule, NativeByteReader reader)
	{
		bool value = false;
		reader.Serialize(ref value);
		limitVelocityOverLifetimeModule.separateAxes = value;
		if (value)
		{
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			ParticleSystem.MinMaxCurve minMaxCurve2 = default;
			ParticleSystem.MinMaxCurve minMaxCurve3 = default;
			minMaxCurve.Read(reader);
			minMaxCurve2.Read(reader);
			minMaxCurve3.Read(reader);
			limitVelocityOverLifetimeModule.limitX = minMaxCurve;
			limitVelocityOverLifetimeModule.limitY = minMaxCurve2;
			limitVelocityOverLifetimeModule.limitZ = minMaxCurve3;
			byte value2 = 0;
			reader.Serialize(ref value2);
			limitVelocityOverLifetimeModule.space = (ParticleSystemSimulationSpace)value2;
			float value3 = 0f;
			reader.Serialize(ref value3);
			limitVelocityOverLifetimeModule.dampen = value3;
			ParticleSystem.MinMaxCurve minMaxCurve4 = default;
			minMaxCurve4.Read(reader);
			limitVelocityOverLifetimeModule.drag = minMaxCurve4;
			bool value4 = false;
			reader.Serialize(ref value4);
			limitVelocityOverLifetimeModule.multiplyDragByParticleSize = value4;
			bool value5 = false;
			reader.Serialize(ref value5);
			limitVelocityOverLifetimeModule.multiplyDragByParticleVelocity = value5;
		}
	}
}
