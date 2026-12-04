using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class SizeOverLifetimeModuleSerializer
{
	public static void Read(this ref ParticleSystem.SizeOverLifetimeModule sizeOverLifetimeModule, NativeByteReader reader)
	{
		bool value = false;
		reader.Serialize(ref value);
		sizeOverLifetimeModule.separateAxes = value;
		if (value)
		{
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			ParticleSystem.MinMaxCurve minMaxCurve2 = default;
			ParticleSystem.MinMaxCurve minMaxCurve3 = default;
			minMaxCurve.Read(reader);
			minMaxCurve2.Read(reader);
			minMaxCurve3.Read(reader);
			sizeOverLifetimeModule.x = minMaxCurve;
			sizeOverLifetimeModule.y = minMaxCurve2;
			sizeOverLifetimeModule.z = minMaxCurve3;
		}
		else
		{
			ParticleSystem.MinMaxCurve minMaxCurve4 = default;
			minMaxCurve4.Read(reader);
			sizeOverLifetimeModule.size = minMaxCurve4;
		}
	}
}
