namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("+", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Add", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPAdd : PureFunctionNode<FP, FP, FP>, IMemoryPackable<FPAdd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPAddFormatter : MemoryPackFormatter<FPAdd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPAdd value)
			{
				FPAdd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPAdd value)
			{
				FPAdd.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPAdd?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(FP a, FP b)
		{
			return (a) + (b);
		}

		static FPAdd()
		{
			FPAdd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_128_default;
			__obf_state_128_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPAdd>)(new FPAddFormatter()));
				goto IL_0048;
			__obf_state_128_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPAdd[]>)(new ArrayFormatter<FPAdd>()));
				return;
			__obf_state_128_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FPAdd>())
				{
					goto __obf_state_128_0;
				}
				goto IL_0048;
			__obf_state_128_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FPAdd[]>())
					{
						goto __obf_state_128_1;
					}
					return;
				}
			IL_0048:
				goto __obf_state_128_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPAdd? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPAdd? value)
		{
			int num = 10;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					if (value == null)
					{
						goto IL_00be;
					}
					return;
				case 2:
					num3 = 0;
					goto IL_013c;
				case 6:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 0);
					}
					else
					{
						num = 6;
					}
					break;
				case 9:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 4;
					break;
				case 0:
					num3 = 0;
					goto IL_013c;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPAdd)), ((b)), ((b2)));
					return;
				case 7:
					num = ((b2 > b) ? 5 : 9);
					break;
				case 3:
					if (value == null)
					{
						goto IL_00be;
					}
					return;
				case 1:
					b = (byte)num2;
					num = ((b2 == b) ? 3 : 7);
					break;
				case 8:
					{
						value = new FPAdd();
						_ = MemoryPackSerializer.release;
						return;
					}
					IL_013c:
					num2 = num3;
					num = 1;
					break;
					IL_00be:
					num = 8;
					break;
				}
			}
		}
	}
}
