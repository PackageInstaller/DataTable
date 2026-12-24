namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Convert")]
	[Game.Base.UniScript.CanvasCore.Design.Description("将 FP(定点数) 转换为 string", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPToString : PureFunctionNode<string, FP>, IMemoryPackable<FPToString>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPToStringFormatter : MemoryPackFormatter<FPToString>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPToString value)
			{
				FPToString.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPToString value)
			{
				FPToString.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPToString?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override string Invoke(FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005b;
			IL_005b:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return value.ToString();
			}
			int num2 = 210715342;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_005b;
		}

		static FPToString()
		{
			FPToString.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_116_default;
			__obf_state_116_1:
				if (!MemoryPackFormatterProvider.IsRegistered<FPToString[]>())
				{
					goto __obf_state_116_3;
				}
				return;
			__obf_state_116_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FPToString>())
				{
					goto __obf_state_116_2;
				}
				goto IL_006c;
			__obf_state_116_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPToString>)(new FPToStringFormatter()));
				goto IL_006c;
			__obf_state_116_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPToString[]>)(new ArrayFormatter<FPToString>()));
					return;
				}
			IL_006c:
				goto __obf_state_116_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPToString? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPToString? value)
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
				case 10:
					value = null;
					return;
				case 7:
					if (value == null)
					{
						goto IL_005f;
					}
					return;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPToString)), ((b2)), ((b)));
					return;
				case 0:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 5 : 1);
					}
					else
					{
						num = 10;
					}
					break;
				case 8:
					value = new FPToString();
					_ = MemoryPackSerializer.release;
					return;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0145;
				case 3:
					b2 = (byte)num3;
					num = ((b != b2) ? 4 : 6);
					break;
				case 6:
					if (value == null)
					{
						goto IL_005f;
					}
					return;
				case 4:
					num = ((b <= b2) ? 0 : 2);
					break;
				case 1:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0145;
					}
					IL_005f:
					num = 8;
					break;
					IL_0145:
					num3 = num2;
					num = 3;
					break;
				}
			}
		}
	}
}
