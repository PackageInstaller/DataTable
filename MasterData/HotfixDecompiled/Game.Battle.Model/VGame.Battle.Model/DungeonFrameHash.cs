namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public struct DungeonFrameHash : IMemoryPackable<DungeonFrameHash>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DungeonFrameHashFormatter : MemoryPackFormatter<DungeonFrameHash>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DungeonFrameHash value)
			{
				DungeonFrameHash.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DungeonFrameHash value)
			{
				DungeonFrameHash.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public int frameId;

		[MemoryPackOrder(1)]
		public int point;

		[MemoryPackOrder(2)]
		public ulong hash;

		static DungeonFrameHash()
		{
			DungeonFrameHash.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2395_default;
			__obf_state_2395_1:
				if (!MemoryPackFormatterProvider.IsRegistered<DungeonFrameHash[]>())
				{
					goto __obf_state_2395_2;
				}
				return;
			__obf_state_2395_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DungeonFrameHash>)(new DungeonFrameHashFormatter()));
				goto IL_001e;
			__obf_state_2395_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DungeonFrameHash>())
				{
					goto __obf_state_2395_0;
				}
				goto IL_001e;
			__obf_state_2395_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DungeonFrameHash[]>)(new ArrayFormatter<DungeonFrameHash>()));
					return;
				}
			IL_001e:
				goto __obf_state_2395_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DungeonFrameHash value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DungeonFrameHash value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<DungeonFrameHash>(out value);
		}
	}
}
