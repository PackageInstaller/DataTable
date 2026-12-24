namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("Invert", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector Invert the input ( value = value * -1 )", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorInvert : PureFunctionNode<TSVector, TSVector>, IMemoryPackable<TSVectorInvert>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorInvertFormatter : MemoryPackFormatter<TSVectorInvert>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorInvert value)
			{
				TSVectorInvert.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorInvert value)
			{
				TSVectorInvert.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorInvert?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override TSVector Invoke(TSVector value)
		{
			return (value) * ((FP)(-1));
		}

		static TSVectorInvert()
		{
			TSVectorInvert.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_166_default;
			__obf_state_166_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorInvert[]>)(new ArrayFormatter<TSVectorInvert>()));
				return;
			__obf_state_166_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorInvert>())
				{
					goto __obf_state_166_1;
				}
				goto IL_005e;
			__obf_state_166_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorInvert>)(new TSVectorInvertFormatter()));
				goto IL_005e;
			__obf_state_166_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TSVectorInvert[]>())
					{
						goto __obf_state_166_3;
					}
					return;
				}
			IL_005e:
				goto __obf_state_166_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorInvert? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorInvert? value)
		{
			int num = 4;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 5:
					value = null;
					return;
				case 0:
					num = ((b > b2) ? 2 : 8);
					break;
				case 9:
					b2 = (byte)num2;
					num = ((b != b2) ? 0 : 10);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 3);
					}
					else
					{
						num = 5;
					}
					break;
				case 3:
					num3 = 0;
					goto IL_0139;
				case 6:
					value = new TSVectorInvert();
					_ = MemoryPackSerializer.release;
					return;
				case 10:
					if (value == null)
					{
						goto IL_0050;
					}
					return;
				case 7:
					if (value == null)
					{
						goto IL_0050;
					}
					return;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorInvert)), ((b2)), ((b)));
					return;
				case 1:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0139;
				case 8:
					{
						_ = value;
						if (b != 0)
						{
							_ = MemoryPackSerializer.release;
						}
						num = 7;
						break;
					}
					IL_0050:
					num = 6;
					break;
					IL_0139:
					num2 = num3;
					num = 9;
					break;
				}
			}
		}
	}
}
