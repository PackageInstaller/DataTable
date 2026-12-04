using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class MainModuleSerializer
{
	public static void Read(this ref ParticleSystem.MainModule main, NativeByteReader reader, int index, UniversalParticleSystemProxy proxy)
	{
		float value = 0f;
		reader.Serialize(ref value);
		main.duration = value;
		bool value2 = false;
		reader.Serialize(ref value2);
		main.loop = value2;
		bool value3 = false;
		reader.Serialize(ref value3);
		main.prewarm = value3;
		ParticleSystem.MinMaxCurve minMaxCurve = default;
		minMaxCurve.Read(reader);
		main.startDelay = minMaxCurve;
		ParticleSystem.MinMaxCurve minMaxCurve2 = default;
		minMaxCurve2.Read(reader);
		main.startLifetime = minMaxCurve2;
		ParticleSystem.MinMaxCurve minMaxCurve3 = default;
		minMaxCurve3.Read(reader);
		main.startSpeed = minMaxCurve3;
		bool value4 = false;
		reader.Serialize(ref value4);
		ParticleSystem.MinMaxCurve minMaxCurve4 = default;
		minMaxCurve4.Read(reader);
		main.startSize = minMaxCurve4;
		bool value5 = false;
		reader.Serialize(ref value5);
		ParticleSystem.MinMaxCurve minMaxCurve5 = default;
		minMaxCurve5.Read(reader);
		main.startRotation = minMaxCurve5;
		float value6 = 0f;
		reader.Serialize(ref value6);
		ParticleSystem.MinMaxGradient minMaxGradient = default;
		minMaxGradient.Read(reader);
		main.startColor = minMaxGradient;
		ParticleSystem.MinMaxCurve minMaxCurve6 = default;
		minMaxCurve6.Read(reader);
		main.gravityModifier = minMaxCurve6;
		byte value7 = 0;
		reader.Serialize(ref value7);
		if (main.simulationSpace == ParticleSystemSimulationSpace.Custom)
		{
			main.customSimulationSpace = proxy.contexts[index].customSimulationSpace;
		}
		main.simulationSpace = (ParticleSystemSimulationSpace)value7;
		float value8 = 0f;
		reader.Serialize(ref value8);
		main.simulationSpeed = value8;
		bool value9 = false;
		reader.Serialize(ref value9);
		main.useUnscaledTime = value9;
		byte value10 = 0;
		reader.Serialize(ref value10);
		main.scalingMode = (ParticleSystemScalingMode)value10;
		bool value11 = false;
		reader.Serialize(ref value11);
		main.playOnAwake = value11;
		int value12 = 0;
		reader.Serialize(ref value12);
		main.maxParticles = value12;
		byte value13 = 0;
		reader.Serialize(ref value13);
		main.emitterVelocityMode = (ParticleSystemEmitterVelocityMode)value13;
		if (main.emitterVelocityMode == ParticleSystemEmitterVelocityMode.Custom)
		{
			float value14 = 0f;
			float value15 = 0f;
			float value16 = 0f;
			reader.Serialize(ref value14);
			reader.Serialize(ref value15);
			reader.Serialize(ref value16);
			main.emitterVelocity = new Vector3(value14, value15, value16);
		}
		byte value17 = 0;
		reader.Serialize(ref value17);
		main.stopAction = (ParticleSystemStopAction)value17;
		byte value18 = 0;
		reader.Serialize(ref value18);
		main.ringBufferMode = (ParticleSystemRingBufferMode)value18;
		if (main.ringBufferMode == ParticleSystemRingBufferMode.LoopUntilReplaced)
		{
			float value19 = 0f;
			float value20 = 0f;
			reader.Serialize(ref value19);
			reader.Serialize(ref value20);
			main.ringBufferLoopRange = new Vector2(value19, value20);
		}
		byte value21 = 0;
		reader.Serialize(ref value21);
		main.cullingMode = (ParticleSystemCullingMode)value21;
	}
}
