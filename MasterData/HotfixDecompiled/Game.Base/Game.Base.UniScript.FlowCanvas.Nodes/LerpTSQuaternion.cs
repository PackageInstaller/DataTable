namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Tweening/Values")]
	[MemoryPackable(GenerateType.Object)]
	public class LerpTSQuaternion : PureFunctionNode<TSQuaternion, TSQuaternion, TSQuaternion, FP, EaseType>, IMemoryPackable<LerpTSQuaternion>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class LerpTSQuaternionFormatter : MemoryPackFormatter<LerpTSQuaternion>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LerpTSQuaternion value)
			{
				LerpTSQuaternion.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LerpTSQuaternion value)
			{
				LerpTSQuaternion.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(LerpTSQuaternion?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override TSQuaternion Invoke(TSQuaternion a, TSQuaternion b, FP t, EaseType interpolation)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return Easing.Ease((EaseType)((int)interpolation), (a), (b), (t));
			}
			int num2 = 68426669;
			long serializedValue = t._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0040;
		}

		static LerpTSQuaternion()
		{
			LerpTSQuaternion.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_178_default;
			__obf_state_178_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LerpTSQuaternion>)(new LerpTSQuaternionFormatter()));
				goto IL_0074;
			__obf_state_178_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LerpTSQuaternion[]>)(new ArrayFormatter<LerpTSQuaternion>()));
				return;
			__obf_state_178_default:
				if (!MemoryPackFormatterProvider.IsRegistered<LerpTSQuaternion>())
				{
					goto __obf_state_178_3;
				}
				goto IL_0074;
			__obf_state_178_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<LerpTSQuaternion[]>())
					{
						goto __obf_state_178_2;
					}
					return;
				}
			IL_0074:
				goto __obf_state_178_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LerpTSQuaternion? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LerpTSQuaternion? value)
		{
			int num = 5;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 9);
					}
					else
					{
						num = 7;
					}
					break;
				case 4:
					num2 = 0;
					goto IL_013f;
				case 7:
					value = null;
					return;
				case 10:
					if (value == null)
					{
						goto IL_00e2;
					}
					return;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(LerpTSQuaternion)), ((b2)), ((b)));
					return;
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013f;
				case 8:
					b2 = (byte)num3;
					num = ((b == b2) ? 10 : 1);
					break;
				case 2:
					if (value == null)
					{
						goto IL_00e2;
					}
					return;
				case 1:
					num = ((b > b2) ? 6 : 3);
					break;
				case 3:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 2;
					break;
				case 0:
					{
						value = new LerpTSQuaternion();
						_ = MemoryPackSerializer.release;
						return;
					}
					IL_00e2:
					num = 0;
					break;
					IL_013f:
					num3 = num2;
					num = 8;
					break;
				}
			}
		}
	}
}
