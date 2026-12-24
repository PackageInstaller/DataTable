namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("角色卡范围棋子数量", 0)]
	public class CT_CheckCharacterRangeChessCnt : CConditionTask, IMemoryPackable<CT_CheckCharacterRangeChessCnt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckCharacterRangeChessCntFormatter : MemoryPackFormatter<CT_CheckCharacterRangeChessCnt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterRangeChessCnt value)
			{
				CT_CheckCharacterRangeChessCnt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterRangeChessCnt value)
			{
				cfg.script.CT_CheckCharacterRangeChessCnt.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ip")]
		[LubanName("Ipid")]
		[MemoryPackOrder(0)]
		public cfg.ip_character.IPCharacterEnum Ipid;

		[fsSerializeAs("cr")]
		[LubanName("CheckRange")]
		[MemoryPackOrder(1)]
		public EChessCheckRange CheckRange;

		[fsSerializeAs("b")]
		[LubanName("BuffType")]
		[MemoryPackOrder(2)]
		public cfg.Board.ECellBuff BuffType;

		[fsSerializeAs("lmin")]
		[LubanName("LevelMin")]
		[MemoryPackOrder(3)]
		public int LevelMin;

		[fsSerializeAs("lmax")]
		[LubanName("LevelMax")]
		[MemoryPackOrder(4)]
		public int LevelMax;

		[fsSerializeAs("cmpType")]
		[LubanName("cmpType")]
		[MemoryPackOrder(5)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("tags")]
		[LubanName("targetTags")]
		[MemoryPackOrder(6)]
		public List<cfg.Board.EChessTag> TargetTags;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(7)]
		public int Value;

		public const int __ID__ = -1316853830;

		[MemoryPackConstructor]
		public CT_CheckCharacterRangeChessCnt()
		{
		}

		public CT_CheckCharacterRangeChessCnt(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					cfg.Board.EChessTag item = (cfg.Board.EChessTag)((ByteBuf)(_buf)).ReadInt();
					TargetTags.Add(item);
					num2 += 1;
					goto IL_0104;
				}
				default:
					base..ctor(_buf);
					Ipid = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					CheckRange = (EChessCheckRange)((ByteBuf)(_buf)).ReadInt();
					BuffType = (cfg.Board.ECellBuff)((ByteBuf)(_buf)).ReadInt();
					LevelMin = ((ByteBuf)(_buf)).ReadInt();
					LevelMax = ((ByteBuf)(_buf)).ReadInt();
					CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					TargetTags = new List<cfg.Board.EChessTag>(num3);
					num2 = 0;
					goto IL_0104;
				case 0:
					num = ((num2 < num3) ? 2 : 3);
					break;
				case 3:
					{
						Value = ((ByteBuf)(_buf)).ReadInt();
						return;
					}
					IL_0104:
					num = 0;
					break;
				}
			}
		}

		public static CT_CheckCharacterRangeChessCnt DeserializeCT_CheckCharacterRangeChessCnt(ByteBuf _buf)
		{
			return new CT_CheckCharacterRangeChessCnt(_buf);
		}

		public override int GetTypeId()
		{
			return -1316853830;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CConditionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CConditionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",Ipid:";
			array[3] = Ipid.ToString();
			array[4] = ",CheckRange:";
			array[5] = CheckRange.ToString();
			array[6] = ",BuffType:";
			array[7] = BuffType.ToString();
			array[8] = ",LevelMin:";
			array[9] = LevelMin.ToString();
			array[10] = ",LevelMax:";
			array[11] = LevelMax.ToString();
			array[12] = ",CmpType:";
			array[13] = CmpType.ToString();
			array[14] = ",TargetTags:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = StringUtil.CollectionToString((IEnumerable<cfg.Board.EChessTag>)(TargetTags));
			array[16] = ",Value:";
			array[17] = Value.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckCharacterRangeChessCnt()
		{
			cfg.script.CT_CheckCharacterRangeChessCnt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2007_default;
			__obf_state_2007_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EChessCheckRange>)(new UnmanagedFormatter<EChessCheckRange>()));
				goto IL_01ac;
			__obf_state_2007_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.ip_character.IPCharacterEnum>)(new UnmanagedFormatter<cfg.ip_character.IPCharacterEnum>()));
				goto IL_01cb;
			__obf_state_2007_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.EChessTag>())
				{
					goto __obf_state_2007_9;
				}
				return;
			__obf_state_2007_12:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterRangeChessCnt>)(new CT_CheckCharacterRangeChessCntFormatter()));
				goto IL_01a1;
			__obf_state_2007_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterRangeChessCnt>())
				{
					goto __obf_state_2007_12;
				}
				goto IL_01a1;
			__obf_state_2007_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EChessCheckRange>())
				{
					goto __obf_state_2007_7;
				}
				goto IL_01ac;
			__obf_state_2007_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterRangeChessCnt[]>())
				{
					goto __obf_state_2007_15;
				}
				goto IL_014b;
			__obf_state_2007_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
				goto IL_00f1;
			__obf_state_2007_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.EChessTag>)(new UnmanagedFormatter<cfg.Board.EChessTag>()));
				return;
			__obf_state_2007_13:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_2007_4;
				}
				goto IL_0185;
			__obf_state_2007_14:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.Board.EChessTag>>())
				{
					goto __obf_state_2007_11;
				}
				goto IL_00e6;
			__obf_state_2007_15:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterRangeChessCnt[]>)(new ArrayFormatter<CT_CheckCharacterRangeChessCnt>()));
				goto IL_014b;
			__obf_state_2007_8:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_2007_0;
				}
				goto IL_00f1;
			__obf_state_2007_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				goto IL_0185;
			__obf_state_2007_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.Board.EChessTag>>)(new ListFormatter<cfg.Board.EChessTag>()));
				goto IL_00e6;
			__obf_state_2007_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.ip_character.IPCharacterEnum>())
					{
						goto __obf_state_2007_2;
					}
					goto IL_01cb;
				}
			IL_01a1:
				goto __obf_state_2007_5;
			IL_00e6:
				goto __obf_state_2007_1;
			IL_01ac:
				goto __obf_state_2007_8;
			IL_0185:
				goto __obf_state_2007_14;
			IL_00f1:
				goto __obf_state_2007_13;
			IL_014b:
				goto __obf_state_2007_3;
			IL_01cb:
				goto __obf_state_2007_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterRangeChessCnt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (10) : ExprUtility.Add((-201418147), (201418157)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Ipid, in value.CheckRange, in value.BuffType, in value.LevelMin, in value.LevelMax, in value.CmpType);
			writer.WriteValue(in value.TargetTags);
			writer.WriteUnmanaged(in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterRangeChessCnt? value)
		{
			int num = 13;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			cfg.ip_character.IPCharacterEnum ipid = default;
			EChessCheckRange checkRange = default;
			cfg.Board.ECellBuff buffType = default;
			int levelMin = default;
			int levelMax = default;
			ENumericCmpType cmpType = default;
			List<cfg.Board.EChessTag> targetTags = default;
			int value2 = default;
			byte b2 = default;
			CT_CheckCharacterRangeChessCnt cT_CheckCharacterRangeChessCnt = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 70:
					if (6 <= b)
					{
						num = 74;
						break;
					}
					goto IL_08b5;
				case 68:
					if (10 <= b)
					{
						num = 78;
						break;
					}
					goto IL_05a9;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_052e;
				case 32:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					ipid = value.Ipid;
					checkRange = value.CheckRange;
					buffType = value.BuffType;
					levelMin = value.LevelMin;
					levelMax = value.LevelMax;
					cmpType = value.CmpType;
					targetTags = value.TargetTags;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out levelMin);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out levelMax);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref targetTags);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_03b8;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.ip_character.IPCharacterEnum, cfg.script.EChessCheckRange, cfg.Board.ECellBuff, int, int, cfg.script.ENumericCmpType>(out isUserDisabled, out invert, out ipid, out checkRange, out buffType, out levelMin, out levelMax, out cmpType);
					targetTags = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.Board.EChessTag>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_0348;
				case 2:
					if (3 <= b)
					{
						num = 60;
						break;
					}
					goto IL_04a3;
				case 21:
					value.CmpType = cmpType;
					goto IL_0c67;
				case 65:
					value.Invert = invert;
					goto IL_0a87;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_061e;
				case 6:
					value.CmpType = cmpType;
					goto IL_0314;
				case 72:
					num = ((value == null) ? 76 : 32);
					break;
				case 3:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					ipid = value.Ipid;
					checkRange = value.CheckRange;
					buffType = value.BuffType;
					levelMin = value.LevelMin;
					levelMax = value.LevelMax;
					cmpType = value.CmpType;
					targetTags = value.TargetTags;
					value2 = value.Value;
					goto IL_015b;
				case 14:
					if (8 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0314;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out levelMax);
					if (b != 7)
					{
						num = 73;
						break;
					}
					goto IL_061e;
				case 11:
					value.LevelMax = levelMax;
					goto IL_02c5;
				case 60:
					value.Ipid = ipid;
					goto IL_04a3;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_061e;
				case 67:
					if (9 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0aa0;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_061e;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref targetTags);
					if (b != 9)
					{
						num = 26;
						break;
					}
					goto IL_061e;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 64;
						break;
					}
					goto IL_061e;
				case 75:
					num = ((b <= b2) ? 25 : 33);
					break;
				case 15:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					goto IL_089d;
				case 9:
					value.CheckRange = checkRange;
					goto IL_0a57;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out levelMin);
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_061e;
				case 78:
					value.Value = value2;
					goto IL_05a9;
				case 45:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_09f4;
				case 7:
					value.BuffType = buffType;
					goto IL_0916;
				case 22:
					return;
				case 40:
					if (2 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0182;
				case 24:
					if (9 <= b)
					{
						num = 47;
						break;
					}
					goto IL_062a;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_061e;
				case 69:
					value.Invert = invert;
					goto IL_0182;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 57;
						break;
					}
					goto IL_061e;
				case 23:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Ipid = ipid;
					value.CheckRange = checkRange;
					value.BuffType = buffType;
					value.LevelMin = levelMin;
					value.LevelMax = levelMax;
					value.CmpType = cmpType;
					value.TargetTags = targetTags;
					value.Value = value2;
					goto IL_05a9;
				case 34:
					value._isUserDisabled = isUserDisabled;
					goto IL_09f4;
				case 44:
					value.LevelMax = levelMax;
					goto IL_089d;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_061e;
				case 30:
					value.BuffType = buffType;
					goto IL_0ac4;
				case 12:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_07be;
				case 59:
					if ((1) <= b)
					{
						num = 77;
						break;
					}
					goto IL_09be;
				case 39:
					value.LevelMin = levelMin;
					goto IL_07be;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out levelMin);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_061e;
				case 16:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_05a9;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 8)
					{
						num = 5;
						break;
					}
					goto IL_061e;
				case 66:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0916;
				case 61:
					num3 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0d2d;
				case 10:
					if (value == null)
					{
						goto IL_0348;
					}
					goto IL_03b8;
				case 25:
					num = ((value == null) ? 1 : 3);
					break;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_061e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 61 : 20);
					}
					else
					{
						num = 58;
					}
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_061e;
				case 71:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_01bc;
				case 35:
					value.TargetTags = targetTags;
					goto IL_0aa0;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out levelMax);
					if (b != 7)
					{
						num = 31;
						break;
					}
					goto IL_061e;
				case 47:
					value.TargetTags = targetTags;
					goto IL_062a;
				case 49:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0ac4;
				case 17:
					value.Value = value2;
					goto IL_05a9;
				case 74:
					value.LevelMin = levelMin;
					goto IL_08b5;
				case 27:
				{
					CT_CheckCharacterRangeChessCnt? obj = value;
					if (obj == null)
					{
						cT_CheckCharacterRangeChessCnt = obj;
						num = 22;
					}
					else
					{
						cT_CheckCharacterRangeChessCnt = obj;
						num = 28;
					}
					break;
				}
				case 58:
					value = null;
					goto IL_05a9;
				case 63:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_02c5;
				case 8:
					if (2 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0a87;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 10;
					goto IL_061e;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_061e;
				case 1:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					ipid = (cfg.ip_character.IPCharacterEnum)(0);
					checkRange = (EChessCheckRange)ExprUtility.Multiply((-1691519837), (0));
					buffType = (cfg.Board.ECellBuff)ExprUtility.Multiply((-1691519837), (0));
					levelMin = 0;
					levelMax = 0;
					cmpType = (ENumericCmpType)(0);
					targetTags = null;
					value2 = 0;
					goto IL_015b;
				case 36:
					value = new CT_CheckCharacterRangeChessCnt();
					num = ((!MemoryPackSerializer.release) ? 45 : 59);
					break;
				case 41:
					if (8 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0c67;
				case 51:
					value.CheckRange = checkRange;
					goto IL_052e;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref targetTags);
					if (b != 9)
					{
						num = 48;
						break;
					}
					goto IL_061e;
				case 56:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0a57;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_061e;
				case 77:
					value._isUserDisabled = isUserDisabled;
					goto IL_09be;
				case 4:
					value.Ipid = ipid;
					goto IL_01bc;
				case 20:
					num3 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0d2d;
				case 19:
					b2 = (byte)num2;
					num = ((b == b2) ? 72 : 75);
					break;
				case 33:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckCharacterRangeChessCnt)), ((b2)), ((b)));
					goto IL_05a9;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 8)
					{
						num = 55;
						break;
					}
					goto IL_061e;
				case 28:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckCharacterRangeChessCnt)).OnAfterDeserialize();
						return;
					}
					IL_089d:
					num = 14;
					break;
					IL_0a87:
					num = 2;
					break;
					IL_0c67:
					num = 67;
					break;
					IL_05a9:
					num = 27;
					break;
					IL_04a3:
					num = 56;
					break;
					IL_0aa0:
					num = 16;
					break;
					IL_01bc:
					num = 54;
					break;
					IL_02c5:
					num = 41;
					break;
					IL_0348:
					num = 36;
					break;
					IL_0d2d:
					num2 = num3;
					num = 19;
					break;
					IL_015b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 62 : 18);
						break;
					}
					goto IL_061e;
					IL_03b8:
					num = 23;
					break;
					IL_09be:
					num = 40;
					break;
					IL_052e:
					num = 66;
					break;
					IL_07be:
					num = 63;
					break;
					IL_0ac4:
					num = 70;
					break;
					IL_0314:
					num = 24;
					break;
					IL_062a:
					num = 68;
					break;
					IL_0182:
					num = 71;
					break;
					IL_0916:
					num = 12;
					break;
					IL_08b5:
					num = 15;
					break;
					IL_09f4:
					num = 8;
					break;
					IL_061e:
					num = 10;
					break;
					IL_0a57:
					num = 49;
					break;
				}
			}
		}
	}
}
