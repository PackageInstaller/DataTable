namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Any")]
	[Name("≤", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Any Less Or Equal Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class AnyLessEqualThan : PureFunctionNode<bool, IComparable, IComparable>, IMemoryPackable<AnyLessEqualThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnyLessEqualThanFormatter : MemoryPackFormatter<AnyLessEqualThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyLessEqualThan value)
			{
				AnyLessEqualThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnyLessEqualThan value)
			{
				AnyLessEqualThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(AnyLessEqualThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(IComparable a, IComparable b)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((a.CompareTo(b) != -1) ? 0 : 1);
					continue;
				case 0:
					return object.Equals(a, b);
				case 1:
					return (byte)(1) != 0;
				}
				break;
			}
			TraceRt.E0((667258961 ^ 0x23BFAA8F));
			goto IL_0071;
		}

		static AnyLessEqualThan()
		{
			AnyLessEqualThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_125_default;
			__obf_state_125_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AnyLessEqualThan[]>())
				{
					goto __obf_state_125_3;
				}
				return;
			__obf_state_125_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyLessEqualThan>)(new AnyLessEqualThanFormatter()));
				goto IL_0026;
			__obf_state_125_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyLessEqualThan[]>)(new ArrayFormatter<AnyLessEqualThan>()));
				return;
			__obf_state_125_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnyLessEqualThan>())
					{
						goto __obf_state_125_1;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_125_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyLessEqualThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnyLessEqualThan? value)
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
				case 0:
					value = new AnyLessEqualThan();
					_ = MemoryPackSerializer.release;
					return;
				case 6:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 2:
					value = null;
					return;
				case 5:
					num3 = 0;
					goto IL_013f;
				case 4:
					num3 = 0;
					goto IL_013f;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 5);
					}
					else
					{
						num = 2;
					}
					break;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AnyLessEqualThan)), ((b2)), ((b)));
					return;
				case 9:
					b2 = (byte)num2;
					num = ((b != b2) ? 10 : 3);
					break;
				case 10:
					num = ((b <= b2) ? 6 : 8);
					break;
				case 3:
					if (value == null)
					{
						goto IL_011e;
					}
					return;
				case 7:
					{
						if (value == null)
						{
							goto IL_011e;
						}
						return;
					}
					IL_011e:
					num = 0;
					break;
					IL_013f:
					num2 = num3;
					num = 9;
					break;
				}
			}
		}
	}
}
