namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public struct CellBuff : IMemoryPackable<CellBuff>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CellBuffFormatter : MemoryPackFormatter<CellBuff>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CellBuff value)
			{
				CellBuff.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CellBuff value)
			{
				VGame.Battle.Model.CellBuff.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("pos")]
		public Vector2_Int pos;

		[MemoryPackOrder(1)]
		[fsSerializeAs("buff")]
		public cfg.Board.ECellBuff buff;

		static CellBuff()
		{
			VGame.Battle.Model.CellBuff.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2475_default;
			__obf_state_2475_1:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.CellBuff[]>())
				{
					goto __obf_state_2475_5;
				}
				goto IL_008a;
			__obf_state_2475_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.CellBuff[]>)(new ArrayFormatter<CellBuff>()));
				goto IL_008a;
			__obf_state_2475_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
				return;
			__obf_state_2475_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.CellBuff>)(new CellBuffFormatter()));
				goto IL_0067;
			__obf_state_2475_default:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.CellBuff>())
				{
					goto __obf_state_2475_0;
				}
				goto IL_0067;
			__obf_state_2475_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
					{
						goto __obf_state_2475_2;
					}
					return;
				}
			IL_008a:
				goto __obf_state_2475_4;
			IL_0067:
				goto __obf_state_2475_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CellBuff value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CellBuff value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VGame.Battle.Model.CellBuff>(out value);
		}
	}
}
