using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class CustomDataModuleSerializer
{
	public static void Read(this ref ParticleSystem.CustomDataModule customData, NativeByteReader reader)
	{
		byte value = 0;
		reader.Serialize(ref value);
		ParticleSystemCustomDataMode particleSystemCustomDataMode = (ParticleSystemCustomDataMode)value;
		customData.SetMode(ParticleSystemCustomData.Custom1, particleSystemCustomDataMode);
		switch (particleSystemCustomDataMode)
		{
		case ParticleSystemCustomDataMode.Vector:
		{
			int value2 = 0;
			reader.Serialize(ref value2);
			customData.SetVectorComponentCount(ParticleSystemCustomData.Custom1, value2);
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			minMaxCurve.Read(reader);
			customData.SetVector(ParticleSystemCustomData.Custom1, 0, minMaxCurve);
			if (value2 >= 2)
			{
				ParticleSystem.MinMaxCurve minMaxCurve2 = default;
				minMaxCurve2.Read(reader);
				customData.SetVector(ParticleSystemCustomData.Custom1, 1, minMaxCurve2);
			}
			if (value2 >= 3)
			{
				ParticleSystem.MinMaxCurve minMaxCurve3 = default;
				minMaxCurve3.Read(reader);
				customData.SetVector(ParticleSystemCustomData.Custom1, 2, minMaxCurve3);
			}
			if (value2 >= 4)
			{
				ParticleSystem.MinMaxCurve minMaxCurve4 = default;
				minMaxCurve4.Read(reader);
				customData.SetVector(ParticleSystemCustomData.Custom1, 3, minMaxCurve4);
			}
			break;
		}
		case ParticleSystemCustomDataMode.Color:
		{
			ParticleSystem.MinMaxGradient minMaxGradient = default;
			minMaxGradient.Read(reader);
			customData.SetColor(ParticleSystemCustomData.Custom1, minMaxGradient);
			break;
		}
		}
		customData.SetMode(ParticleSystemCustomData.Custom2, particleSystemCustomDataMode);
		switch (particleSystemCustomDataMode)
		{
		case ParticleSystemCustomDataMode.Vector:
		{
			int value3 = 0;
			reader.Serialize(ref value3);
			customData.SetVectorComponentCount(ParticleSystemCustomData.Custom2, value3);
			ParticleSystem.MinMaxCurve minMaxCurve5 = default;
			minMaxCurve5.Read(reader);
			customData.SetVector(ParticleSystemCustomData.Custom2, 0, minMaxCurve5);
			if (value3 >= 2)
			{
				ParticleSystem.MinMaxCurve minMaxCurve6 = default;
				minMaxCurve6.Read(reader);
				customData.SetVector(ParticleSystemCustomData.Custom2, 1, minMaxCurve6);
			}
			if (value3 >= 3)
			{
				ParticleSystem.MinMaxCurve minMaxCurve7 = default;
				minMaxCurve7.Read(reader);
				customData.SetVector(ParticleSystemCustomData.Custom2, 2, minMaxCurve7);
			}
			if (value3 >= 4)
			{
				ParticleSystem.MinMaxCurve minMaxCurve8 = default;
				minMaxCurve8.Read(reader);
				customData.SetVector(ParticleSystemCustomData.Custom2, 3, minMaxCurve8);
			}
			break;
		}
		case ParticleSystemCustomDataMode.Color:
		{
			ParticleSystem.MinMaxGradient minMaxGradient2 = default;
			minMaxGradient2.Read(reader);
			customData.SetColor(ParticleSystemCustomData.Custom2, minMaxGradient2);
			break;
		}
		}
	}
}
