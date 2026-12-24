namespace Game.Base.Serialize
{
	[Preserve]
	internal sealed class KeyframeFormatter : MemoryPackFormatter<Keyframe>
	{
		[Preserve]
		public unsafe override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Keyframe value)
		{
			writer.WriteUnmanaged<float, float, float, float, WeightedMode, float, float>(((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->time, ((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->value, ((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->inTangent, ((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->outTangent, ((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->weightedMode, ((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->inWeight, ((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->outWeight);
		}

		[Preserve]
		public unsafe override void Deserialize(ref MemoryPackReader reader, ref Keyframe value)
		{
			float num = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			int num5 = default;
			float num6 = default;
			float num7 = default;
			((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, float, float, float, int, float, float>(out *(float*)((UIntPtr)(&num)), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)), out *(float*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num5)), out *(float*)((UIntPtr)(&num6)), out *(float*)((UIntPtr)(&num7)));
			((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->time = (num);
			((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->value = (num2);
			((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->inTangent = (num3);
			((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->outTangent = (num4);
			((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->weightedMode = (WeightedMode)(num5);
			((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->inWeight = (num6);
			((Keyframe*)((nint)Unsafe.AsPointer(ref value)))->outWeight = (num7);
		}
	}
}
