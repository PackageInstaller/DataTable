namespace Game.Base.Serialize
{
	[Preserve]
	internal sealed class GradientFormatter : MemoryPackFormatter<Gradient>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Gradient? value)
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			writer.WriteObjectHeader((byte)3);
			writer.WriteUnmanagedArray(((Gradient)(value)).colorKeys);
			writer.WriteUnmanagedArray(((Gradient)(value)).alphaKeys);
			writer.WriteUnmanaged<GradientMode>(((Gradient)(value)).mode);
		}

		[Preserve]
		public unsafe override void Deserialize(ref MemoryPackReader reader, ref Gradient? value)
		{
			int num = 0;
			byte b = default;
			GradientColorKey[] array = default;
			GradientAlphaKey[] array2 = default;
			GradientMode gradientMode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value = null;
					return;
				case 2:
					value = new Gradient();
					goto IL_0042;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((((byte)3)), ((b)));
					goto IL_002c;
				default:
					num = (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))) ? 6 : 1);
					break;
				case 5:
					array = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray<GradientColorKey>();
					array2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray<GradientAlphaKey>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GradientMode>(out *(GradientMode*)((UIntPtr)(&gradientMode)));
					if (value == null)
					{
						num = 2;
						break;
					}
					goto IL_0042;
				case 6:
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_002c;
				case 3:
					{
						((Gradient)(value)).colorKeys = (array);
						((Gradient)(value)).alphaKeys = (array2);
						((Gradient)(value)).mode = (GradientMode)((int)gradientMode);
						return;
					}
					IL_002c:
					num = 5;
					break;
					IL_0042:
					num = 3;
					break;
				}
			}
		}
	}
}
