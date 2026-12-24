namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class CharacterSlot : IMemoryPackable<CharacterSlot>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CharacterSlotFormatter : MemoryPackFormatter<CharacterSlot>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterSlot value)
			{
				CharacterSlot.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterSlot value)
			{
				CharacterSlot.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("CharacterEnum")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色枚举（优先判断）", 0)]
		public IPCharacterEnum CharacterEnum;

		[MemoryPackOrder(3)]
		[fsSerializeAs("NpcEnum")]
		[Game.Base.UniScript.CanvasCore.Design.Name("NPC角色枚举", 0)]
		public NpcCharacterEnum NpcCharacterEnum;

		[fsSerializeAs("AvatarType")]
		[Game.Base.UniScript.CanvasCore.Design.Name("Avatar类型", 0)]
		[MemoryPackOrder(1)]
		[EnumExclude(new int[] { 7 })]
		public AvatarType AvatarType;

		[fsSerializeAs("SpeakerPosition")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色站位", 0)]
		[MemoryPackOrder(2)]
		public SpeakerPosition SpeakerPosition;

		[fsSerializeAs("LightTemplateID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色光照模板", 0)]
		[MemoryPackOrder(4)]
		[CharLightTemplateField]
		public int LightTemplateID;

		static CharacterSlot()
		{
			CharacterSlot.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_937_default;
			__obf_state_937_1:
				if (!MemoryPackFormatterProvider.IsRegistered<SpeakerPosition>())
				{
					goto __obf_state_937_0;
				}
				goto IL_0114;
			__obf_state_937_10:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterSlot[]>())
				{
					goto __obf_state_937_2;
				}
				goto IL_00a1;
			__obf_state_937_11:
				if (!MemoryPackFormatterProvider.IsRegistered<NpcCharacterEnum>())
				{
					goto __obf_state_937_9;
				}
				return;
			__obf_state_937_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SpeakerPosition>)(new UnmanagedFormatter<SpeakerPosition>()));
				goto IL_0114;
			__obf_state_937_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterSlot>())
				{
					goto __obf_state_937_5;
				}
				goto IL_008b;
			__obf_state_937_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<NpcCharacterEnum>)(new UnmanagedFormatter<NpcCharacterEnum>()));
				return;
			__obf_state_937_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterSlot>)(new CharacterSlotFormatter()));
				goto IL_008b;
			__obf_state_937_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterSlot[]>)(new ArrayFormatter<CharacterSlot>()));
				goto IL_00a1;
			__obf_state_937_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AvatarType>)(new UnmanagedFormatter<AvatarType>()));
				goto IL_018f;
			__obf_state_937_4:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_937_8;
				}
				goto IL_00e7;
			__obf_state_937_6:
				if (!MemoryPackFormatterProvider.IsRegistered<AvatarType>())
				{
					goto __obf_state_937_7;
				}
				goto IL_018f;
			__obf_state_937_8:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
					goto IL_00e7;
				}
			IL_0114:
				goto __obf_state_937_11;
			IL_00e7:
				goto __obf_state_937_6;
			IL_018f:
				goto __obf_state_937_1;
			IL_00a1:
				goto __obf_state_937_4;
			IL_008b:
				goto __obf_state_937_10;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterSlot? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.CharacterEnum, in value.AvatarType, in value.SpeakerPosition, in value.NpcCharacterEnum, in value.LightTemplateID);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterSlot? value)
		{
			int num = 3;
			byte b = default;
			AvatarType avatarType = default;
			NpcCharacterEnum npcCharacterEnum = default;
			SpeakerPosition speakerPosition = default;
			int lightTemplateID = default;
			byte b2 = default;
			int num2 = default;
			IPCharacterEnum characterEnum = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0485;
				case 35:
					if (value != null)
					{
						goto IL_0647;
					}
					goto IL_068b;
				case 7:
					value.AvatarType = avatarType;
					goto IL_06d2;
				case 32:
					value = null;
					return;
				case 0:
					value.NpcCharacterEnum = npcCharacterEnum;
					goto IL_0125;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SpeakerPosition>(out *(SpeakerPosition*)((UIntPtr)(&speakerPosition)));
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_02c7;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&lightTemplateID)));
					_ = 5;
					goto IL_02c7;
				case 16:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 1:
					value = new CharacterSlot();
					num = ((!MemoryPackSerializer.release) ? 30 : 42);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AvatarType>(out *(AvatarType*)((UIntPtr)(&avatarType)));
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_02c7;
				case 6:
					value.LightTemplateID = lightTemplateID;
					return;
				case 42:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_06a3;
				case 25:
					value.SpeakerPosition = speakerPosition;
					goto IL_053b;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SpeakerPosition>(out *(SpeakerPosition*)((UIntPtr)(&speakerPosition)));
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_02c7;
				case 37:
					b2 = (byte)num2;
					num = ((b != b2) ? 34 : 14);
					break;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0125;
				case 33:
					characterEnum = value.CharacterEnum;
					avatarType = value.AvatarType;
					speakerPosition = value.SpeakerPosition;
					npcCharacterEnum = value.NpcCharacterEnum;
					lightTemplateID = value.LightTemplateID;
					goto IL_049e;
				case 39:
					value.AvatarType = avatarType;
					goto IL_00e5;
				case 27:
					value.LightTemplateID = lightTemplateID;
					return;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&lightTemplateID)));
					if (b != 5)
					{
					}
					goto IL_02c7;
				case 2:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_053b;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum, AvatarType, SpeakerPosition, NpcCharacterEnum, int>(out *(IPCharacterEnum*)((UIntPtr)(&characterEnum)), out *(AvatarType*)((UIntPtr)(&avatarType)), out *(SpeakerPosition*)((UIntPtr)(&speakerPosition)), out *(NpcCharacterEnum*)((UIntPtr)(&npcCharacterEnum)), out *(int*)((UIntPtr)(&lightTemplateID)));
					goto IL_068b;
				case 12:
					value.CharacterEnum = characterEnum;
					value.AvatarType = avatarType;
					value.SpeakerPosition = speakerPosition;
					value.NpcCharacterEnum = npcCharacterEnum;
					value.LightTemplateID = lightTemplateID;
					return;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<NpcCharacterEnum>(out *(NpcCharacterEnum*)((UIntPtr)(&npcCharacterEnum)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 36;
						break;
					}
					goto IL_02c7;
				case 28:
					characterEnum = value.CharacterEnum;
					avatarType = value.AvatarType;
					speakerPosition = value.SpeakerPosition;
					npcCharacterEnum = value.NpcCharacterEnum;
					lightTemplateID = value.LightTemplateID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterEnum)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AvatarType>(out *(AvatarType*)((UIntPtr)(&avatarType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SpeakerPosition>(out *(SpeakerPosition*)((UIntPtr)(&speakerPosition)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<NpcCharacterEnum>(out *(NpcCharacterEnum*)((UIntPtr)(&npcCharacterEnum)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&lightTemplateID)));
					goto IL_0647;
				case 15:
					value.SpeakerPosition = speakerPosition;
					goto IL_0394;
				case 18:
					value.CharacterEnum = characterEnum;
					goto IL_06a3;
				case 11:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_06d2;
				case 17:
					characterEnum = (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					avatarType = (AvatarType)(0);
					speakerPosition = (SpeakerPosition)(0);
					npcCharacterEnum = (NpcCharacterEnum)(0);
					lightTemplateID = ExprUtility.Multiply((-1691519837), (0));
					goto IL_049e;
				case 34:
					num = ((b <= b2) ? 20 : 38);
					break;
				case 14:
					num = ((value == null) ? 9 : 28);
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterEnum)));
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_02c7;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AvatarType>(out *(AvatarType*)((UIntPtr)(&avatarType)));
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_02c7;
				case 40:
					value.NpcCharacterEnum = npcCharacterEnum;
					goto IL_0485;
				case 38:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterSlot)), ((b2)), ((b)));
					return;
				case 20:
					num = ((value != null) ? 33 : 17);
					break;
				case 8:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 26:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_00e5;
				case 23:
					value.CharacterEnum = characterEnum;
					goto IL_00fd;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 32;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 37;
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterEnum)));
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_02c7;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<NpcCharacterEnum>(out *(NpcCharacterEnum*)((UIntPtr)(&npcCharacterEnum)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 41;
						break;
					}
					goto IL_02c7;
				case 30:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_00fd;
				case 21:
					{
						if (3 <= b)
						{
							num = 15;
							break;
						}
						goto IL_0394;
					}
					IL_02c7:
					num = 35;
					break;
					IL_0125:
					num = 16;
					break;
					IL_00fd:
					num = 11;
					break;
					IL_053b:
					num = 4;
					break;
					IL_06d2:
					num = 21;
					break;
					IL_06a3:
					num = 26;
					break;
					IL_0647:
					num = 12;
					break;
					IL_068b:
					num = 1;
					break;
					IL_0394:
					num = 10;
					break;
					IL_00e5:
					num = 2;
					break;
					IL_049e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 29);
						break;
					}
					goto IL_02c7;
					IL_0485:
					num = 8;
					break;
				}
			}
		}
	}
}
