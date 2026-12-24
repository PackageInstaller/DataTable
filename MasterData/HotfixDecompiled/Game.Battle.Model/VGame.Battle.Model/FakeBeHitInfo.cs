namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public struct FakeBeHitInfo : IMemoryPackable<FakeBeHitInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FakeBeHitInfoFormatter : MemoryPackFormatter<FakeBeHitInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FakeBeHitInfo value)
			{
				FakeBeHitInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FakeBeHitInfo value)
			{
				FakeBeHitInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bht")]
		[MemoryPackOrder(0)]
		public EFakeBeHitType beHitType;

		[fsSerializeAs("bsdd")]
		[MemoryPackOrder(1)]
		public bool bSetDodgeDir;

		[fsSerializeAs("dt")]
		[MemoryPackOrder(2)]
		public cfg.skill.EDodgeType dodgeType;

		[fsSerializeAs("cdcid")]
		[MemoryPackOrder(3)]
		public int changeDefTargetID;

		[fsSerializeAs("cdid")]
		[MemoryPackOrder(4)]
		public int changeDefID;

		[fsSerializeAs("bep")]
		[MemoryPackOrder(5)]
		public int extraPP;

		static FakeBeHitInfo()
		{
			FakeBeHitInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2513_default;
			__obf_state_2513_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FakeBeHitInfo>())
				{
					goto __obf_state_2513_2;
				}
				goto IL_006e;
			__obf_state_2513_7:
				if (!MemoryPackFormatterProvider.IsRegistered<EFakeBeHitType>())
				{
					goto __obf_state_2513_1;
				}
				goto IL_0092;
			__obf_state_2513_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EDodgeType>)(new UnmanagedFormatter<cfg.skill.EDodgeType>()));
				return;
			__obf_state_2513_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FakeBeHitInfo[]>)(new ArrayFormatter<FakeBeHitInfo>()));
				goto IL_009d;
			__obf_state_2513_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EDodgeType>())
				{
					goto __obf_state_2513_4;
				}
				return;
			__obf_state_2513_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EFakeBeHitType>)(new UnmanagedFormatter<EFakeBeHitType>()));
				goto IL_0092;
			__obf_state_2513_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FakeBeHitInfo>)(new FakeBeHitInfoFormatter()));
				goto IL_006e;
			__obf_state_2513_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FakeBeHitInfo[]>())
					{
						goto __obf_state_2513_5;
					}
					goto IL_009d;
				}
			IL_0092:
				goto __obf_state_2513_6;
			IL_009d:
				goto __obf_state_2513_7;
			IL_006e:
				goto __obf_state_2513_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FakeBeHitInfo value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FakeBeHitInfo value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FakeBeHitInfo>(out value);
		}
	}
}
