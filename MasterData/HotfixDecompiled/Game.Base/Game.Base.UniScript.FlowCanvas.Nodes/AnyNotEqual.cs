namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Any")]
	[Name("≠", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Any Not Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class AnyNotEqual : PureFunctionNode<bool, object, object>, IMemoryPackable<AnyNotEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnyNotEqualFormatter : MemoryPackFormatter<AnyNotEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyNotEqual value)
			{
				AnyNotEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnyNotEqual value)
			{
				AnyNotEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(AnyNotEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(object a, object b)
		{
			return (ObjectUtils.AnyEquals((a), (b)) ? 1 : 0) == 0;
		}

		static AnyNotEqual()
		{
			AnyNotEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_127_default;
			__obf_state_127_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AnyNotEqual>())
				{
					goto __obf_state_127_2;
				}
				goto IL_002c;
			__obf_state_127_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyNotEqual[]>)(new ArrayFormatter<AnyNotEqual>()));
				return;
			__obf_state_127_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyNotEqual>)(new AnyNotEqualFormatter()));
				goto IL_002c;
			__obf_state_127_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnyNotEqual[]>())
					{
						goto __obf_state_127_0;
					}
					return;
				}
			IL_002c:
				goto __obf_state_127_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyNotEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnyNotEqual? value)
		{
			int num = 4;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AnyNotEqual)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 1);
					}
					else
					{
						num = 2;
					}
					break;
				case 2:
					value = null;
					return;
				case 7:
					value = new AnyNotEqual();
					_ = MemoryPackSerializer.release;
					return;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0148;
				case 6:
					num = ((b > b2) ? 9 : 0);
					break;
				case 8:
					if (value == null)
					{
						goto IL_012c;
					}
					return;
				case 5:
					b2 = (byte)num3;
					num = ((b == b2) ? 10 : 6);
					break;
				case 0:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 8;
					break;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0148;
				case 10:
					{
						if (value == null)
						{
							goto IL_012c;
						}
						return;
					}
					IL_0148:
					num3 = num2;
					num = 5;
					break;
					IL_012c:
					num = 7;
					break;
				}
			}
		}
	}
}
