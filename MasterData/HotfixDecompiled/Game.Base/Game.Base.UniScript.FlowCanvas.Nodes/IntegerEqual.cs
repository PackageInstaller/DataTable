namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("=", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerEqual : PureFunctionNode<bool, int, int>, IMemoryPackable<IntegerEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerEqualFormatter : MemoryPackFormatter<IntegerEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerEqual value)
			{
				IntegerEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerEqual value)
			{
				IntegerEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(int a, int b)
		{
			return a == b;
		}

		static IntegerEqual()
		{
			IntegerEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_145_default;
			__obf_state_145_1:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerEqual[]>())
				{
					goto __obf_state_145_3;
				}
				return;
			__obf_state_145_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerEqual>)(new IntegerEqualFormatter()));
				goto IL_002c;
			__obf_state_145_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerEqual>())
				{
					goto __obf_state_145_2;
				}
				goto IL_002c;
			__obf_state_145_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerEqual[]>)(new ArrayFormatter<IntegerEqual>()));
					return;
				}
			IL_002c:
				goto __obf_state_145_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerEqual? value)
		{
			int num = 2;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					value = new IntegerEqual();
					_ = MemoryPackSerializer.release;
					return;
				case 9:
					num = ((b > b2) ? 6 : 8);
					break;
				case 4:
					num2 = 0;
					goto IL_013f;
				case 8:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 1;
					break;
				case 10:
					num2 = 0;
					goto IL_013f;
				case 5:
					value = null;
					return;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerEqual)), ((b2)), ((b)));
					return;
				case 7:
					b2 = (byte)num3;
					num = ((b != b2) ? 9 : 0);
					break;
				case 0:
					if (value == null)
					{
						goto IL_0129;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 10);
					}
					else
					{
						num = 5;
					}
					break;
				case 1:
					{
						if (value == null)
						{
							goto IL_0129;
						}
						return;
					}
					IL_0129:
					num = 3;
					break;
					IL_013f:
					num3 = num2;
					num = 7;
					break;
				}
			}
		}
	}
}
