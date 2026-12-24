namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("+", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Add", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerAdd : PureFunctionNode<int, int, int>, IMemoryPackable<IntegerAdd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerAddFormatter : MemoryPackFormatter<IntegerAdd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerAdd value)
			{
				IntegerAdd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerAdd value)
			{
				IntegerAdd.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerAdd?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override int Invoke(int a, int b)
		{
			return a + b;
		}

		static IntegerAdd()
		{
			IntegerAdd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_137_default;
			__obf_state_137_3:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerAdd[]>())
				{
					goto __obf_state_137_0;
				}
				return;
			__obf_state_137_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerAdd[]>)(new ArrayFormatter<IntegerAdd>()));
				return;
			__obf_state_137_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerAdd>)(new IntegerAddFormatter()));
				goto IL_003c;
			__obf_state_137_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<IntegerAdd>())
					{
						goto __obf_state_137_2;
					}
					goto IL_003c;
				}
			IL_003c:
				goto __obf_state_137_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerAdd? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerAdd? value)
		{
			int num = 8;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 7);
					}
					else
					{
						num = 1;
					}
					break;
				case 7:
					num3 = 0;
					goto IL_013f;
				case 2:
					num3 = 0;
					goto IL_013f;
				case 1:
					value = null;
					return;
				case 9:
					if (value == null)
					{
						goto IL_00e4;
					}
					return;
				case 4:
					if (value == null)
					{
						goto IL_00e4;
					}
					return;
				case 0:
					num = ((b2 > b) ? 6 : 3);
					break;
				case 10:
					value = new IntegerAdd();
					_ = MemoryPackSerializer.release;
					return;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerAdd)), ((b)), ((b2)));
					return;
				case 3:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 4;
					break;
				case 5:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 0 : 9);
						break;
					}
					IL_00e4:
					num = 10;
					break;
					IL_013f:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}
	}
}
