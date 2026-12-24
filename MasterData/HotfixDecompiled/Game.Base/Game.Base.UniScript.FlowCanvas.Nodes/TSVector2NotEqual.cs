namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector2")]
	[Name("≠", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector2 Not Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVector2NotEqual : PureFunctionNode<bool, TSVector2, TSVector2>, IMemoryPackable<TSVector2NotEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVector2NotEqualFormatter : MemoryPackFormatter<TSVector2NotEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVector2NotEqual value)
			{
				TSVector2NotEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVector2NotEqual value)
			{
				TSVector2NotEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVector2NotEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(TSVector2 a, TSVector2 b)
		{
			return (a) != (b);
		}

		static TSVector2NotEqual()
		{
			TSVector2NotEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_167_default;
			__obf_state_167_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVector2NotEqual>())
				{
					goto __obf_state_167_2;
				}
				goto IL_004d;
			__obf_state_167_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVector2NotEqual[]>)(new ArrayFormatter<TSVector2NotEqual>()));
				return;
			__obf_state_167_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVector2NotEqual[]>())
				{
					goto __obf_state_167_1;
				}
				return;
			__obf_state_167_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVector2NotEqual>)(new TSVector2NotEqualFormatter()));
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_167_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVector2NotEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVector2NotEqual? value)
		{
			int num = 1;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 10:
					num3 = 0;
					goto IL_0142;
				case 3:
					value = null;
					return;
				case 4:
					b2 = (byte)num2;
					num = ((b != b2) ? 9 : 5);
					break;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVector2NotEqual)), ((b2)), ((b)));
					return;
				case 7:
					if (value == null)
					{
						goto IL_0075;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 2 : 10);
					}
					else
					{
						num = 3;
					}
					break;
				case 2:
					num3 = 0;
					goto IL_0142;
				case 5:
					if (value == null)
					{
						goto IL_0075;
					}
					return;
				case 9:
					num = ((b <= b2) ? 6 : 8);
					break;
				case 0:
					{
						value = new TSVector2NotEqual();
						_ = MemoryPackSerializer.release;
						return;
					}
					IL_0142:
					num2 = num3;
					num = 4;
					break;
					IL_0075:
					num = 0;
					break;
				}
			}
		}
	}
}
