namespace Game.Base.Serialize
{
	[Preserve]
	internal sealed class RectOffsetFormatter : MemoryPackFormatter<RectOffset>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RectOffset? value)
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteUnmanagedWithObjectHeader<int, int, int, int>((byte)(4), ((RectOffset)(value)).left, ((RectOffset)(value)).right, ((RectOffset)(value)).top, ((RectOffset)(value)).bottom);
			}
		}

		[Preserve]
		public unsafe override void Deserialize(ref MemoryPackReader reader, ref RectOffset? value)
		{
			int num = 6;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num5)));
					num = ((value != null) ? 5 : 2);
					break;
				case 1:
					value = null;
					return;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((((byte)ExprUtility.Add((2018297415), (-2018297411)))), ((b)));
					goto IL_009b;
				case 2:
					value = new RectOffset(num2, num3, num4, num5);
					return;
				default:
					num = (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))) ? 3 : 1);
					break;
				case 3:
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_009b;
				case 5:
					{
						((RectOffset)(value)).left = (num2);
						((RectOffset)(value)).right = (num3);
						((RectOffset)(value)).top = (num4);
						((RectOffset)(value)).bottom = (num5);
						return;
					}
					IL_009b:
					num = 0;
					break;
				}
			}
		}
	}
}
