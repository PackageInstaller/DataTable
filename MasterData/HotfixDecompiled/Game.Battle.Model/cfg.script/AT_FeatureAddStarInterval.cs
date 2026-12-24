namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("特性_阶梯加星", 0)]
	public class AT_FeatureAddStarInterval : CActionTask, IMemoryPackable<AT_FeatureAddStarInterval>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_FeatureAddStarIntervalFormatter : MemoryPackFormatter<AT_FeatureAddStarInterval>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FeatureAddStarInterval value)
			{
				AT_FeatureAddStarInterval.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_FeatureAddStarInterval value)
			{
				cfg.script.AT_FeatureAddStarInterval.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("attribute")]
		[LubanName("attribute")]
		[MemoryPackOrder(0)]
		public cfg.Cultivation.EAttributeType Attribute;

		[fsSerializeAs("CheckRange")]
		[LubanName("CheckRange")]
		[MemoryPackOrder(1)]
		public EChessCheckRange CheckRange;

		[fsSerializeAs("iv")]
		[LubanName("interval")]
		[MemoryPackOrder(2)]
		public int Interval;

		[fsSerializeAs("s")]
		[LubanName("addStar")]
		[MemoryPackOrder(3)]
		public int AddStar;

		[fsSerializeAs("tags")]
		[LubanName("targetTags")]
		[MemoryPackOrder(4)]
		public List<cfg.Board.EChessTag> TargetTags;

		[fsSerializeAs("bt")]
		[LubanName("bTotal")]
		[MemoryPackOrder(5)]
		public bool BTotal;

		[fsSerializeAs("bbc")]
		[LubanName("bOnlyOnBuffCell")]
		[MemoryPackOrder(6)]
		public bool BOnlyOnBuffCell;

		[fsSerializeAs("bul")]
		[LubanName("bOnlyUnlinkedToCharacter")]
		[MemoryPackOrder(7)]
		public bool BOnlyUnlinkedToCharacter;

		[fsSerializeAs("mas")]
		[LubanName("maxAddStar")]
		[MemoryPackOrder(8)]
		public int MaxAddStar;

		public const int __ID__ = 1425798379;

		[MemoryPackConstructor]
		public AT_FeatureAddStarInterval()
		{
		}

		public AT_FeatureAddStarInterval(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor(_buf);
					Attribute = (cfg.Cultivation.EAttributeType)((ByteBuf)(_buf)).ReadInt();
					CheckRange = (EChessCheckRange)((ByteBuf)(_buf)).ReadInt();
					Interval = ((ByteBuf)(_buf)).ReadInt();
					AddStar = ((ByteBuf)(_buf)).ReadInt();
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					TargetTags = new List<cfg.Board.EChessTag>(num3);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00be;
				case 3:
					num = ((num2 < num3) ? 1 : 2);
					break;
				case 1:
				{
					cfg.Board.EChessTag item = (cfg.Board.EChessTag)((ByteBuf)(_buf)).ReadInt();
					TargetTags.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00be;
				}
				case 2:
					{
						BTotal = ((ByteBuf)(_buf)).ReadBool();
						BOnlyOnBuffCell = ((ByteBuf)(_buf)).ReadBool();
						BOnlyUnlinkedToCharacter = ((ByteBuf)(_buf)).ReadBool();
						MaxAddStar = ((ByteBuf)(_buf)).ReadInt();
						return;
					}
					IL_00be:
					num = 3;
					break;
				}
			}
		}

		public static AT_FeatureAddStarInterval DeserializeAT_FeatureAddStarInterval(ByteBuf _buf)
		{
			return new AT_FeatureAddStarInterval(_buf);
		}

		public override int GetTypeId()
		{
			return 1425798379;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CActionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CActionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ Attribute:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Attribute.ToString();
			array[2] = ",CheckRange:";
			array[3] = CheckRange.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Interval:";
			array[5] = Interval.ToString();
			array[6] = ",AddStar:";
			array[7] = AddStar.ToString();
			array[8] = ",TargetTags:";
			array[9] = StringUtil.CollectionToString((IEnumerable<cfg.Board.EChessTag>)(TargetTags));
			array[ExprUtility.Add((-201418147), (201418157))] = ",BTotal:";
			array[11] = BTotal.ToString();
			array[12] = ",BOnlyOnBuffCell:";
			array[13] = BOnlyOnBuffCell.ToString();
			array[14] = ",BOnlyUnlinkedToCharacter:";
			array[0x7FE0CA88 ^ 2145438343] = BOnlyUnlinkedToCharacter.ToString();
			array[16] = ",MaxAddStar:";
			array[17] = MaxAddStar.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_FeatureAddStarInterval()
		{
			cfg.script.AT_FeatureAddStarInterval.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1996_default;
			__obf_state_1996_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.EChessTag>)(new UnmanagedFormatter<cfg.Board.EChessTag>()));
				return;
			__obf_state_1996_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.Board.EChessTag>>())
				{
					goto __obf_state_1996_2;
				}
				goto IL_00b0;
			__obf_state_1996_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_FeatureAddStarInterval[]>())
				{
					goto __obf_state_1996_4;
				}
				goto IL_0107;
			__obf_state_1996_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.EChessTag>())
				{
					goto __obf_state_1996_9;
				}
				return;
			__obf_state_1996_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_FeatureAddStarInterval[]>)(new ArrayFormatter<AT_FeatureAddStarInterval>()));
				goto IL_0107;
			__obf_state_1996_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_FeatureAddStarInterval>)(new AT_FeatureAddStarIntervalFormatter()));
				goto IL_0065;
			__obf_state_1996_11:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Cultivation.EAttributeType>())
				{
					goto __obf_state_1996_5;
				}
				goto IL_0075;
			__obf_state_1996_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_FeatureAddStarInterval>())
				{
					goto __obf_state_1996_8;
				}
				goto IL_0065;
			__obf_state_1996_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Cultivation.EAttributeType>)(new UnmanagedFormatter<cfg.Cultivation.EAttributeType>()));
				goto IL_0075;
			__obf_state_1996_10:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EChessCheckRange>())
				{
					goto __obf_state_1996_1;
				}
				goto IL_00cc;
			__obf_state_1996_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.Board.EChessTag>>)(new ListFormatter<cfg.Board.EChessTag>()));
				goto IL_00b0;
			__obf_state_1996_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EChessCheckRange>)(new UnmanagedFormatter<EChessCheckRange>()));
					goto IL_00cc;
				}
			IL_00b0:
				goto __obf_state_1996_6;
			IL_00cc:
				goto __obf_state_1996_7;
			IL_0107:
				goto __obf_state_1996_11;
			IL_0075:
				goto __obf_state_1996_10;
			IL_0065:
				goto __obf_state_1996_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FeatureAddStarInterval? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Attribute, in value.CheckRange, in value.Interval, in value.AddStar);
			writer.WriteValue(in value.TargetTags);
			writer.WriteUnmanaged(in value.BTotal, in value.BOnlyOnBuffCell, in value.BOnlyUnlinkedToCharacter, in value.MaxAddStar);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_FeatureAddStarInterval? value)
		{
			int num = 49;
			bool bTotal = default;
			byte b2 = default;
			int maxAddStar = default;
			bool bOnlyUnlinkedToCharacter = default;
			int addStar = default;
			cfg.Cultivation.EAttributeType attribute = default;
			int interval = default;
			bool isUserDisabled = default;
			bool bOnlyOnBuffCell = default;
			AT_FeatureAddStarInterval aT_FeatureAddStarInterval = default;
			List<cfg.Board.EChessTag> targetTags = default;
			EChessCheckRange checkRange = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bTotal);
					if (b2 != 7)
					{
						num = 73;
						break;
					}
					goto IL_0621;
				case 78:
					value.MaxAddStar = maxAddStar;
					goto IL_0538;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyUnlinkedToCharacter);
					if (b2 != 9)
					{
						num = 60;
						break;
					}
					goto IL_0621;
				case 12:
					if ((1) <= b2)
					{
						num = 27;
						break;
					}
					goto IL_0ce8;
				case 20:
					value.AddStar = addStar;
					goto IL_0b87;
				case 65:
					value.Attribute = attribute;
					goto IL_0ae4;
				case 15:
					num = ((value != null) ? 72 : 71);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out interval);
					if (b2 != 4)
					{
						num = 54;
						break;
					}
					goto IL_0621;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out maxAddStar);
					if (b2 != 10)
					{
					}
					goto IL_0621;
				case 46:
					value._isUserDisabled = isUserDisabled;
					goto IL_0693;
				case 16:
					if (6 <= b2)
					{
						num = 48;
						break;
					}
					goto IL_0bd5;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					if (b2 != 5)
					{
						num = 29;
						break;
					}
					goto IL_0621;
				case 4:
					value.BOnlyOnBuffCell = bOnlyOnBuffCell;
					goto IL_01c5;
				case 33:
				{
					AT_FeatureAddStarInterval? obj = value;
					if (obj == null)
					{
						aT_FeatureAddStarInterval = obj;
						num = 57;
					}
					else
					{
						aT_FeatureAddStarInterval = obj;
						num = 19;
					}
					break;
				}
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref targetTags);
					if (b2 != 6)
					{
						num = 40;
						break;
					}
					goto IL_0621;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b2 != 3)
					{
						num = 23;
						break;
					}
					goto IL_0621;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b2 != 3)
					{
						num = 68;
						break;
					}
					goto IL_0621;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyOnBuffCell);
					if (b2 != 8)
					{
						num = 61;
						break;
					}
					goto IL_0621;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					if (b2 != 2)
					{
						num = 24;
						break;
					}
					goto IL_0621;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out maxAddStar);
					_ = 10;
					goto IL_0621;
				case 37:
					value.BTotal = bTotal;
					goto IL_07e3;
				case 30:
					num = ((b2 <= b) ? 75 : 6);
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 2;
						break;
					}
					goto IL_0621;
				case 64:
					value.Interval = interval;
					goto IL_0afc;
				case 59:
					value._isUserDisabled = isUserDisabled;
					value.Attribute = attribute;
					value.CheckRange = checkRange;
					value.Interval = interval;
					value.AddStar = addStar;
					value.TargetTags = targetTags;
					value.BTotal = bTotal;
					value.BOnlyOnBuffCell = bOnlyOnBuffCell;
					value.BOnlyUnlinkedToCharacter = bOnlyUnlinkedToCharacter;
					value.MaxAddStar = maxAddStar;
					goto IL_0538;
				case 52:
					if (9 <= b2)
					{
						num = 62;
						break;
					}
					goto IL_0af0;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					if (b2 != 2)
					{
						num = 77;
						break;
					}
					goto IL_0621;
				case 1:
					value.TargetTags = targetTags;
					goto IL_0544;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.Cultivation.EAttributeType, cfg.script.EChessCheckRange, int, int>(out isUserDisabled, out attribute, out checkRange, out interval, out addStar);
					targetTags = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.Board.EChessTag>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, int>(out bTotal, out bOnlyOnBuffCell, out bOnlyUnlinkedToCharacter, out maxAddStar);
					goto IL_057a;
				case 35:
					if (5 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_09e1;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyUnlinkedToCharacter);
					if (b2 != 9)
					{
						num = 32;
						break;
					}
					goto IL_0621;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_0ce8;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref targetTags);
					if (b2 != 6)
					{
						num = 36;
						break;
					}
					goto IL_0621;
				case 48:
					value.TargetTags = targetTags;
					goto IL_0bd5;
				case 21:
					if (4 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0b08;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = (MemoryPackSerializer.release ? 67 : 43);
					}
					else
					{
						num = 47;
					}
					break;
				case 47:
					value = null;
					goto IL_0538;
				case 11:
					b = (byte)num3;
					num = ((b2 != b) ? 30 : 15);
					break;
				case 76:
					value.MaxAddStar = maxAddStar;
					goto IL_0538;
				case 69:
					value.BTotal = bTotal;
					goto IL_01a3;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 66;
						break;
					}
					goto IL_0621;
				case 31:
					if (2 <= b2)
					{
						num = 7;
						break;
					}
					goto IL_0cb4;
				case 9:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					attribute = (cfg.Cultivation.EAttributeType)(0);
					checkRange = (EChessCheckRange)(0);
					interval = 0;
					addStar = ExprUtility.Multiply((-1691519837), (0));
					targetTags = null;
					bTotal = (byte)(0) != 0;
					bOnlyOnBuffCell = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bOnlyUnlinkedToCharacter = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					maxAddStar = 0;
					goto IL_0b58;
				case 56:
					value.BOnlyOnBuffCell = bOnlyOnBuffCell;
					goto IL_06da;
				case 50:
					if (8 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_01c5;
				case 0:
					if (8 <= b2)
					{
						num = 56;
						break;
					}
					goto IL_06da;
				case 18:
					if (3 <= b2)
					{
						num = 39;
						break;
					}
					goto IL_07ef;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out interval);
					if (b2 != 4)
					{
						num = 74;
						break;
					}
					goto IL_0621;
				case 14:
					value.Interval = interval;
					goto IL_0b08;
				case 72:
					isUserDisabled = value._isUserDisabled;
					attribute = value.Attribute;
					checkRange = value.CheckRange;
					interval = value.Interval;
					addStar = value.AddStar;
					targetTags = value.TargetTags;
					bTotal = value.BTotal;
					bOnlyOnBuffCell = value.BOnlyOnBuffCell;
					bOnlyUnlinkedToCharacter = value.BOnlyUnlinkedToCharacter;
					maxAddStar = value.MaxAddStar;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out interval);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref targetTags);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bTotal);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyOnBuffCell);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyUnlinkedToCharacter);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out maxAddStar);
					goto IL_033d;
				case 75:
					num = ((value == null) ? 9 : 13);
					break;
				case 7:
					value.Attribute = attribute;
					goto IL_0cb4;
				case 44:
					if (9 <= b2)
					{
						num = 3;
						break;
					}
					goto IL_0262;
				case 34:
					if (4 <= b2)
					{
						num = 64;
						break;
					}
					goto IL_0afc;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyOnBuffCell);
					if (b2 != 8)
					{
						num = 28;
						break;
					}
					goto IL_0621;
				case 67:
					num2 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0cf4;
				case 42:
					if (5 <= b2)
					{
						num = 20;
						break;
					}
					goto IL_0b87;
				case 13:
					isUserDisabled = value._isUserDisabled;
					attribute = value.Attribute;
					checkRange = value.CheckRange;
					interval = value.Interval;
					addStar = value.AddStar;
					targetTags = value.TargetTags;
					bTotal = value.BTotal;
					bOnlyOnBuffCell = value.BOnlyOnBuffCell;
					bOnlyUnlinkedToCharacter = value.BOnlyUnlinkedToCharacter;
					maxAddStar = value.MaxAddStar;
					goto IL_0b58;
				case 17:
					value.AddStar = addStar;
					goto IL_09e1;
				case 57:
					return;
				case 5:
					if (3 <= b2)
					{
						num = 10;
						break;
					}
					goto IL_0814;
				case 51:
					if ((1) <= b2)
					{
						num = 46;
						break;
					}
					goto IL_0693;
				case 62:
					value.BOnlyUnlinkedToCharacter = bOnlyUnlinkedToCharacter;
					goto IL_0af0;
				case 45:
					if (7 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_07e3;
				case 53:
					value = new AT_FeatureAddStarInterval();
					num = (MemoryPackSerializer.release ? 51 : 12);
					break;
				case 25:
					if (10 <= b2)
					{
						num = 76;
						break;
					}
					goto IL_0538;
				case 8:
					if (value != null)
					{
						goto IL_033d;
					}
					goto IL_057a;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bTotal);
					if (b2 != 7)
					{
						num = 63;
						break;
					}
					goto IL_0621;
				case 70:
					if (7 <= b2)
					{
						num = 69;
						break;
					}
					goto IL_01a3;
				case 43:
					num2 = 10;
					goto IL_0cf4;
				case 41:
					if (2 <= b2)
					{
						num = 65;
						break;
					}
					goto IL_0ae4;
				case 39:
					value.CheckRange = checkRange;
					goto IL_07ef;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					if (b2 != 5)
					{
						num = 58;
						break;
					}
					goto IL_0621;
				case 22:
					if (10 <= b2)
					{
						num = 78;
						break;
					}
					goto IL_0538;
				case 3:
					value.BOnlyUnlinkedToCharacter = bOnlyUnlinkedToCharacter;
					goto IL_0262;
				case 26:
					if (6 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_0544;
				case 10:
					value.CheckRange = checkRange;
					goto IL_0814;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_FeatureAddStarInterval)), ((b)), ((b2)));
					goto IL_0538;
				case 19:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_FeatureAddStarInterval)).OnAfterDeserialize();
						return;
					}
					IL_0af0:
					num = 25;
					break;
					IL_0afc:
					num = 42;
					break;
					IL_0621:
					num = 8;
					break;
					IL_0814:
					num = 34;
					break;
					IL_0cf4:
					num3 = num2;
					num = 11;
					break;
					IL_07e3:
					num = 50;
					break;
					IL_0262:
					num = 22;
					break;
					IL_0538:
					num = 33;
					break;
					IL_033d:
					num = 59;
					break;
					IL_07ef:
					num = 21;
					break;
					IL_0ae4:
					num = 5;
					break;
					IL_06da:
					num = 52;
					break;
					IL_0b58:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 38 : 55);
						break;
					}
					goto IL_0621;
					IL_0b87:
					num = 16;
					break;
					IL_0cb4:
					num = 18;
					break;
					IL_01a3:
					num = 0;
					break;
					IL_01c5:
					num = 44;
					break;
					IL_0ce8:
					num = 41;
					break;
					IL_0b08:
					num = 35;
					break;
					IL_0bd5:
					num = 70;
					break;
					IL_0693:
					num = 31;
					break;
					IL_09e1:
					num = 26;
					break;
					IL_057a:
					num = 53;
					break;
					IL_0544:
					num = 45;
					break;
				}
			}
		}
	}
}
