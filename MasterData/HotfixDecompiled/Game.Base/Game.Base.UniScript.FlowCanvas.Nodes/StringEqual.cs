namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/String")]
	[Name("=", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("String Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class StringEqual : PureFunctionNode<bool, string, string>, IMemoryPackable<StringEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class StringEqualFormatter : MemoryPackFormatter<StringEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StringEqual value)
			{
				StringEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StringEqual value)
			{
				StringEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(StringEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(string a, string b)
		{
						goto __obf_state_168_default;
			__obf_state_168_2:
				return (byte)(0) != 0;
			__obf_state_168_5:
				if (string.IsNullOrEmpty(b))
				{
					goto __obf_state_168_4;
				}
				goto IL_0080;
			__obf_state_168_3:
				if (!string.IsNullOrEmpty(a))
				{
					goto __obf_state_168_6;
				}
				goto IL_006c;
			__obf_state_168_6:
				if (!string.IsNullOrEmpty(b))
				{
					goto __obf_state_168_0;
				}
				goto IL_006c;
			__obf_state_168_4:
				return (byte)(1) != 0;
			__obf_state_168_default:
				if (string.IsNullOrEmpty(a))
				{
					goto __obf_state_168_5;
				}
				goto IL_0080;
			__obf_state_168_0:
				{
					return a == b;
				}
			IL_0080:
				goto __obf_state_168_3;
			IL_006c:
				goto __obf_state_168_2;


		}

		static StringEqual()
		{
			StringEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_169_default;
			__obf_state_169_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StringEqual>)(new StringEqualFormatter()));
				goto IL_0063;
			__obf_state_169_0:
				if (!MemoryPackFormatterProvider.IsRegistered<StringEqual[]>())
				{
					goto __obf_state_169_1;
				}
				return;
			__obf_state_169_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StringEqual>())
				{
					goto __obf_state_169_2;
				}
				goto IL_0063;
			__obf_state_169_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<StringEqual[]>)(new ArrayFormatter<StringEqual>()));
					return;
				}
			IL_0063:
				goto __obf_state_169_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StringEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StringEqual? value)
		{
			int num = 10;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 5 : 8);
					}
					else
					{
						num = 4;
					}
					break;
				case 2:
					if (value == null)
					{
						goto IL_00a9;
					}
					return;
				case 7:
					if (value == null)
					{
						goto IL_00a9;
					}
					return;
				case 5:
					num2 = 0;
					goto IL_013f;
				case 6:
					value = new StringEqual();
					_ = MemoryPackSerializer.release;
					return;
				case 1:
					num = ((b2 > b) ? 0 : 9);
					break;
				case 9:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 4:
					value = null;
					return;
				case 3:
					b = (byte)num3;
					num = ((b2 != b) ? 1 : 2);
					break;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013f;
				case 0:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(StringEqual)), ((b)), ((b2)));
						return;
					}
					IL_013f:
					num3 = num2;
					num = 3;
					break;
					IL_00a9:
					num = 6;
					break;
				}
			}
		}
	}
}
