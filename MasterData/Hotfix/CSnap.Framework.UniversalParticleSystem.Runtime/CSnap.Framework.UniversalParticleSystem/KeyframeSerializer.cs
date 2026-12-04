using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class KeyframeSerializer
{
	public static void Read(this ref Keyframe keyframe, NativeByteReader reader)
	{
		float value = 0f;
		reader.Serialize(ref value);
		float value2 = 0f;
		reader.Serialize(ref value2);
		float value3 = 0f;
		reader.Serialize(ref value3);
		float value4 = 0f;
		reader.Serialize(ref value4);
		float value5 = 0f;
		reader.Serialize(ref value5);
		float value6 = 0f;
		reader.Serialize(ref value6);
		keyframe = new Keyframe(value, value2, value3, value4, value5, value6);
	}
}
