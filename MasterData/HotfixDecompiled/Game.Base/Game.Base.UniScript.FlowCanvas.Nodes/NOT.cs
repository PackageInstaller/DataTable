namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Boolean")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Inverts the input", "")]
	[MemoryPackable(GenerateType.Object)]
	public class NOT : PureFunctionNode<bool, bool>, IMemoryPackable<NOT>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class NOTFormatter : MemoryPackFormatter<NOT>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NOT value)
			{
				NOT.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref NOT value)
			{
				NOT.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(NOT?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(bool value)
		{
			return (value ? 1 : 0) == 0;
		}

		static NOT()
		{
			NOT.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_156_default;
			__obf_state_156_default:
				if (!MemoryPackFormatterProvider.IsRegistered<NOT>())
				{
					goto __obf_state_156_0;
				}
				goto IL_002c;
			__obf_state_156_2:
				if (!MemoryPackFormatterProvider.IsRegistered<NOT[]>())
				{
					goto __obf_state_156_1;
				}
				return;
			__obf_state_156_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<NOT>)(new NOTFormatter()));
				goto IL_002c;
			__obf_state_156_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<NOT[]>)(new ArrayFormatter<NOT>()));
					return;
				}
			IL_002c:
				goto __obf_state_156_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NOT? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref NOT? value)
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
				case 0:
					num = ((b2 <= b) ? 2 : 7);
					break;
				case 1:
					if (value == null)
					{
						goto IL_0048;
					}
					return;
				case 9:
					if (value == null)
					{
						goto IL_0048;
					}
					return;
				case 8:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0148;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 6);
					}
					else
					{
						num = 4;
					}
					break;
				case 3:
					value = new NOT();
					_ = MemoryPackSerializer.release;
					return;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(NOT)), ((b)), ((b2)));
					return;
				case 4:
					value = null;
					return;
				case 2:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 9;
					break;
				case 6:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0148;
				case 5:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 0 : 1);
						break;
					}
					IL_0048:
					num = 3;
					break;
					IL_0148:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}
	}
}
