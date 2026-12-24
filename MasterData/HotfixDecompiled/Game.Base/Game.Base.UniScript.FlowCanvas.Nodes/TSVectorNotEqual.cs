namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("≠", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector Not Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorNotEqual : PureFunctionNode<bool, TSVector, TSVector>, IMemoryPackable<TSVectorNotEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorNotEqualFormatter : MemoryPackFormatter<TSVectorNotEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorNotEqual value)
			{
				TSVectorNotEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorNotEqual value)
			{
				TSVectorNotEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorNotEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(TSVector a, TSVector b)
		{
			return (a) != (b);
		}

		static TSVectorNotEqual()
		{
			TSVectorNotEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_159_default;
			__obf_state_159_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorNotEqual[]>)(new ArrayFormatter<TSVectorNotEqual>()));
				return;
			__obf_state_159_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorNotEqual>)(new TSVectorNotEqualFormatter()));
				goto IL_0066;
			__obf_state_159_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorNotEqual[]>())
				{
					goto __obf_state_159_0;
				}
				return;
			__obf_state_159_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TSVectorNotEqual>())
					{
						goto __obf_state_159_2;
					}
					goto IL_0066;
				}
			IL_0066:
				goto __obf_state_159_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorNotEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorNotEqual? value)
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
				case 10:
					num3 = 0;
					goto IL_0154;
				case 1:
					if (value == null)
					{
						goto IL_00fe;
					}
					return;
				case 7:
					value = new TSVectorNotEqual();
					_ = MemoryPackSerializer.release;
					return;
				case 2:
					if (value == null)
					{
						goto IL_00fe;
					}
					return;
				case 6:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 1;
					break;
				case 9:
					value = null;
					return;
				case 3:
					b2 = (byte)num2;
					num = ((b == b2) ? 2 : 5);
					break;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorNotEqual)), ((b2)), ((b)));
					return;
				case 5:
					num = ((b > b2) ? 0 : 6);
					break;
				case 8:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0154;
				default:
					{
						if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num = (MemoryPackSerializer.release ? 10 : 8);
						}
						else
						{
							num = 9;
						}
						break;
					}
					IL_0154:
					num2 = num3;
					num = 3;
					break;
					IL_00fe:
					num = 7;
					break;
				}
			}
		}
	}
}
