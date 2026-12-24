namespace Game.Base.Serialize
{
	[Preserve]
	internal sealed class AnimationCurveFormatter : MemoryPackFormatter<AnimationCurve>
	{
		public void WriteArray<T, TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, T?[]? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullCollectionHeader();
				return;
			}
			IMemoryPackFormatter<T> formatter = writer.GetFormatter<T>();
			writer.WriteCollectionHeader(value.Length);
			for (int num = 0; num < value.Length; num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
				formatter.Serialize(ref writer, ref value[num]);
			}
		}

		public unsafe void ReadArray<T>(ref MemoryPackReader reader, ref T?[]? value)
		{
			int num = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadCollectionHeader(out *(int*)((UIntPtr)(&num))))
			{
				value = null;
				return;
			}
			if (num == 0)
			{
				value = Array.Empty<T>();
				return;
			}
			if (value == null || value.Length != num)
			{
				value = new T[num];
			}
			IMemoryPackFormatter<T> formatter = reader.GetFormatter<T>();
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < num; i += 1)
			{
				formatter.Deserialize(ref reader, ref value[i]);
			}
		}

		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnimationCurve? value)
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			writer.WriteUnmanagedWithObjectHeader<WrapMode, WrapMode>((byte)3, ((AnimationCurve)(value)).preWrapMode, ((AnimationCurve)(value)).postWrapMode);
			WriteArray(ref writer, ((AnimationCurve)(value)).keys);
		}

		[Preserve]
		public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnimationCurve? value)
		{
			int num = 1;
			byte b = default;
			WrapMode wrapMode = default;
			WrapMode wrapMode2 = default;
			Keyframe[] array = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))) ? 4 : 3);
					break;
				case 0:
					value = new AnimationCurve();
					goto IL_003e;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<WrapMode, WrapMode>(out *(WrapMode*)((UIntPtr)(&wrapMode)), out *(WrapMode*)((UIntPtr)(&wrapMode2)));
					array = null;
					((AnimationCurveFormatter)(this)).ReadArray(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Keyframe[]?*)((UIntPtr)(&array)));
					if (value == null)
					{
						num = 0;
						break;
					}
					goto IL_003e;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((((byte)3)), ((b)));
					goto IL_0047;
				case 4:
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0047;
				case 3:
					value = null;
					return;
				case 2:
					{
						((AnimationCurve)(value)).preWrapMode = (WrapMode)((int)wrapMode);
						((AnimationCurve)(value)).postWrapMode = (WrapMode)((int)wrapMode2);
						((AnimationCurve)(value)).keys = (array);
						return;
					}
					IL_003e:
					num = 2;
					break;
					IL_0047:
					num = 6;
					break;
				}
			}
		}
	}
}
