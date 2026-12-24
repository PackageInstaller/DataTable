namespace cfg.Board
{
	[MemoryPackable(GenerateType.Object)]
	public class CChessTagPercent : IMemoryPackable<CChessTagPercent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CChessTagPercentFormatter : MemoryPackFormatter<CChessTagPercent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CChessTagPercent value)
			{
				CChessTagPercent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CChessTagPercent value)
			{
				CChessTagPercent.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackConstructor]
		public CChessTagPercent()
		{
		}

		static CChessTagPercent()
		{
			CChessTagPercent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1948_default;
			__obf_state_1948_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CChessTagPercent>())
				{
					goto __obf_state_1948_0;
				}
				goto IL_001e;
			__obf_state_1948_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CChessTagPercent[]>)(new ArrayFormatter<CChessTagPercent>()));
				return;
			__obf_state_1948_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CChessTagPercent>)(new CChessTagPercentFormatter()));
				goto IL_001e;
			__obf_state_1948_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CChessTagPercent[]>())
					{
						goto __obf_state_1948_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_1948_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CChessTagPercent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CChessTagPercent? value)
		{
			int num = 2;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 9 : 6);
					}
					else
					{
						num = 10;
					}
					break;
				case 4:
					if (value == null)
					{
						goto IL_00cf;
					}
					return;
				case 0:
					b2 = (byte)num2;
					num = ((b != b2) ? 8 : 7);
					break;
				case 9:
					num3 = 0;
					goto IL_0142;
				case 5:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 4;
					break;
				case 1:
					value = new CChessTagPercent();
					_ = MemoryPackSerializer.release;
					return;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CChessTagPercent)), ((b2)), ((b)));
					return;
				case 10:
					value = null;
					return;
				case 6:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0142;
				case 8:
					num = ((b > b2) ? 3 : 5);
					break;
				case 7:
					{
						if (value == null)
						{
							goto IL_00cf;
						}
						return;
					}
					IL_00cf:
					num = 1;
					break;
					IL_0142:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}
	}
}
