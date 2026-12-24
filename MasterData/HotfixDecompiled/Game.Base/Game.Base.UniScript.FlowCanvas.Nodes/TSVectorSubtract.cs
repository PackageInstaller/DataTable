namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("-", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector Subtract", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorSubtract : PureFunctionNode<TSVector, TSVector, TSVector>, IMemoryPackable<TSVectorSubtract>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorSubtractFormatter : MemoryPackFormatter<TSVectorSubtract>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorSubtract value)
			{
				TSVectorSubtract.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorSubtract value)
			{
				TSVectorSubtract.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorSubtract?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override TSVector Invoke(TSVector a, TSVector b)
		{
			return (a) - (b);
		}

		static TSVectorSubtract()
		{
			TSVectorSubtract.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_161_default;
			__obf_state_161_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorSubtract>)(new TSVectorSubtractFormatter()));
				goto IL_0026;
			__obf_state_161_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorSubtract>())
				{
					goto __obf_state_161_2;
				}
				goto IL_0026;
			__obf_state_161_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorSubtract[]>)(new ArrayFormatter<TSVectorSubtract>()));
				return;
			__obf_state_161_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TSVectorSubtract[]>())
					{
						goto __obf_state_161_3;
					}
					return;
				}
			IL_0026:
				goto __obf_state_161_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorSubtract? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorSubtract? value)
		{
			int num = 2;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 10:
					value = null;
					return;
				case 5:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 0);
					}
					else
					{
						num = 10;
					}
					break;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0154;
				case 9:
					num = ((b2 > b) ? 6 : 5);
					break;
				case 7:
					if (value == null)
					{
						goto IL_011c;
					}
					return;
				case 3:
					if (value == null)
					{
						goto IL_011c;
					}
					return;
				case 1:
					b = (byte)num3;
					num = ((b2 == b) ? 3 : 9);
					break;
				case 8:
					value = new TSVectorSubtract();
					_ = MemoryPackSerializer.release;
					return;
				case 0:
					num2 = 0;
					goto IL_0154;
				case 6:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorSubtract)), ((b)), ((b2)));
						return;
					}
					IL_0154:
					num3 = num2;
					num = 1;
					break;
					IL_011c:
					num = 8;
					break;
				}
			}
		}
	}
}
