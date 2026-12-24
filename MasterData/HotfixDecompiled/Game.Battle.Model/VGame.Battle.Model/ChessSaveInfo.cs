namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public struct ChessSaveInfo : IMemoryPackable<ChessSaveInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ChessSaveInfoFormatter : MemoryPackFormatter<ChessSaveInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChessSaveInfo value)
			{
				ChessSaveInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ChessSaveInfo value)
			{
				ChessSaveInfo.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("id")]
		public int id;

		[MemoryPackOrder(1)]
		[fsSerializeAs("l")]
		public int level;

		[MemoryPackOrder(1)]
		[fsSerializeAs("i")]
		public int instanceID;

		[MemoryPackOrder(1)]
		[fsSerializeAs("bc")]
		public bool bCommodity;

		public static bool operator ==(ChessSaveInfo lhs, ChessSaveInfo rhs)
		{
						goto __obf_state_2480_default;
			__obf_state_2480_0:
				if (lhs.level == rhs.level)
				{
					goto __obf_state_2480_1;
				}
				goto IL_002e;
			__obf_state_2480_default:
				if (lhs.id == rhs.id)
				{
					goto __obf_state_2480_0;
				}
				goto IL_002e;
			__obf_state_2480_1:
				return lhs.instanceID == rhs.instanceID;
			__obf_state_2480_3:
				{
					return (byte)(0) != 0;
				}
			IL_002e:
				goto __obf_state_2480_3;


		}

		public static bool operator !=(ChessSaveInfo lhs, ChessSaveInfo rhs)
		{
			return ((lhs) == (rhs) ? 1 : 0) == 0;
		}

		static ChessSaveInfo()
		{
			ChessSaveInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2481_default;
			__obf_state_2481_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ChessSaveInfo>())
				{
					goto __obf_state_2481_2;
				}
				goto IL_0044;
			__obf_state_2481_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChessSaveInfo>)(new ChessSaveInfoFormatter()));
				goto IL_0044;
			__obf_state_2481_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChessSaveInfo[]>)(new ArrayFormatter<ChessSaveInfo>()));
				return;
			__obf_state_2481_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ChessSaveInfo[]>())
					{
						goto __obf_state_2481_0;
					}
					return;
				}
			IL_0044:
				goto __obf_state_2481_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChessSaveInfo value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ChessSaveInfo value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChessSaveInfo>(out value);
		}
	}
}
