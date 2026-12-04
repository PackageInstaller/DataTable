using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class MinMaxGradientSerializer
{
	private static readonly List<Gradient> _gradientsForRelease = new List<Gradient>(32);

	internal static void ReleaseGradients()
	{
		foreach (Gradient item in _gradientsForRelease)
		{
			GenericPool<Gradient>.Release(item);
		}
		_gradientsForRelease.Clear();
	}

	public static void Read(this ref ParticleSystem.MinMaxGradient minMaxGradient, NativeByteReader reader)
	{
		byte value = 0;
		reader.Serialize(ref value);
		switch ((ParticleSystemGradientMode)value)
		{
		case ParticleSystemGradientMode.Color:
		{
			float value10 = 0f;
			float value11 = 0f;
			float value12 = 0f;
			float value13 = 0f;
			reader.Serialize(ref value10);
			reader.Serialize(ref value11);
			reader.Serialize(ref value12);
			reader.Serialize(ref value13);
			minMaxGradient = new ParticleSystem.MinMaxGradient(new Color(value10, value11, value12, value13));
			break;
		}
		case ParticleSystemGradientMode.TwoColors:
		{
			float value2 = 0f;
			float value3 = 0f;
			float value4 = 0f;
			float value5 = 0f;
			reader.Serialize(ref value2);
			reader.Serialize(ref value3);
			reader.Serialize(ref value4);
			reader.Serialize(ref value5);
			float value6 = 0f;
			float value7 = 0f;
			float value8 = 0f;
			float value9 = 0f;
			reader.Serialize(ref value6);
			reader.Serialize(ref value7);
			reader.Serialize(ref value8);
			reader.Serialize(ref value9);
			minMaxGradient = new ParticleSystem.MinMaxGradient(new Color(value2, value3, value4, value5), new Color(value6, value7, value8, value9));
			break;
		}
		case ParticleSystemGradientMode.Gradient:
		case ParticleSystemGradientMode.RandomColor:
		{
			Gradient gradient3 = GenericPool<Gradient>.Get();
			gradient3.Read(reader);
			minMaxGradient = new ParticleSystem.MinMaxGradient(gradient3);
			_gradientsForRelease.Add(gradient3);
			break;
		}
		case ParticleSystemGradientMode.TwoGradients:
		{
			Gradient gradient = GenericPool<Gradient>.Get();
			gradient.Read(reader);
			Gradient gradient2 = GenericPool<Gradient>.Get();
			gradient2.Read(reader);
			minMaxGradient = new ParticleSystem.MinMaxGradient(gradient, gradient2);
			_gradientsForRelease.Add(gradient);
			_gradientsForRelease.Add(gradient2);
			break;
		}
		default:
			throw new Exception("MinMaxGradientSerializer: Unsupported gradient mode");
		}
	}
}
