using UnityEngine;

namespace Azur.Core.MMap;

public static class AnimationCurveExtensions
{
	public static void FromSource(this AnimationCurve self, AnimationCurve src)
	{
		self.keys = src.keys;
	}

	public static void ToBytes(this AnimationCurve self, IMemoryWriter writer)
	{
		Keyframe[] keys = self.keys;
		if (keys == null)
		{
			writer.Write(0);
			return;
		}
		writer.Write(keys.Length);
		for (int i = 0; i < keys.Length; i++)
		{
			writer.WriteUnmanaged(self.keys[i]);
		}
	}

	public static void FromBytes(this AnimationCurve self, IMemoryReader reader)
	{
		int num = reader.ReadInt32();
		if (num > 0)
		{
			Keyframe[] array = new Keyframe[num];
			self.keys = new Keyframe[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = reader.Read<Keyframe>();
			}
			self.keys = array;
		}
	}
}
