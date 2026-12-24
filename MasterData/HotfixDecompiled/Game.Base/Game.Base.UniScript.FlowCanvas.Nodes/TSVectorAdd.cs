namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("+", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector Add", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorAdd : PureFunctionNode<TSVector, TSVector, TSVector>, IMemoryPackable<TSVectorAdd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorAddFormatter : MemoryPackFormatter<TSVectorAdd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorAdd value)
			{
				TSVectorAdd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorAdd value)
			{
				TSVectorAdd.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorAdd?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override TSVector Invoke(TSVector a, TSVector b)
		{
			return (a) + (b);
		}

		static TSVectorAdd()
		{
			TSVectorAdd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_160_default;
			__obf_state_160_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorAdd[]>)(new ArrayFormatter<TSVectorAdd>()));
				return;
			__obf_state_160_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorAdd>)(new TSVectorAddFormatter()));
				goto IL_002e;
			__obf_state_160_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorAdd>())
				{
					goto __obf_state_160_2;
				}
				goto IL_002e;
			__obf_state_160_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TSVectorAdd[]>())
					{
						goto __obf_state_160_0;
					}
					return;
				}
			IL_002e:
				goto __obf_state_160_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorAdd? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorAdd? value)
		{
			int num = 5;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 3;
					break;
				case 9:
					if (value == null)
					{
						goto IL_00a7;
					}
					return;
				case 4:
					num = ((b2 <= b) ? 2 : 7);
					break;
				case 8:
					num2 = 0;
					goto IL_0145;
				case 10:
					b = (byte)num3;
					num = ((b2 == b) ? 9 : 4);
					break;
				case 1:
					value = new TSVectorAdd();
					_ = MemoryPackSerializer.release;
					return;
				case 6:
					value = null;
					return;
				case 0:
					num2 = 0;
					goto IL_0145;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 0);
					}
					else
					{
						num = 6;
					}
					break;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorAdd)), ((b)), ((b2)));
					return;
				case 3:
					{
						if (value == null)
						{
							goto IL_00a7;
						}
						return;
					}
					IL_0145:
					num3 = num2;
					num = 10;
					break;
					IL_00a7:
					num = 1;
					break;
				}
			}
		}
	}
}
