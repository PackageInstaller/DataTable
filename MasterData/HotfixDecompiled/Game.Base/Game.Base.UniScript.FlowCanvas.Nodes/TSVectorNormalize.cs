namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("Normalize", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Vectro3 Normalize", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorNormalize : PureFunctionNode<TSVector, TSVector>, IMemoryPackable<TSVectorNormalize>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorNormalizeFormatter : MemoryPackFormatter<TSVectorNormalize>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorNormalize value)
			{
				TSVectorNormalize.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorNormalize value)
			{
				TSVectorNormalize.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorNormalize?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public unsafe override TSVector Invoke(TSVector a)
		{
			return ((TSVector*)((nint)(&a)))->normalized;
		}

		static TSVectorNormalize()
		{
			TSVectorNormalize.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_164_default;
			__obf_state_164_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorNormalize[]>())
				{
					goto __obf_state_164_1;
				}
				return;
			__obf_state_164_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorNormalize>)(new TSVectorNormalizeFormatter()));
				goto IL_004d;
			__obf_state_164_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorNormalize[]>)(new ArrayFormatter<TSVectorNormalize>()));
				return;
			__obf_state_164_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TSVectorNormalize>())
					{
						goto __obf_state_164_0;
					}
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_164_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorNormalize? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorNormalize? value)
		{
			int num = 0;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num3 = 0;
					goto IL_0148;
				case 9:
					value = new TSVectorNormalize();
					_ = MemoryPackSerializer.release;
					return;
				case 6:
					num3 = 0;
					goto IL_0148;
				case 1:
					value = null;
					return;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorNormalize)), ((b)), ((b2)));
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 6 : 4);
					}
					else
					{
						num = 1;
					}
					break;
				case 5:
					num = ((b2 > b) ? 3 : 7);
					break;
				case 7:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 8;
					break;
				case 8:
					if (value == null)
					{
						goto IL_0137;
					}
					return;
				case 2:
					b = (byte)num2;
					num = ((b2 == b) ? 10 : 5);
					break;
				case 10:
					{
						if (value == null)
						{
							goto IL_0137;
						}
						return;
					}
					IL_0137:
					num = 9;
					break;
					IL_0148:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}
	}
}
