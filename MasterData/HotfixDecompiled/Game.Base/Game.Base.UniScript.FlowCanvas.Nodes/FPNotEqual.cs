namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("≠", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Not Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPNotEqual : PureFunctionNode<bool, FP, FP>, IMemoryPackable<FPNotEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPNotEqualFormatter : MemoryPackFormatter<FPNotEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPNotEqual value)
			{
				FPNotEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPNotEqual value)
			{
				FPNotEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPNotEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(FP a, FP b)
		{
			return (a) != (b);
		}

		static FPNotEqual()
		{
			FPNotEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPNotEqual[]>)(new ArrayFormatter<FPNotEqual>()));
					return;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<FPNotEqual[]>())
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPNotEqual>)(new FPNotEqualFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<FPNotEqual>())
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPNotEqual? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)(0));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPNotEqual? value)
		{
			int num = 6;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = 0;
					goto IL_0145;
				case 2:
					value = new FPNotEqual();
					_ = MemoryPackSerializer.release;
					return;
				case 8:
					if (value == null)
					{
						goto IL_0087;
					}
					return;
				case 5:
					num = ((b2 > b) ? 4 : 0);
					break;
				case 1:
					if (value == null)
					{
						goto IL_0087;
					}
					return;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPNotEqual)), ((b)), ((b2)));
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 9 : 3);
					}
					else
					{
						num = 7;
					}
					break;
				case 9:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0145;
				case 0:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 1;
					break;
				case 7:
					value = null;
					return;
				case 10:
					{
						b = (byte)num2;
						num = ((b2 == b) ? 8 : 5);
						break;
					}
					IL_0145:
					num2 = num3;
					num = 10;
					break;
					IL_0087:
					num = 2;
					break;
				}
			}
		}
	}
}
