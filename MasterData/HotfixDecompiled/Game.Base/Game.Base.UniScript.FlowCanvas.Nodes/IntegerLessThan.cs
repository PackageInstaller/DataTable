namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("<", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Less Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerLessThan : PureFunctionNode<bool, int, int>, IMemoryPackable<IntegerLessThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerLessThanFormatter : MemoryPackFormatter<IntegerLessThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerLessThan value)
			{
				IntegerLessThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerLessThan value)
			{
				IntegerLessThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerLessThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(int a, int b)
		{
			return a < b;
		}

		static IntegerLessThan()
		{
			IntegerLessThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_143_default;
			__obf_state_143_1:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerLessThan[]>())
				{
					goto __obf_state_143_2;
				}
				return;
			__obf_state_143_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerLessThan>)(new IntegerLessThanFormatter()));
				goto IL_004d;
			__obf_state_143_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerLessThan[]>)(new ArrayFormatter<IntegerLessThan>()));
				return;
			__obf_state_143_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<IntegerLessThan>())
					{
						goto __obf_state_143_3;
					}
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_143_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerLessThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerLessThan? value)
		{
			int num = 7;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					value = new IntegerLessThan();
					_ = MemoryPackSerializer.release;
					return;
				case 4:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 0;
					break;
				case 8:
					value = null;
					return;
				case 6:
					num = ((b > b2) ? 1 : 4);
					break;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerLessThan)), ((b2)), ((b)));
					return;
				case 9:
					b2 = (byte)num3;
					num = ((b != b2) ? 6 : 5);
					break;
				case 0:
					if (value == null)
					{
						goto IL_00b6;
					}
					return;
				case 3:
					num2 = 0;
					goto IL_0130;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 3 : 10);
					}
					else
					{
						num = 8;
					}
					break;
				case 5:
					if (value == null)
					{
						goto IL_00b6;
					}
					return;
				case 10:
					{
						num2 = 0;
						goto IL_0130;
					}
					IL_0130:
					num3 = num2;
					num = 9;
					break;
					IL_00b6:
					num = 2;
					break;
				}
			}
		}
	}
}
