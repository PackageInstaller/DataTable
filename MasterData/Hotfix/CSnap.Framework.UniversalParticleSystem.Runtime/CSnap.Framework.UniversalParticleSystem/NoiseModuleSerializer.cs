using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class NoiseModuleSerializer
{
	public static void Read(this ref ParticleSystem.NoiseModule noise, NativeByteReader reader)
	{
		bool value = false;
		reader.Serialize(ref value);
		noise.separateAxes = value;
		if (value)
		{
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			ParticleSystem.MinMaxCurve minMaxCurve2 = default;
			ParticleSystem.MinMaxCurve minMaxCurve3 = default;
			minMaxCurve.Read(reader);
			minMaxCurve2.Read(reader);
			minMaxCurve3.Read(reader);
			noise.strengthX = minMaxCurve;
			noise.strengthY = minMaxCurve2;
			noise.strengthZ = minMaxCurve3;
		}
		else
		{
			ParticleSystem.MinMaxCurve minMaxCurve4 = default;
			minMaxCurve4.Read(reader);
			noise.strength = minMaxCurve4;
		}
		float value2 = 0f;
		reader.Serialize(ref value2);
		noise.frequency = value2;
		ParticleSystem.MinMaxCurve minMaxCurve5 = default;
		minMaxCurve5.Read(reader);
		noise.scrollSpeed = minMaxCurve5;
		bool value3 = false;
		reader.Serialize(ref value3);
		noise.damping = value3;
		int value4 = 0;
		reader.Serialize(ref value4);
		noise.octaveCount = value4;
		if (value4 > 1)
		{
			float value5 = 0f;
			reader.Serialize(ref value5);
			noise.octaveMultiplier = value5;
			float value6 = 0f;
			reader.Serialize(ref value6);
			noise.octaveScale = value6;
		}
		byte value7 = 0;
		reader.Serialize(ref value7);
		noise.quality = (ParticleSystemNoiseQuality)value7;
		bool value8 = false;
		reader.Serialize(ref value8);
		noise.remapEnabled = value8;
		if (value8)
		{
			if (value)
			{
				ParticleSystem.MinMaxCurve minMaxCurve6 = default;
				ParticleSystem.MinMaxCurve minMaxCurve7 = default;
				ParticleSystem.MinMaxCurve minMaxCurve8 = default;
				minMaxCurve6.Read(reader);
				minMaxCurve7.Read(reader);
				minMaxCurve8.Read(reader);
				noise.remapX = minMaxCurve6;
				noise.remapY = minMaxCurve7;
				noise.remapZ = minMaxCurve8;
			}
			else
			{
				ParticleSystem.MinMaxCurve minMaxCurve9 = default;
				minMaxCurve9.Read(reader);
				noise.remap = minMaxCurve9;
			}
		}
		ParticleSystem.MinMaxCurve value9 = default;
		ParticleSystem.MinMaxCurve value10 = default;
		ParticleSystem.MinMaxCurve value11 = default;
		reader.Serialize(ref value9);
		reader.Serialize(ref value10);
		reader.Serialize(ref value11);
		noise.positionAmount = value9;
		noise.rotationAmount = value10;
		noise.sizeAmount = value11;
	}
}
