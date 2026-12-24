namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("magnitude", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector Magnitude", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorMagnitude : PureFunctionNode<FP, TSVector>, IMemoryPackable<TSVectorMagnitude>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorMagnitudeFormatter : MemoryPackFormatter<TSVectorMagnitude>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorMagnitude value)
			{
				TSVectorMagnitude.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorMagnitude value)
			{
				TSVectorMagnitude.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorMagnitude?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public unsafe override FP Invoke(TSVector a)
		{
			return ((TSVector*)((nint)(&a)))->magnitude;
		}

		static TSVectorMagnitude()
		{
			TSVectorMagnitude.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_165_default;
			__obf_state_165_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorMagnitude>)(new TSVectorMagnitudeFormatter()));
				goto IL_005b;
			__obf_state_165_2:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorMagnitude[]>())
				{
					goto __obf_state_165_1;
				}
				return;
			__obf_state_165_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorMagnitude>())
				{
					goto __obf_state_165_3;
				}
				goto IL_005b;
			__obf_state_165_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorMagnitude[]>)(new ArrayFormatter<TSVectorMagnitude>()));
					return;
				}
			IL_005b:
				goto __obf_state_165_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorMagnitude? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorMagnitude? value)
		{
			int num = 6;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					value = null;
					return;
				case 9:
					num2 = 0;
					goto IL_0145;
				case 8:
					value = new TSVectorMagnitude();
					_ = MemoryPackSerializer.release;
					return;
				case 0:
					if (value == null)
					{
						goto IL_008a;
					}
					return;
				case 10:
					num = ((b <= b2) ? 7 : 1);
					break;
				case 4:
					b2 = (byte)num3;
					num = ((b == b2) ? 0 : 10);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 5);
					}
					else
					{
						num = 3;
					}
					break;
				case 2:
					if (value == null)
					{
						goto IL_008a;
					}
					return;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorMagnitude)), ((b2)), ((b)));
					return;
				case 5:
					num2 = 0;
					goto IL_0145;
				case 7:
					{
						_ = value;
						if (b != 0)
						{
							_ = MemoryPackSerializer.release;
						}
						num = 2;
						break;
					}
					IL_0145:
					num3 = num2;
					num = 4;
					break;
					IL_008a:
					num = 8;
					break;
				}
			}
		}
	}
}
