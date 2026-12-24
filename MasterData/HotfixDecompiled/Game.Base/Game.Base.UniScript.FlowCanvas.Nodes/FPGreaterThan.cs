namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name(">", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Greater Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPGreaterThan : PureFunctionNode<bool, FP, FP>, IMemoryPackable<FPGreaterThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPGreaterThanFormatter : MemoryPackFormatter<FPGreaterThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPGreaterThan value)
			{
				FPGreaterThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPGreaterThan value)
			{
				FPGreaterThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPGreaterThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(FP a, FP b)
		{
			return (a) > (b);
		}

		static FPGreaterThan()
		{
			FPGreaterThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_132_default;
			__obf_state_132_3:
				if (!MemoryPackFormatterProvider.IsRegistered<FPGreaterThan[]>())
				{
					goto __obf_state_132_0;
				}
				return;
			__obf_state_132_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPGreaterThan>)(new FPGreaterThanFormatter()));
				goto IL_002c;
			__obf_state_132_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPGreaterThan[]>)(new ArrayFormatter<FPGreaterThan>()));
				return;
			__obf_state_132_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FPGreaterThan>())
					{
						goto __obf_state_132_2;
					}
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_132_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPGreaterThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPGreaterThan? value)
		{
			int num = 2;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPGreaterThan)), ((b2)), ((b)));
					return;
				case 7:
					if (value == null)
					{
						goto IL_012c;
					}
					return;
				case 1:
					num3 = 0;
					goto IL_013f;
				case 4:
					b2 = (byte)num2;
					num = ((b == b2) ? 5 : 9);
					break;
				case 10:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 5:
					if (value == null)
					{
						goto IL_012c;
					}
					return;
				case 6:
					num3 = 0;
					goto IL_013f;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 6);
					}
					else
					{
						num = 3;
					}
					break;
				case 3:
					value = null;
					return;
				case 0:
					value = new FPGreaterThan();
					_ = MemoryPackSerializer.release;
					return;
				case 9:
					{
						num = ((b > b2) ? 8 : 10);
						break;
					}
					IL_013f:
					num2 = num3;
					num = 4;
					break;
					IL_012c:
					num = 0;
					break;
				}
			}
		}
	}
}
