namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("Angle", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector Angle", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorAngle : PureFunctionNode<FP, TSVector, TSVector>, IMemoryPackable<TSVectorAngle>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorAngleFormatter : MemoryPackFormatter<TSVectorAngle>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorAngle value)
			{
				TSVectorAngle.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorAngle value)
			{
				TSVectorAngle.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorAngle?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(TSVector a, TSVector b)
		{
			return TSVector.Angle((a), (b));
		}

		static TSVectorAngle()
		{
			TSVectorAngle.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_158_default;
			__obf_state_158_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorAngle>)(new TSVectorAngleFormatter()));
				goto IL_0050;
			__obf_state_158_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorAngle[]>)(new ArrayFormatter<TSVectorAngle>()));
				return;
			__obf_state_158_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorAngle>())
				{
					goto __obf_state_158_2;
				}
				goto IL_0050;
			__obf_state_158_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TSVectorAngle[]>())
					{
						goto __obf_state_158_0;
					}
					return;
				}
			IL_0050:
				goto __obf_state_158_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorAngle? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorAngle? value)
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
				case 7:
					num2 = 0;
					goto IL_0151;
				case 10:
					if (value == null)
					{
						goto IL_003a;
					}
					return;
				case 2:
					if (value == null)
					{
						goto IL_003a;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 7 : 1);
					}
					else
					{
						num = 9;
					}
					break;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorAngle)), ((b2)), ((b)));
					return;
				case 4:
					num = ((b <= b2) ? 3 : 0);
					break;
				case 8:
					value = new TSVectorAngle();
					_ = MemoryPackSerializer.release;
					return;
				case 5:
					b2 = (byte)num3;
					num = ((b != b2) ? 4 : 10);
					break;
				case 3:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 2;
					break;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0151;
				case 9:
					{
						value = null;
						return;
					}
					IL_003a:
					num = 8;
					break;
					IL_0151:
					num3 = num2;
					num = 5;
					break;
				}
			}
		}
	}
}
