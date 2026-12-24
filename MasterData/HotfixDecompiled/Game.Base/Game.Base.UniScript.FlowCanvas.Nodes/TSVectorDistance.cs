namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("Distance", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector Distance", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorDistance : PureFunctionNode<FP, TSVector, TSVector>, IMemoryPackable<TSVectorDistance>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorDistanceFormatter : MemoryPackFormatter<TSVectorDistance>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorDistance value)
			{
				TSVectorDistance.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorDistance value)
			{
				TSVectorDistance.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorDistance?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public unsafe override FP Invoke(TSVector a, TSVector b)
		{
			TSVector tSVector = (a) - (b);
			return ((TSVector*)((nint)(&tSVector)))->magnitude;
		}

		static TSVectorDistance()
		{
			TSVectorDistance.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorDistance[]>)(new ArrayFormatter<TSVectorDistance>()));
					return;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<TSVectorDistance[]>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<TSVectorDistance>())
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorDistance>)(new TSVectorDistanceFormatter()));
					break;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorDistance? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorDistance? value)
		{
			int num = 9;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					value = new TSVectorDistance();
					_ = MemoryPackSerializer.release;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 2);
					}
					else
					{
						num = 4;
					}
					break;
				case 4:
					value = null;
					return;
				case 6:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 10;
					break;
				case 5:
					num = ((b2 > b) ? 0 : 6);
					break;
				case 10:
					if (value == null)
					{
						goto IL_004a;
					}
					return;
				case 3:
					b = (byte)num3;
					num = ((b2 != b) ? 5 : 8);
					break;
				case 7:
					num2 = 0;
					goto IL_012a;
				case 8:
					if (value == null)
					{
						goto IL_004a;
					}
					return;
				case 2:
					num2 = 0;
					goto IL_012a;
				case 0:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorDistance)), ((b)), ((b2)));
						return;
					}
					IL_012a:
					num3 = num2;
					num = 3;
					break;
					IL_004a:
					num = 1;
					break;
				}
			}
		}
	}
}
