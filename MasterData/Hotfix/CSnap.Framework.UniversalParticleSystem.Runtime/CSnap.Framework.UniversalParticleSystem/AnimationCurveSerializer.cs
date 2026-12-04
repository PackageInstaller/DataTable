using CSnap.Util;
using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class AnimationCurveSerializer
{
	public static void Read(this AnimationCurve curve, NativeByteReader reader)
	{
		int value = 0;
		reader.Serialize(ref value);
		Keyframe[] array = SizedArrayPool<Keyframe>.Shared.Rent(value);
		for (int i = 0; i < value; i++)
		{
			array[i].Read(reader);
		}
		curve.keys = array;
		SizedArrayPool<Keyframe>.Shared.Return(array);
		byte value2 = 0;
		reader.Serialize(ref value2);
		curve.preWrapMode = (WrapMode)value2;
		byte value3 = 0;
		reader.Serialize(ref value3);
		curve.postWrapMode = (WrapMode)value3;
	}
}
