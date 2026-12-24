namespace VGame.Battle.Model
{
	[Name("上报技能成就值", 0)]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_ReportAchievementValue : ATargetScriptBase, IMemoryPackable<TS_ReportAchievementValue>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_ReportAchievementValueFormatter : MemoryPackFormatter<TS_ReportAchievementValue>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ReportAchievementValue value)
			{
				TS_ReportAchievementValue.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_ReportAchievementValue value)
			{
				TS_ReportAchievementValue.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[MemoryPackOrder(0)]
		public cfg.Achievement.EBattleSubKey AchievementKey;

		public ValueInput<int> Value;

		public FlowInput input;

		public FlowOutput output;

		static TS_ReportAchievementValue()
		{
			TS_ReportAchievementValue.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2429_default;
			__obf_state_2429_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Achievement.EBattleSubKey>)(new UnmanagedFormatter<cfg.Achievement.EBattleSubKey>()));
				return;
			__obf_state_2429_2:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ReportAchievementValue[]>())
				{
					goto __obf_state_2429_1;
				}
				goto IL_00a1;
			__obf_state_2429_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ReportAchievementValue[]>)(new ArrayFormatter<TS_ReportAchievementValue>()));
				goto IL_00a1;
			__obf_state_2429_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ReportAchievementValue>())
				{
					goto __obf_state_2429_3;
				}
				goto IL_00ba;
			__obf_state_2429_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ReportAchievementValue>)(new TS_ReportAchievementValueFormatter()));
				goto IL_00ba;
			__obf_state_2429_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2429_7;
				}
				goto IL_0096;
			__obf_state_2429_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0096;
			__obf_state_2429_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.Achievement.EBattleSubKey>())
					{
						goto __obf_state_2429_0;
					}
					return;
				}
			IL_0096:
				goto __obf_state_2429_4;
			IL_00a1:
				goto __obf_state_2429_5;
			IL_00ba:
				goto __obf_state_2429_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ReportAchievementValue? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.AchievementKey, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_ReportAchievementValue? value)
		{
			int num = 59;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			cfg.Achievement.EBattleSubKey achievementKey = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 35:
					value = null;
					return;
				case 21:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					achievementKey = value.AchievementKey;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Achievement.EBattleSubKey>(out achievementKey);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0339;
				case 45:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					achievementKey = (cfg.Achievement.EBattleSubKey)(0);
					num3 = 0;
					goto IL_0157;
				case 50:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_04a1;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_08d8;
				case 43:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0663;
				case 10:
					value._ID = iD;
					goto IL_0147;
				case 24:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.AchievementKey = achievementKey;
					value.nodeIndex = num3;
					return;
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_02cd;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_08d8;
				case 58:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0147;
				case 60:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_04ad;
				case 52:
					value._grouptag = grouptag;
					goto IL_05a7;
				case 47:
					value = new TS_ReportAchievementValue();
					num = ((!MemoryPackSerializer.release) ? 4 : 1);
					break;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_08d8;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_08d8;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_0663;
				case 39:
					value._name = text2;
					goto IL_04ad;
				case 36:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_071d;
				case 2:
					value.AchievementKey = achievementKey;
					goto IL_04a1;
				case 8:
					value.nodeIndex = num3;
					return;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Achievement.EBattleSubKey>(out achievementKey);
					if (b != 7)
					{
						num = 18;
						break;
					}
					goto IL_08d8;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_08d8;
				case 17:
					value.AchievementKey = achievementKey;
					goto IL_0a09;
				case 7:
					num = ((value == null) ? 37 : 21);
					break;
				case 29:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					achievementKey = value.AchievementKey;
					num3 = value.nodeIndex;
					goto IL_0157;
				case 26:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					return;
				case 28:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0a09;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_08d8;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 56;
						break;
					}
					goto IL_08d8;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_08d8;
				case 6:
					num = ((b <= b2) ? 32 : 51);
					break;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_08d8;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_08d8;
				case 0:
					value._UID = uID;
					goto IL_02cd;
				case 25:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_05a7;
				case 33:
					value._inputPortValues = inputPortValues;
					goto IL_09f1;
				case 51:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_ReportAchievementValue)), ((b2)), ((b)));
					return;
				case 5:
					value._grouptag = grouptag;
					goto IL_071d;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Achievement.EBattleSubKey>(out achievementKey);
					if (b != 7)
					{
						num = 44;
						break;
					}
					goto IL_08d8;
				case 20:
					b2 = (byte)num2;
					num = ((b == b2) ? 7 : 6);
					break;
				case 27:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_09f1;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Achievement.EBattleSubKey, int>(out achievementKey, out num3);
					goto IL_097f;
				case 1:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0851;
				case 38:
					value._UID = uID;
					goto IL_0851;
				case 12:
					value.nodeIndex = num3;
					return;
				case 61:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_08d8;
				case 13:
					if (8 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 22:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0814;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_08d8;
				case 57:
					value._ID = iD;
					goto IL_010b;
				case 30:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0567;
				case 14:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0123;
				case 19:
					value._tag = text;
					goto IL_0814;
				case 54:
					if (value != null)
					{
						goto IL_0339;
					}
					goto IL_097f;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_08d8;
				case 46:
					if (5 <= b)
					{
						num = 57;
						break;
					}
					goto IL_010b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 35;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 8 : 8);
					num = 20;
					break;
				case 53:
					value._name = text2;
					goto IL_0567;
				case 41:
					value._tag = text;
					goto IL_0123;
				case 32:
					num = ((value != null) ? 29 : 45);
					break;
				case 15:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							num = 3;
							break;
						}
						goto IL_08d8;
					}
					IL_0339:
					num = 24;
					break;
					IL_0663:
					num = 28;
					break;
					IL_071d:
					num = 14;
					break;
					IL_0123:
					num = 46;
					break;
					IL_0567:
					num = 25;
					break;
					IL_010b:
					num = 27;
					break;
					IL_0814:
					num = 58;
					break;
					IL_08d8:
					num = 54;
					break;
					IL_0851:
					num = 30;
					break;
					IL_097f:
					num = 47;
					break;
					IL_05a7:
					num = 22;
					break;
					IL_04a1:
					num = 13;
					break;
					IL_09f1:
					num = 50;
					break;
					IL_04ad:
					num = 36;
					break;
					IL_0157:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 55);
						break;
					}
					goto IL_08d8;
					IL_02cd:
					num = 60;
					break;
					IL_0147:
					num = 43;
					break;
					IL_0a09:
					num = 26;
					break;
				}
			}
		}
	}
}
