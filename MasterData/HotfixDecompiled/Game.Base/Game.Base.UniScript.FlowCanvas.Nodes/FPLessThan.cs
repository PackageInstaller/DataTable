namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("<", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Less Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPLessThan : PureFunctionNode<bool, FP, FP>, IMemoryPackable<FPLessThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPLessThanFormatter : MemoryPackFormatter<FPLessThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPLessThan value)
			{
				FPLessThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPLessThan value)
			{
				FPLessThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPLessThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(FP a, FP b)
		{
			return (a) < (b);
		}

		static FPLessThan()
		{
			FPLessThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<FPLessThan[]>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<FPLessThan>())
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPLessThan[]>)(new ArrayFormatter<FPLessThan>()));
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPLessThan>)(new FPLessThanFormatter()));
					break;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPLessThan? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)ExprUtility.Multiply((-1691519837), (0)));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPLessThan? value)
		{
			int num = 4;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					if (value == null)
					{
						goto IL_011e;
					}
					return;
				case 5:
					b2 = (byte)num3;
					num = ((b != b2) ? 1 : 7);
					break;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPLessThan)), ((b2)), ((b)));
					return;
				case 3:
					num2 = 0;
					goto IL_014e;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 8);
					}
					else
					{
						num = 9;
					}
					break;
				case 6:
					if (value == null)
					{
						goto IL_011e;
					}
					return;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014e;
				case 1:
					num = ((b > b2) ? 2 : 10);
					break;
				case 0:
					value = new FPLessThan();
					_ = MemoryPackSerializer.release;
					return;
				case 10:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 6;
					break;
				case 9:
					{
						value = null;
						return;
					}
					IL_011e:
					num = 0;
					break;
					IL_014e:
					num3 = num2;
					num = 5;
					break;
				}
			}
		}
	}
}
