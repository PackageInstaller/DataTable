namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("=", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorEqual : PureFunctionNode<bool, TSVector, TSVector>, IMemoryPackable<TSVectorEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorEqualFormatter : MemoryPackFormatter<TSVectorEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorEqual value)
			{
				TSVectorEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorEqual value)
			{
				TSVectorEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(TSVector a, TSVector b)
		{
			return (a) == (b);
		}

		static TSVectorEqual()
		{
			TSVectorEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_157_default;
			__obf_state_157_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorEqual[]>)(new ArrayFormatter<TSVectorEqual>()));
				return;
			__obf_state_157_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorEqual>())
				{
					goto __obf_state_157_2;
				}
				goto IL_005e;
			__obf_state_157_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorEqual>)(new TSVectorEqualFormatter()));
				goto IL_005e;
			__obf_state_157_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TSVectorEqual[]>())
					{
						goto __obf_state_157_3;
					}
					return;
				}
			IL_005e:
				goto __obf_state_157_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorEqual? value)
		{
			int num = 6;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					value = null;
					return;
				case 10:
					value = new TSVectorEqual();
					_ = MemoryPackSerializer.release;
					return;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorEqual)), ((b2)), ((b)));
					return;
				case 3:
					b2 = (byte)num2;
					num = ((b != b2) ? 5 : 4);
					break;
				case 8:
					if (value == null)
					{
						goto IL_006a;
					}
					return;
				case 5:
					num = ((b <= b2) ? 7 : 0);
					break;
				case 4:
					if (value == null)
					{
						goto IL_006a;
					}
					return;
				case 9:
					num3 = 0;
					goto IL_0145;
				case 1:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0145;
				case 7:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 8;
					break;
				default:
					{
						if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num = (MemoryPackSerializer.release ? 9 : 1);
						}
						else
						{
							num = 2;
						}
						break;
					}
					IL_006a:
					num = 10;
					break;
					IL_0145:
					num2 = num3;
					num = 3;
					break;
				}
			}
		}
	}
}
