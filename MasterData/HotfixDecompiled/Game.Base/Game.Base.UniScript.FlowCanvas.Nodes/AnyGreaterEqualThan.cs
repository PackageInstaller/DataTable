namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Any")]
	[Name("≥", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Any Greater Or Equal Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class AnyGreaterEqualThan : PureFunctionNode<bool, IComparable, IComparable>, IMemoryPackable<AnyGreaterEqualThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnyGreaterEqualThanFormatter : MemoryPackFormatter<AnyGreaterEqualThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyGreaterEqualThan value)
			{
				AnyGreaterEqualThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnyGreaterEqualThan value)
			{
				AnyGreaterEqualThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(AnyGreaterEqualThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(IComparable a, IComparable b)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((a.CompareTo(b) == (1)) ? 3 : 1);
					continue;
				case 1:
					return object.Equals(a, b);
				case 3:
					return (byte)(1) != 0;
				}
				break;
			}
			TraceRt.E0((297362791));
			goto IL_0038;
		}

		static AnyGreaterEqualThan()
		{
			AnyGreaterEqualThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_123_default;
			__obf_state_123_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AnyGreaterEqualThan>())
				{
					goto __obf_state_123_0;
				}
				goto IL_0045;
			__obf_state_123_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyGreaterEqualThan[]>)(new ArrayFormatter<AnyGreaterEqualThan>()));
				return;
			__obf_state_123_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyGreaterEqualThan>)(new AnyGreaterEqualThanFormatter()));
				goto IL_0045;
			__obf_state_123_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnyGreaterEqualThan[]>())
					{
						goto __obf_state_123_2;
					}
					return;
				}
			IL_0045:
				goto __obf_state_123_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyGreaterEqualThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnyGreaterEqualThan? value)
		{
			int num = 2;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 7:
					if (value == null)
					{
						goto IL_00d2;
					}
					return;
				case 1:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0157;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AnyGreaterEqualThan)), ((b)), ((b2)));
					return;
				case 0:
					if (value == null)
					{
						goto IL_00d2;
					}
					return;
				case 10:
					value = new AnyGreaterEqualThan();
					_ = MemoryPackSerializer.release;
					return;
				case 8:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 9:
					num = ((b2 <= b) ? 8 : 6);
					break;
				case 3:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 5 : 1);
					}
					else
					{
						num = 3;
					}
					break;
				case 5:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0157;
				case 4:
					{
						b = (byte)num2;
						num = ((b2 == b) ? 0 : 9);
						break;
					}
					IL_00d2:
					num = 10;
					break;
					IL_0157:
					num2 = num3;
					num = 4;
					break;
				}
			}
		}
	}
}
