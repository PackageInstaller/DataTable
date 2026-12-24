namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Any")]
	[Name("<", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Any Less Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class AnyLessThan : PureFunctionNode<bool, IComparable, IComparable>, IMemoryPackable<AnyLessThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnyLessThanFormatter : MemoryPackFormatter<AnyLessThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyLessThan value)
			{
				AnyLessThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnyLessThan value)
			{
				AnyLessThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(AnyLessThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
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
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return a.CompareTo(b) == -1;
			}
			TraceRt.E0((211944166));
			goto IL_0032;
		}

		static AnyLessThan()
		{
			AnyLessThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_124_default;
			__obf_state_124_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyLessThan>)(new AnyLessThanFormatter()));
				goto IL_006c;
			__obf_state_124_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AnyLessThan>())
				{
					goto __obf_state_124_3;
				}
				goto IL_006c;
			__obf_state_124_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AnyLessThan[]>())
				{
					goto __obf_state_124_2;
				}
				return;
			__obf_state_124_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyLessThan[]>)(new ArrayFormatter<AnyLessThan>()));
					return;
				}
			IL_006c:
				goto __obf_state_124_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyLessThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnyLessThan? value)
		{
			int num = 5;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
					b2 = (byte)num2;
					num = ((b != b2) ? 8 : 9);
					break;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AnyLessThan)), ((b2)), ((b)));
					return;
				case 7:
					value = new AnyLessThan();
					_ = MemoryPackSerializer.release;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 1);
					}
					else
					{
						num = 4;
					}
					break;
				case 1:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014e;
				case 2:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 10;
					break;
				case 10:
					if (value == null)
					{
						goto IL_0098;
					}
					return;
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014e;
				case 8:
					num = ((b > b2) ? 0 : 2);
					break;
				case 9:
					if (value == null)
					{
						goto IL_0098;
					}
					return;
				case 4:
					{
						value = null;
						return;
					}
					IL_0098:
					num = 7;
					break;
					IL_014e:
					num2 = num3;
					num = 6;
					break;
				}
			}
		}
	}
}
