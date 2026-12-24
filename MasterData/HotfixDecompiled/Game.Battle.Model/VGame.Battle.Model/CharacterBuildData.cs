namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public struct CharacterBuildData : IMemoryPackable<CharacterBuildData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CharacterBuildDataFormatter : MemoryPackFormatter<CharacterBuildData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterBuildData value)
			{
				CharacterBuildData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterBuildData value)
			{
				CharacterBuildData.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(-1)]
		public cfg.ip_character.IPCharacterEnum ipid;

		[MemoryPackOrder(0)]
		public int VTypeID;

		[MemoryPackOrder(1)]
		public int StyleID;

		[MemoryPackOrder(2)]
		public bool bMercenary;

		[MemoryPackOrder(3)]
		public int Level;

		static CharacterBuildData()
		{
			CharacterBuildData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2482_default;
			__obf_state_2482_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterBuildData[]>())
				{
					goto __obf_state_2482_0;
				}
				goto IL_0079;
			__obf_state_2482_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.ip_character.IPCharacterEnum>())
				{
					goto __obf_state_2482_5;
				}
				return;
			__obf_state_2482_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterBuildData>())
				{
					goto __obf_state_2482_4;
				}
				goto IL_0069;
			__obf_state_2482_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterBuildData>)(new CharacterBuildDataFormatter()));
				goto IL_0069;
			__obf_state_2482_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterBuildData[]>)(new ArrayFormatter<CharacterBuildData>()));
				goto IL_0079;
			__obf_state_2482_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.ip_character.IPCharacterEnum>)(new UnmanagedFormatter<cfg.ip_character.IPCharacterEnum>()));
					return;
				}
			IL_0069:
				goto __obf_state_2482_3;
			IL_0079:
				goto __obf_state_2482_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterBuildData value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterBuildData value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CharacterBuildData>(out value);
		}
	}
}
