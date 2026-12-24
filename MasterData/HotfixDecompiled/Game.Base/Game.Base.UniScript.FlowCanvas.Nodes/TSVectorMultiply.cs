namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("×", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector Multiply", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorMultiply : PureFunctionNode<TSVector, TSVector, FP>, IMemoryPackable<TSVectorMultiply>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorMultiplyFormatter : MemoryPackFormatter<TSVectorMultiply>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorMultiply value)
			{
				TSVectorMultiply.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorMultiply value)
			{
				TSVectorMultiply.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorMultiply?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override TSVector Invoke(TSVector a, FP b)
		{
			return (a) * (b);
		}

		static TSVectorMultiply()
		{
			TSVectorMultiply.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_162_default;
			__obf_state_162_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorMultiply>())
				{
					goto __obf_state_162_2;
				}
				goto IL_006c;
			__obf_state_162_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorMultiply[]>)(new ArrayFormatter<TSVectorMultiply>()));
				return;
			__obf_state_162_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorMultiply>)(new TSVectorMultiplyFormatter()));
				goto IL_006c;
			__obf_state_162_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TSVectorMultiply[]>())
					{
						goto __obf_state_162_3;
					}
					return;
				}
			IL_006c:
				goto __obf_state_162_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorMultiply? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorMultiply? value)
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
				case 5:
					value = new TSVectorMultiply();
					_ = MemoryPackSerializer.release;
					return;
				case 10:
					if (value == null)
					{
						goto IL_0133;
					}
					return;
				case 4:
					num = ((b <= b2) ? 6 : 1);
					break;
				case 6:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 7:
					if (value == null)
					{
						goto IL_0133;
					}
					return;
				case 8:
					value = null;
					return;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorMultiply)), ((b2)), ((b)));
					return;
				case 0:
					num3 = 0;
					goto IL_0154;
				case 9:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0154;
				case 3:
					b2 = (byte)num2;
					num = ((b == b2) ? 10 : 4);
					break;
				default:
					{
						if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num = ((!MemoryPackSerializer.release) ? 9 : 0);
						}
						else
						{
							num = 8;
						}
						break;
					}
					IL_0133:
					num = 5;
					break;
					IL_0154:
					num2 = num3;
					num = 3;
					break;
				}
			}
		}
	}
}
