using CSnap.Util;
using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class GradientSerializer
{
	public static void Read(this Gradient gradient, NativeByteReader reader)
	{
		byte value = 0;
		reader.Serialize(ref value);
		gradient.mode = (GradientMode)value;
		byte value2 = 0;
		reader.Serialize(ref value2);
		GradientColorKey[] array = SizedArrayPool<GradientColorKey>.Shared.Rent(value2);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Read(reader);
		}
		byte value3 = 0;
		reader.Serialize(ref value3);
		GradientAlphaKey[] array2 = SizedArrayPool<GradientAlphaKey>.Shared.Rent(value3);
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].Read(reader);
		}
		gradient.SetKeys(array, array2);
		SizedArrayPool<GradientAlphaKey>.Shared.Return(array2);
		SizedArrayPool<GradientColorKey>.Shared.Return(array);
	}
}
