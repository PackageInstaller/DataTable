using System;
using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class MinMaxCurveSerializer
{
	public static void Read(this ref ParticleSystem.MinMaxCurve minMaxCurve, NativeByteReader reader)
	{
		byte value = 0;
		reader.Serialize(ref value);
		switch ((ParticleSystemCurveMode)value)
		{
		case ParticleSystemCurveMode.Constant:
		{
			float value6 = 0f;
			reader.Serialize(ref value6);
			minMaxCurve = new ParticleSystem.MinMaxCurve(value6);
			break;
		}
		case ParticleSystemCurveMode.TwoConstants:
		{
			float value4 = 0f;
			float value5 = 0f;
			reader.Serialize(ref value4);
			reader.Serialize(ref value5);
			minMaxCurve = new ParticleSystem.MinMaxCurve(value4, value5);
			break;
		}
		case ParticleSystemCurveMode.Curve:
		{
			float value3 = 0f;
			reader.Serialize(ref value3);
			AnimationCurve animationCurve3 = GenericPool<AnimationCurve>.Get();
			animationCurve3.Read(reader);
			minMaxCurve = new ParticleSystem.MinMaxCurve(value3, animationCurve3);
			GenericPool<AnimationCurve>.Release(animationCurve3);
			break;
		}
		case ParticleSystemCurveMode.TwoCurves:
		{
			float value2 = 0f;
			reader.Serialize(ref value2);
			AnimationCurve animationCurve = GenericPool<AnimationCurve>.Get();
			animationCurve.Read(reader);
			AnimationCurve animationCurve2 = GenericPool<AnimationCurve>.Get();
			animationCurve2.Read(reader);
			minMaxCurve = new ParticleSystem.MinMaxCurve(value2, animationCurve, animationCurve2);
			GenericPool<AnimationCurve>.Release(animationCurve);
			GenericPool<AnimationCurve>.Release(animationCurve2);
			break;
		}
		default:
			throw new Exception("Invalid curve mode");
		}
	}
}
