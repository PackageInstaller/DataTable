using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class SizeBySpeedModuleSerializer
{
	public static void Read(this ref ParticleSystem.SizeBySpeedModule sizeBySpeedModule, NativeByteReader reader)
	{
		bool value = false;
		reader.Serialize(ref value);
		sizeBySpeedModule.separateAxes = value;
		if (value)
		{
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			ParticleSystem.MinMaxCurve minMaxCurve2 = default;
			ParticleSystem.MinMaxCurve minMaxCurve3 = default;
			minMaxCurve.Read(reader);
			minMaxCurve2.Read(reader);
			minMaxCurve3.Read(reader);
			sizeBySpeedModule.x = minMaxCurve;
			sizeBySpeedModule.y = minMaxCurve2;
			sizeBySpeedModule.z = minMaxCurve3;
		}
		else
		{
			ParticleSystem.MinMaxCurve minMaxCurve4 = default;
			minMaxCurve4.Read(reader);
			sizeBySpeedModule.size = minMaxCurve4;
		}
		Vector2 value2 = default;
		reader.Serialize(ref value2);
		sizeBySpeedModule.range = value2;
	}
}
