namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Any")]
	[Name(">", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Any Greater Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class AnyGreaterThan : PureFunctionNode<bool, IComparable, IComparable>, IMemoryPackable<AnyGreaterThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnyGreaterThanFormatter : MemoryPackFormatter<AnyGreaterThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyGreaterThan value)
			{
				AnyGreaterThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnyGreaterThan value)
			{
				AnyGreaterThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(AnyGreaterThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(IComparable a, IComparable b)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return a.CompareTo(b) == (1);
			}
			TraceRt.E0((80231053));
			goto IL_0018;
		}

		static AnyGreaterThan()
		{
			AnyGreaterThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_122_default;
			__obf_state_122_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyGreaterThan[]>)(new ArrayFormatter<AnyGreaterThan>()));
				return;
			__obf_state_122_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AnyGreaterThan>())
				{
					goto __obf_state_122_0;
				}
				goto IL_002f;
			__obf_state_122_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyGreaterThan>)(new AnyGreaterThanFormatter()));
				goto IL_002f;
			__obf_state_122_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnyGreaterThan[]>())
					{
						goto __obf_state_122_1;
					}
					return;
				}
			IL_002f:
				goto __obf_state_122_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyGreaterThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnyGreaterThan? value)
		{
			int num = 7;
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
						num = ((!MemoryPackSerializer.release) ? 9 : 10);
					}
					else
					{
						num = 0;
					}
					break;
				case 1:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 4;
					break;
				case 8:
					num = ((b2 > b) ? 6 : 1);
					break;
				case 4:
					if (value == null)
					{
						goto IL_0140;
					}
					return;
				case 9:
					num3 = 0;
					goto IL_014b;
				case 5:
					if (value == null)
					{
						goto IL_0140;
					}
					return;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AnyGreaterThan)), ((b)), ((b2)));
					return;
				case 0:
					value = null;
					return;
				case 10:
					num3 = 0;
					goto IL_014b;
				case 2:
					b = (byte)num2;
					num = ((b2 != b) ? 8 : 5);
					break;
				case 3:
					{
						value = new AnyGreaterThan();
						_ = MemoryPackSerializer.release;
						return;
					}
					IL_014b:
					num2 = num3;
					num = 2;
					break;
					IL_0140:
					num = 3;
					break;
				}
			}
		}
	}
}
