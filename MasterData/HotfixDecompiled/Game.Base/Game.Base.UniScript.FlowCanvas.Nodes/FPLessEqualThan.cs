namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("≤", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Less Or Equal Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPLessEqualThan : PureFunctionNode<bool, FP, FP>, IMemoryPackable<FPLessEqualThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPLessEqualThanFormatter : MemoryPackFormatter<FPLessEqualThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPLessEqualThan value)
			{
				FPLessEqualThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPLessEqualThan value)
			{
				FPLessEqualThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPLessEqualThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(FP a, FP b)
		{
			return (a) <= (b);
		}

		static FPLessEqualThan()
		{
			FPLessEqualThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPLessEqualThan[]>)(new ArrayFormatter<FPLessEqualThan>()));
					return;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<FPLessEqualThan[]>())
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPLessEqualThan>)(new FPLessEqualThanFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<FPLessEqualThan>())
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPLessEqualThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPLessEqualThan? value)
		{
			int num = 1;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					num = ((b <= b2) ? 10 : 8);
					break;
				case 5:
					value = null;
					return;
				case 3:
					if (value == null)
					{
						goto IL_00c7;
					}
					return;
				case 4:
					num2 = 0;
					goto IL_013f;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 6);
					}
					else
					{
						num = 5;
					}
					break;
				case 2:
					if (value == null)
					{
						goto IL_00c7;
					}
					return;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPLessEqualThan)), ((b2)), ((b)));
					return;
				case 7:
					b2 = (byte)num3;
					num = ((b == b2) ? 2 : 9);
					break;
				case 10:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 3;
					break;
				case 0:
					value = new FPLessEqualThan();
					_ = MemoryPackSerializer.release;
					return;
				case 6:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_013f;
					}
					IL_013f:
					num3 = num2;
					num = 7;
					break;
					IL_00c7:
					num = 0;
					break;
				}
			}
		}
	}
}
