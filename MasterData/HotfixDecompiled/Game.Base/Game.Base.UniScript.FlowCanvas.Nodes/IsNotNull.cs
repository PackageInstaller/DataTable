namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Returns if the object is not null", "")]
	[Name("Is Valid", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class IsNotNull : PureFunctionNode<bool, object>, IMemoryPackable<IsNotNull>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IsNotNullFormatter : MemoryPackFormatter<IsNotNull>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IsNotNull value)
			{
				IsNotNull.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IsNotNull value)
			{
				IsNotNull.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IsNotNull?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(object OBJECT)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((OBJECT == null) ? 3 : 1);
					continue;
				case 1:
					return (OBJECT.Equals(null) ? 1 : 0) == 0;
				case 3:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1782476763), (-290492024))));
			goto IL_003e;
		}

		static IsNotNull()
		{
			IsNotNull.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_120_default;
			__obf_state_120_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IsNotNull>)(new IsNotNullFormatter()));
				goto IL_0074;
			__obf_state_120_2:
				if (!MemoryPackFormatterProvider.IsRegistered<IsNotNull[]>())
				{
					goto __obf_state_120_1;
				}
				return;
			__obf_state_120_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IsNotNull>())
				{
					goto __obf_state_120_3;
				}
				goto IL_0074;
			__obf_state_120_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<IsNotNull[]>)(new ArrayFormatter<IsNotNull>()));
					return;
				}
			IL_0074:
				goto __obf_state_120_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IsNotNull? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IsNotNull? value)
		{
			int num = 6;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 5);
					}
					else
					{
						num = 8;
					}
					break;
				case 2:
					value = new IsNotNull();
					_ = MemoryPackSerializer.release;
					return;
				case 1:
					if (value == null)
					{
						goto IL_0104;
					}
					return;
				case 8:
					value = null;
					return;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IsNotNull)), ((b)), ((b2)));
					return;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_015d;
				case 0:
					if (value == null)
					{
						goto IL_0104;
					}
					return;
				case 4:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 1;
					break;
				case 9:
					num = ((b2 > b) ? 10 : 4);
					break;
				case 3:
					b = (byte)num3;
					num = ((b2 != b) ? 9 : 0);
					break;
				case 5:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_015d;
					}
					IL_0104:
					num = 2;
					break;
					IL_015d:
					num3 = num2;
					num = 3;
					break;
				}
			}
		}
	}
}
