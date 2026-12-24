namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Tweening/Values")]
	[MemoryPackable(GenerateType.Object)]
	public class LerpFP : PureFunctionNode<FP, FP, FP, FP, EaseType>, IMemoryPackable<LerpFP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class LerpFPFormatter : MemoryPackFormatter<LerpFP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LerpFP value)
			{
				LerpFP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LerpFP value)
			{
				LerpFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(LerpFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(FP a, FP b, FP t, EaseType interpolation)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return Easing.Ease((EaseType)((int)interpolation), (a), (b), (t));
			}
			int num2 = ExprUtility.Add((-1565821550), (1751747671));
			long serializedValue = a._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = b._serializedValue;
			int num4 = (int)(serializedValue2 ^ (serializedValue2 >> 32));
			long serializedValue3 = t._serializedValue;
			TraceRt.E3((num2), (num3), (num4), ((int)ExprUtility.Xor((serializedValue3), (serializedValue3 >> 32))));
			goto IL_0029;
		}

		static LerpFP()
		{
			LerpFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_176_default;
			__obf_state_176_default:
				if (!MemoryPackFormatterProvider.IsRegistered<LerpFP>())
				{
					goto __obf_state_176_0;
				}
				goto IL_0042;
			__obf_state_176_1:
				if (!MemoryPackFormatterProvider.IsRegistered<LerpFP[]>())
				{
					goto __obf_state_176_2;
				}
				return;
			__obf_state_176_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LerpFP[]>)(new ArrayFormatter<LerpFP>()));
				return;
			__obf_state_176_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LerpFP>)(new LerpFPFormatter()));
					goto IL_0042;
				}
			IL_0042:
				goto __obf_state_176_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LerpFP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LerpFP? value)
		{
			int num = 8;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					num = ((b <= b2) ? 4 : 9);
					break;
				case 7:
					value = new LerpFP();
					_ = MemoryPackSerializer.release;
					return;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(LerpFP)), ((b2)), ((b)));
					return;
				case 10:
					if (value == null)
					{
						goto IL_0097;
					}
					return;
				case 0:
					b2 = (byte)num3;
					num = ((b != b2) ? 5 : 10);
					break;
				case 2:
					num2 = 0;
					goto IL_014e;
				case 4:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 3;
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 6 : 2);
					}
					else
					{
						num = 1;
					}
					break;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014e;
				case 3:
					if (value == null)
					{
						goto IL_0097;
					}
					return;
				case 1:
					{
						value = null;
						return;
					}
					IL_0097:
					num = 7;
					break;
					IL_014e:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}
	}
}
