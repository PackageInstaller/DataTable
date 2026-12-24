namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Tweening/Values")]
	[MemoryPackable(GenerateType.Object)]
	public class LerpTSVector : PureFunctionNode<TSVector, TSVector, TSVector, FP, EaseType>, IMemoryPackable<LerpTSVector>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class LerpTSVectorFormatter : MemoryPackFormatter<LerpTSVector>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LerpTSVector value)
			{
				LerpTSVector.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LerpTSVector value)
			{
				LerpTSVector.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(LerpTSVector?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override TSVector Invoke(TSVector a, TSVector b, FP t, EaseType interpolation)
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
			int num2 = 418574153;
			long serializedValue = t._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0029;
		}

		static LerpTSVector()
		{
			LerpTSVector.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_177_default;
			__obf_state_177_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LerpTSVector[]>)(new ArrayFormatter<LerpTSVector>()));
				return;
			__obf_state_177_0:
				if (!MemoryPackFormatterProvider.IsRegistered<LerpTSVector[]>())
				{
					goto __obf_state_177_1;
				}
				return;
			__obf_state_177_default:
				if (!MemoryPackFormatterProvider.IsRegistered<LerpTSVector>())
				{
					goto __obf_state_177_2;
				}
				goto IL_0037;
			__obf_state_177_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LerpTSVector>)(new LerpTSVectorFormatter()));
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_177_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LerpTSVector? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LerpTSVector? value)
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
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(LerpTSVector)), ((b2)), ((b)));
					return;
				case 3:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 0;
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 9);
					}
					else
					{
						num = 1;
					}
					break;
				case 8:
					value = new LerpTSVector();
					_ = MemoryPackSerializer.release;
					return;
				case 6:
					b2 = (byte)num3;
					num = ((b != b2) ? 2 : 10);
					break;
				case 0:
					if (value == null)
					{
						goto IL_0101;
					}
					return;
				case 4:
					num2 = 0;
					goto IL_0145;
				case 1:
					value = null;
					return;
				case 9:
					num2 = 0;
					goto IL_0145;
				case 10:
					if (value == null)
					{
						goto IL_0101;
					}
					return;
				case 2:
					{
						num = ((b > b2) ? 7 : 3);
						break;
					}
					IL_0145:
					num3 = num2;
					num = 6;
					break;
					IL_0101:
					num = 8;
					break;
				}
			}
		}
	}
}
