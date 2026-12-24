namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public struct SkillInputConf : IMemoryPackable<SkillInputConf>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SkillInputConfFormatter : MemoryPackFormatter<SkillInputConf>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SkillInputConf value)
			{
				SkillInputConf.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SkillInputConf value)
			{
				SkillInputConf.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("vkeyDic")]
		[MemoryPackOrder(0)]
		public Dictionary<string, skillKeyInputConf> vkeyDic;

		[fsIgnore]
		[fsSerializeAs("change")]
		[MemoryPackOrder(1)]
		public skillKeyInputConf change;

		[fsSerializeAs("bonusScene")]
		[MemoryPackOrder(1)]
		public skillKeyInputConf bonusScene;

		[fsSerializeAs("camDic")]
		[MemoryPackOrder(2)]
		public Dictionary<string, CameraInputConf> camDic;

		static SkillInputConf()
		{
			SkillInputConf.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2409_default;
			__obf_state_2409_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SkillInputConf>())
				{
					goto __obf_state_2409_2;
				}
				goto IL_0065;
			__obf_state_2409_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SkillInputConf[]>)(new ArrayFormatter<SkillInputConf>()));
				goto IL_009f;
			__obf_state_2409_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, CameraInputConf>>())
				{
					goto __obf_state_2409_5;
				}
				return;
			__obf_state_2409_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, CameraInputConf>>)(new DictionaryFormatter<string, CameraInputConf>()));
				return;
			__obf_state_2409_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, skillKeyInputConf>>())
				{
					goto __obf_state_2409_0;
				}
				goto IL_004c;
			__obf_state_2409_4:
				if (!MemoryPackFormatterProvider.IsRegistered<SkillInputConf[]>())
				{
					goto __obf_state_2409_6;
				}
				goto IL_009f;
			__obf_state_2409_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, skillKeyInputConf>>)(new DictionaryFormatter<string, skillKeyInputConf>()));
				goto IL_004c;
			__obf_state_2409_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SkillInputConf>)(new SkillInputConfFormatter()));
					goto IL_0065;
				}
			IL_009f:
				goto __obf_state_2409_3;
			IL_004c:
				goto __obf_state_2409_7;
			IL_0065:
				goto __obf_state_2409_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SkillInputConf value) where TBufferWriter : class, IBufferWriter<byte>
		{
			byte memberCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.vkeyDic);
			writer.WriteUnmanaged(in value.change, in value.bonusScene);
			writer.WriteValue(in value.camDic);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SkillInputConf value)
		{
			int num = 14;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			Dictionary<string, skillKeyInputConf> dictionary = default;
			Dictionary<string, CameraInputConf> dictionary2 = default;
			skillKeyInputConf skillKeyInputConf3 = default;
			skillKeyInputConf skillKeyInputConf2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 16:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 12:
					b2 = (byte)num2;
					num = ((b != b2) ? 1 : 23);
					break;
				case 30:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_02b8;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_00b1;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_01af;
				case 21:
					value.camDic = dictionary2;
					return;
				case 33:
					value = default;
					return;
				case 31:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_030e;
				case 29:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0186;
				case 18:
					value.bonusScene = skillKeyInputConf3;
					goto IL_04ae;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 25);
					}
					else
					{
						num = 33;
					}
					break;
				case 5:
					value.change = skillKeyInputConf2;
					goto IL_02b8;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<skillKeyInputConf>(out skillKeyInputConf2);
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_00b1;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<skillKeyInputConf>(out skillKeyInputConf3);
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_00b1;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_024c;
				case 19:
					value.camDic = dictionary2;
					return;
				case 0:
					value.change = skillKeyInputConf2;
					goto IL_030e;
				case 27:
					value.vkeyDic = dictionary;
					goto IL_01af;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<skillKeyInputConf>(out skillKeyInputConf2);
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_00b1;
				case 23:
					dictionary = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, skillKeyInputConf>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<skillKeyInputConf, skillKeyInputConf>(out skillKeyInputConf2, out skillKeyInputConf3);
					dictionary2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, CameraInputConf>>();
					goto IL_00b1;
				case 9:
					value.vkeyDic = dictionary;
					goto IL_024c;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<skillKeyInputConf>(out skillKeyInputConf3);
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_00b1;
				case 24:
					value.bonusScene = skillKeyInputConf3;
					goto IL_0186;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary2);
					_ = 4;
					goto IL_00b1;
				case 1:
					num = ((b <= b2) ? 13 : 4);
					break;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary2);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_00b1;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_00b1;
				case 3:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_052e;
				case 11:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 21;
						break;
					}
					return;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SkillInputConf)), ((b2)), ((b)));
					return;
				case 25:
					num3 = 4;
					goto IL_052e;
				case 15:
					value = default;
					num = (MemoryPackSerializer.release ? 10 : 17);
					break;
				case 13:
					dictionary = null;
					skillKeyInputConf2 = default;
					skillKeyInputConf3 = default;
					dictionary2 = null;
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 8 : 22);
						break;
					}
					goto IL_00b1;
				case 6:
					{
						if (3 <= b)
						{
							num = 18;
							break;
						}
						goto IL_04ae;
					}
					IL_00b1:
					num = 15;
					break;
					IL_04ae:
					num = 11;
					break;
					IL_052e:
					num2 = num3;
					num = 12;
					break;
					IL_0186:
					num = 16;
					break;
					IL_030e:
					num = 29;
					break;
					IL_024c:
					num = 30;
					break;
					IL_02b8:
					num = 6;
					break;
					IL_01af:
					num = 31;
					break;
				}
			}
		}
	}
}
