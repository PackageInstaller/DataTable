namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Boolean")]
	[Name("≠", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Boolean Not Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class BooleanNotEqual : PureFunctionNode<bool, bool, bool>, IMemoryPackable<BooleanNotEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BooleanNotEqualFormatter : MemoryPackFormatter<BooleanNotEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BooleanNotEqual value)
			{
				BooleanNotEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BooleanNotEqual value)
			{
				BooleanNotEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BooleanNotEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(bool a, bool b)
		{
			return ((a == b) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		static BooleanNotEqual()
		{
			BooleanNotEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_150_default;
			__obf_state_150_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BooleanNotEqual>())
				{
					goto __obf_state_150_0;
				}
				goto IL_0042;
			__obf_state_150_2:
				if (!MemoryPackFormatterProvider.IsRegistered<BooleanNotEqual[]>())
				{
					goto __obf_state_150_1;
				}
				return;
			__obf_state_150_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BooleanNotEqual>)(new BooleanNotEqualFormatter()));
				goto IL_0042;
			__obf_state_150_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BooleanNotEqual[]>)(new ArrayFormatter<BooleanNotEqual>()));
					return;
				}
			IL_0042:
				goto __obf_state_150_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BooleanNotEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BooleanNotEqual? value)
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
				case 10:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 8;
					break;
				case 3:
					num2 = 0;
					goto IL_0148;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BooleanNotEqual)), ((b2)), ((b)));
					return;
				case 6:
					value = new BooleanNotEqual();
					_ = MemoryPackSerializer.release;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 3 : 9);
					}
					else
					{
						num = 0;
					}
					break;
				case 0:
					value = null;
					return;
				case 7:
					b2 = (byte)num3;
					num = ((b == b2) ? 5 : 1);
					break;
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0148;
				case 8:
					if (value == null)
					{
						goto IL_011a;
					}
					return;
				case 1:
					num = ((b > b2) ? 4 : 10);
					break;
				case 5:
					{
						if (value == null)
						{
							goto IL_011a;
						}
						return;
					}
					IL_0148:
					num3 = num2;
					num = 7;
					break;
					IL_011a:
					num = 6;
					break;
				}
			}
		}
	}
}
