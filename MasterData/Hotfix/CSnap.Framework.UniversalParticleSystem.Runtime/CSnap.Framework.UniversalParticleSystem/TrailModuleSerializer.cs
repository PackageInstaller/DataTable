using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class TrailModuleSerializer
{
	public static void Read(this ref ParticleSystem.TrailModule trailModule, NativeByteReader reader)
	{
		byte value = 0;
		reader.Serialize(ref value);
		trailModule.mode = (ParticleSystemTrailMode)value;
		if (trailModule.mode == ParticleSystemTrailMode.PerParticle)
		{
			float value2 = 0f;
			reader.Serialize(ref value2);
			trailModule.ratio = value2;
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			minMaxCurve.Read(reader);
			trailModule.lifetime = minMaxCurve;
			float value3 = 0f;
			reader.Serialize(ref value3);
			trailModule.minVertexDistance = value3;
			bool value4 = false;
			reader.Serialize(ref value4);
			trailModule.worldSpace = value4;
			bool value5 = false;
			reader.Serialize(ref value5);
			trailModule.dieWithParticles = value5;
		}
		else
		{
			int value6 = 0;
			reader.Serialize(ref value6);
			trailModule.ribbonCount = value6;
			bool value7 = false;
			reader.Serialize(ref value7);
			trailModule.splitSubEmitterRibbons = value7;
			bool value8 = false;
			reader.Serialize(ref value8);
			trailModule.attachRibbonsToTransform = value8;
		}
		byte value9 = 0;
		reader.Serialize(ref value9);
		trailModule.textureMode = (ParticleSystemTrailTextureMode)value9;
		bool value10 = false;
		reader.Serialize(ref value10);
		trailModule.sizeAffectsWidth = value10;
		bool value11 = false;
		reader.Serialize(ref value11);
		trailModule.sizeAffectsLifetime = value11;
		bool value12 = false;
		reader.Serialize(ref value12);
		trailModule.inheritParticleColor = value12;
		ParticleSystem.MinMaxGradient minMaxGradient = default;
		ParticleSystem.MinMaxGradient minMaxGradient2 = default;
		ParticleSystem.MinMaxCurve minMaxCurve2 = default;
		minMaxGradient.Read(reader);
		minMaxCurve2.Read(reader);
		minMaxGradient2.Read(reader);
		trailModule.colorOverLifetime = minMaxGradient;
		trailModule.widthOverTrail = minMaxCurve2;
		trailModule.colorOverTrail = minMaxGradient2;
		bool value13 = false;
		reader.Serialize(ref value13);
		trailModule.generateLightingData = value13;
		float value14 = 0f;
		reader.Serialize(ref value14);
		trailModule.shadowBias = value14;
	}
}
