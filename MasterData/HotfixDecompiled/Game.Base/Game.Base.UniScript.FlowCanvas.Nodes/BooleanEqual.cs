namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Boolean")]
	[Name("=", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Boolean Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class BooleanEqual : PureFunctionNode<bool, bool, bool>, IMemoryPackable<BooleanEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BooleanEqualFormatter : MemoryPackFormatter<BooleanEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BooleanEqual value)
			{
				BooleanEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BooleanEqual value)
			{
				BooleanEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BooleanEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(bool a, bool b)
		{
			return a == b;
		}

		static BooleanEqual()
		{
			BooleanEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_149_default;
			__obf_state_149_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BooleanEqual[]>)(new ArrayFormatter<BooleanEqual>()));
				return;
			__obf_state_149_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BooleanEqual>)(new BooleanEqualFormatter()));
				goto IL_0064;
			__obf_state_149_0:
				if (!MemoryPackFormatterProvider.IsRegistered<BooleanEqual[]>())
				{
					goto __obf_state_149_1;
				}
				return;
			__obf_state_149_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<BooleanEqual>())
					{
						goto __obf_state_149_3;
					}
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_149_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BooleanEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BooleanEqual? value)
		{
			int num = 6;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 0 : 4);
					}
					else
					{
						num = 8;
					}
					break;
				case 8:
					value = null;
					return;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BooleanEqual)), ((b2)), ((b)));
					return;
				case 9:
					if (value == null)
					{
						goto IL_00de;
					}
					return;
				case 4:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013c;
				case 0:
					num3 = 0;
					goto IL_013c;
				case 5:
					b2 = (byte)num2;
					num = ((b != b2) ? 10 : 9);
					break;
				case 10:
					num = ((b > b2) ? 3 : 1);
					break;
				case 7:
					if (value == null)
					{
						goto IL_00de;
					}
					return;
				case 1:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 2:
					{
						value = new BooleanEqual();
						_ = MemoryPackSerializer.release;
						return;
					}
					IL_013c:
					num2 = num3;
					num = 5;
					break;
					IL_00de:
					num = 2;
					break;
				}
			}
		}
	}
}
