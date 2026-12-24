namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Any")]
	[Name("=", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Any Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class AnyEqual : PureFunctionNode<bool, object, object>, IMemoryPackable<AnyEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnyEqualFormatter : MemoryPackFormatter<AnyEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyEqual value)
			{
				AnyEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnyEqual value)
			{
				AnyEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(AnyEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(object a, object b)
		{
			return ObjectUtils.AnyEquals((a), (b));
		}

		static AnyEqual()
		{
			AnyEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_126_default;
			__obf_state_126_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AnyEqual>())
				{
					goto __obf_state_126_1;
				}
				goto IL_0042;
			__obf_state_126_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AnyEqual[]>())
				{
					goto __obf_state_126_3;
				}
				return;
			__obf_state_126_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyEqual>)(new AnyEqualFormatter()));
				goto IL_0042;
			__obf_state_126_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyEqual[]>)(new ArrayFormatter<AnyEqual>()));
					return;
				}
			IL_0042:
				goto __obf_state_126_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnyEqual? value)
		{
			int num = 1;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013c;
				case 0:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 6;
					break;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AnyEqual)), ((b)), ((b2)));
					return;
				case 2:
					num = ((b2 > b) ? 8 : 0);
					break;
				case 10:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 5 : 9);
					}
					else
					{
						num = 10;
					}
					break;
				case 7:
					b = (byte)num3;
					num = ((b2 == b) ? 3 : 2);
					break;
				case 9:
					num2 = 0;
					goto IL_013c;
				case 6:
					if (value == null)
					{
						goto IL_0106;
					}
					return;
				case 3:
					if (value == null)
					{
						goto IL_0106;
					}
					return;
				case 4:
					{
						value = new AnyEqual();
						_ = MemoryPackSerializer.release;
						return;
					}
					IL_0106:
					num = 4;
					break;
					IL_013c:
					num3 = num2;
					num = 7;
					break;
				}
			}
		}
	}
}
