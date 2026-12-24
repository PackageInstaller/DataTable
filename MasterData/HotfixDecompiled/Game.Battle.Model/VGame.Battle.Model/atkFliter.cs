namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public struct atkFliter : IMemoryPackable<atkFliter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class atkFliterFormatter : MemoryPackFormatter<atkFliter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref atkFliter value)
			{
				atkFliter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref atkFliter value)
			{
				atkFliter.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ActionFliter")]
		[MemoryPackOrder(0)]
		public List<cfg.Perform.EActionTag> ActionFliter;

		[fsSerializeAs("CharacterFliter")]
		[MemoryPackOrder(1)]
		public List<cfg.character.ECharacterTag> CharacterFliter;

		static atkFliter()
		{
			atkFliter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2414_default;
			__obf_state_2414_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EActionTag>)(new UnmanagedFormatter<cfg.Perform.EActionTag>()));
				goto IL_0139;
			__obf_state_2414_0:
				if (!MemoryPackFormatterProvider.IsRegistered<atkFliter[]>())
				{
					goto __obf_state_2414_7;
				}
				goto IL_018a;
			__obf_state_2414_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.character.ECharacterTag>)(new UnmanagedFormatter<cfg.character.ECharacterTag>()));
				return;
			__obf_state_2414_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EActionTag>())
				{
					goto __obf_state_2414_5;
				}
				goto IL_0139;
			__obf_state_2414_11:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.character.ECharacterTag>())
				{
					goto __obf_state_2414_1;
				}
				return;
			__obf_state_2414_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<atkFliter>)(new atkFliterFormatter()));
				goto IL_00ad;
			__obf_state_2414_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.Perform.EActionTag>>)(new ListFormatter<cfg.Perform.EActionTag>()));
				goto IL_017f;
			__obf_state_2414_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.character.ECharacterTag>>)(new ListFormatter<cfg.character.ECharacterTag>()));
				goto IL_0195;
			__obf_state_2414_default:
				if (!MemoryPackFormatterProvider.IsRegistered<atkFliter>())
				{
					goto __obf_state_2414_10;
				}
				goto IL_00ad;
			__obf_state_2414_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<atkFliter[]>)(new ArrayFormatter<atkFliter>()));
				goto IL_018a;
			__obf_state_2414_8:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.Perform.EActionTag>>())
				{
					goto __obf_state_2414_2;
				}
				goto IL_017f;
			__obf_state_2414_9:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.character.ECharacterTag>>())
					{
						goto __obf_state_2414_4;
					}
					goto IL_0195;
				}
			IL_0139:
				goto __obf_state_2414_9;
			IL_0195:
				goto __obf_state_2414_11;
			IL_017f:
				goto __obf_state_2414_6;
			IL_00ad:
				goto __obf_state_2414_0;
			IL_018a:
				goto __obf_state_2414_8;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref atkFliter value) where TBufferWriter : class, IBufferWriter<byte>
		{
			byte memberCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.ActionFliter);
			writer.WriteValue(in value.CharacterFliter);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref atkFliter value)
		{
			int num = 7;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			List<cfg.Perform.EActionTag> actionFliter = default;
			List<cfg.character.ECharacterTag> characterFliter = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					b = (byte)num2;
					num = ((b2 == b) ? 8 : 11);
					break;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0247;
				case 10:
					value.ActionFliter = actionFliter;
					goto IL_01a4;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 10;
						break;
					}
					goto IL_01a4;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref characterFliter);
					_ = 2;
					goto IL_017c;
				case 14:
					if (2 <= b2)
					{
						num = 3;
						break;
					}
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref characterFliter);
					if (b2 != 2)
					{
					}
					goto IL_017c;
				case 13:
					value = default;
					num = (MemoryPackSerializer.release ? 15 : 2);
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref actionFliter);
					if (b2 != (1))
					{
						num = 12;
						break;
					}
					goto IL_017c;
				case 6:
					value.ActionFliter = actionFliter;
					goto IL_0247;
				case 19:
					if (2 <= b2)
					{
						num = 0;
						break;
					}
					return;
				case 11:
					num = ((b2 > b) ? 17 : 5);
					break;
				case 8:
					actionFliter = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.Perform.EActionTag>>();
					characterFliter = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.character.ECharacterTag>>();
					goto IL_017c;
				case 9:
					value = default;
					return;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref actionFliter);
					if (b2 != (1))
					{
						num = 18;
						break;
					}
					goto IL_017c;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 9;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 16;
					break;
				case 3:
					value.CharacterFliter = characterFliter;
					return;
				case 5:
					actionFliter = null;
					characterFliter = null;
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 1 : 4);
						break;
					}
					goto IL_017c;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(atkFliter)), ((b)), ((b2)));
					return;
				case 0:
					{
						value.CharacterFliter = characterFliter;
						return;
					}
					IL_01a4:
					num = 19;
					break;
					IL_017c:
					num = 13;
					break;
					IL_0247:
					num = 14;
					break;
				}
			}
		}
	}
}
