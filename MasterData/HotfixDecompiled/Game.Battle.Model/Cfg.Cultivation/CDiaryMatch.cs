namespace Cfg.Cultivation
{
	public sealed class CDiaryMatch : IMessage<CDiaryMatch>, IMessage, IEquatable<CDiaryMatch>, IDeepCloneable<CDiaryMatch>, IBufferMessage
	{
		private static readonly MessageParser<CDiaryMatch> _parser = new MessageParser<CDiaryMatch>(() => new CDiaryMatch());

		private UnknownFieldSet _unknownFields;

		public const int DiaryIDFieldNumber = 1;

		private int diaryID_;

		public const int PriorityFieldNumber = 2;

		private int priority_;

		public const int FightResultFieldNumber = 3;

		private int fightResult_;

		public const int OurHPCompareFieldNumber = 4;

		private EDiaryHPCompare ourHPCompare_;

		public const int OurHPFieldNumber = 5;

		private int ourHP_;

		public const int EnemyHPCompareFieldNumber = 6;

		private EDiaryHPCompare enemyHPCompare_;

		public const int EnemyHPFieldNumber = 7;

		private int enemyHP_;

		public const int TextListFieldNumber = 8;

		private static readonly FieldCodec<DiaryTextItem> _repeated_textList_codec = FieldCodec.ForMessage(((uint)66), (MessageParser<DiaryTextItem>)(DiaryTextItem.Parser));

		private readonly RepeatedField<DiaryTextItem> textList_ = new RepeatedField<DiaryTextItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CDiaryMatch> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[63];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CDiaryMatch.Descriptor;

		[DebuggerNonUserCode]
		public int DiaryID
		{
			get
			{
				return diaryID_;
			}
			set
			{
				diaryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FightResult
		{
			get
			{
				return fightResult_;
			}
			set
			{
				fightResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EDiaryHPCompare OurHPCompare
		{
			get
			{
				return ourHPCompare_;
			}
			set
			{
				ourHPCompare_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OurHP
		{
			get
			{
				return ourHP_;
			}
			set
			{
				ourHP_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EDiaryHPCompare EnemyHPCompare
		{
			get
			{
				return enemyHPCompare_;
			}
			set
			{
				enemyHPCompare_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EnemyHP
		{
			get
			{
				return enemyHP_;
			}
			set
			{
				enemyHP_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<DiaryTextItem> TextList => textList_;

		[DebuggerNonUserCode]
		public CDiaryMatch()
		{
		}

		[DebuggerNonUserCode]
		public CDiaryMatch(CDiaryMatch other)
			: this()
		{
			diaryID_ = other.diaryID_;
			priority_ = other.priority_;
			fightResult_ = other.fightResult_;
			ourHPCompare_ = other.ourHPCompare_;
			ourHP_ = other.ourHP_;
			enemyHPCompare_ = other.enemyHPCompare_;
			enemyHP_ = other.enemyHP_;
			textList_ = ((RepeatedField<DiaryTextItem>)(other.textList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CDiaryMatch Clone()
		{
			return new CDiaryMatch(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CDiaryMatch)(this)).Equals((CDiaryMatch)(other as CDiaryMatch));
		}

		[DebuggerNonUserCode]
		public bool Equals(CDiaryMatch other)
		{
			int num = ((other != null) ? 9 : 10);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((((CDiaryMatch)(this)).FightResult != ((CDiaryMatch)(other)).FightResult) ? 7 : 6);
					break;
				case 11:
					return (byte)(0) != 0;
				case 19:
					num = ((!((RepeatedField<DiaryTextItem>)(textList_)).Equals((RepeatedField<DiaryTextItem>)(other.textList_))) ? 3 : 8);
					break;
				case 14:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 16:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 9:
					num = ((other != this) ? 5 : 14);
					break;
				case 2:
					num = ((((CDiaryMatch)(this)).OurHP == ((CDiaryMatch)(other)).OurHP) ? 18 : 12);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((CDiaryMatch)(this)).OurHPCompare != ((CDiaryMatch)(other)).OurHPCompare) ? 4 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((((CDiaryMatch)(this)).DiaryID != ((CDiaryMatch)(other)).DiaryID) ? 17 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 18:
					num = ((((CDiaryMatch)(this)).EnemyHPCompare != ((CDiaryMatch)(other)).EnemyHPCompare) ? 15 : 0);
					break;
				case 1:
					num = ((((CDiaryMatch)(this)).Priority != ((CDiaryMatch)(other)).Priority) ? 11 : 13);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((CDiaryMatch)(this)).EnemyHP == ((CDiaryMatch)(other)).EnemyHP) ? 19 : 16);
					break;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= ((CDiaryMatch)(this)).OurHPCompare.GetHashCode();
					goto IL_0296;
				case 11:
					num2 = ExprUtility.Xor((num2), (textList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 12:
					if (((CDiaryMatch)(this)).FightResult != 0)
					{
						num = 2;
						continue;
					}
					goto IL_022e;
				case 0:
					if (((CDiaryMatch)(this)).Priority != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00fb;
				case 1:
					if (((CDiaryMatch)(this)).OurHP != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0051;
				case 3:
					num2 = ExprUtility.Xor((num2), (((CDiaryMatch)(this)).DiaryID.GetHashCode()));
					goto IL_0223;
				case 8:
					num2 ^= ((CDiaryMatch)(this)).OurHP.GetHashCode();
					goto IL_0051;
				case 5:
					num2 ^= ((CDiaryMatch)(this)).Priority.GetHashCode();
					goto IL_00fb;
				case 2:
					num2 = ExprUtility.Xor((num2), (((CDiaryMatch)(this)).FightResult.GetHashCode()));
					goto IL_022e;
				default:
					num2 = 1;
					if (((CDiaryMatch)(this)).DiaryID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0223;
				case 15:
					if (((CDiaryMatch)(this)).EnemyHPCompare != EDiaryHPCompare.None)
					{
						num = 14;
						continue;
					}
					goto IL_00d0;
				case 7:
					if (((CDiaryMatch)(this)).OurHPCompare != EDiaryHPCompare.None)
					{
						num = 6;
						continue;
					}
					goto IL_0296;
				case 9:
					if (((CDiaryMatch)(this)).EnemyHP != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00db;
				case 14:
					num2 ^= ((CDiaryMatch)(this)).EnemyHPCompare.GetHashCode();
					goto IL_00d0;
				case 13:
					{
						num2 ^= ((CDiaryMatch)(this)).EnemyHP.GetHashCode();
						goto IL_00db;
					}
					IL_00db:
					num = 11;
					continue;
					IL_022e:
					num = 7;
					continue;
					IL_00d0:
					num = 9;
					continue;
					IL_0223:
					num = 0;
					continue;
					IL_0051:
					num = 15;
					continue;
					IL_0296:
					num = 1;
					continue;
					IL_00fb:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_1021_default;
			__obf_state_1021_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryMatch)(this)).OurHP));
				goto IL_0129;
			__obf_state_1021_4:
				if (((CDiaryMatch)(this)).EnemyHP != 0)
				{
					goto __obf_state_1021_14;
				}
				goto IL_00f8;
			__obf_state_1021_15:
				if (((CDiaryMatch)(this)).EnemyHPCompare != EDiaryHPCompare.None)
				{
					goto __obf_state_1021_11;
				}
				goto IL_01b4;
			__obf_state_1021_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryMatch)(this)).FightResult));
				goto IL_01a9;
			__obf_state_1021_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1021_3:
				((RepeatedField<DiaryTextItem>)(textList_)).WriteTo(ref output, (FieldCodec<DiaryTextItem>)(_repeated_textList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1021_9;
				}
				return;
			__obf_state_1021_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryMatch)(this)).EnemyHP));
				goto IL_00f8;
			__obf_state_1021_7:
				if (((CDiaryMatch)(this)).OurHPCompare != EDiaryHPCompare.None)
				{
					goto __obf_state_1021_2;
				}
				goto IL_017d;
			__obf_state_1021_5:
				if (((CDiaryMatch)(this)).OurHP != 0)
				{
					goto __obf_state_1021_12;
				}
				goto IL_0129;
			__obf_state_1021_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryMatch)(this)).Priority));
				goto IL_0172;
			__obf_state_1021_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CDiaryMatch)(this)).DiaryID));
				goto IL_0230;
			__obf_state_1021_default:
				if (((CDiaryMatch)(this)).DiaryID != 0)
				{
					goto __obf_state_1021_13;
				}
				goto IL_0230;
			__obf_state_1021_10:
				if (((CDiaryMatch)(this)).Priority != 0)
				{
					goto __obf_state_1021_6;
				}
				goto IL_0172;
			__obf_state_1021_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CDiaryMatch)(this)).OurHPCompare));
				goto IL_017d;
			__obf_state_1021_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CDiaryMatch)(this)).EnemyHPCompare));
				goto IL_01b4;
			__obf_state_1021_0:
				{
					if (((CDiaryMatch)(this)).FightResult != 0)
					{
						goto __obf_state_1021_8;
					}
					goto IL_01a9;
				}
			IL_01b4:
				goto __obf_state_1021_4;
			IL_0230:
				goto __obf_state_1021_10;
			IL_0172:
				goto __obf_state_1021_0;
			IL_0129:
				goto __obf_state_1021_15;
			IL_017d:
				goto __obf_state_1021_5;
			IL_00f8:
				goto __obf_state_1021_3;
			IL_01a9:
				goto __obf_state_1021_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CDiaryMatch)(this)).EnemyHP));
					goto IL_0302;
				case 0:
					if (((CDiaryMatch)(this)).OurHP != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00f5;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CDiaryMatch)(this)).EnemyHPCompare))))));
					goto IL_00ba;
				case 9:
					if (((CDiaryMatch)(this)).Priority != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0222;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CDiaryMatch)(this)).OurHP));
					goto IL_00f5;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					num2 += ((RepeatedField<DiaryTextItem>)(textList_)).CalculateSize((FieldCodec<DiaryTextItem>)(_repeated_textList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					if (((CDiaryMatch)(this)).EnemyHP != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0302;
				case 3:
					if (((CDiaryMatch)(this)).EnemyHPCompare != EDiaryHPCompare.None)
					{
						num = 6;
						continue;
					}
					goto IL_00ba;
				case 15:
					if (((CDiaryMatch)(this)).OurHPCompare != EDiaryHPCompare.None)
					{
						num = 11;
						continue;
					}
					goto IL_0100;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CDiaryMatch)(this)).DiaryID))));
					goto IL_00c5;
				case 14:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CDiaryMatch)(this)).FightResult))))));
					goto IL_00db;
				default:
					num2 = 0;
					if (((CDiaryMatch)(this)).DiaryID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00c5;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CDiaryMatch)(this)).Priority));
					goto IL_0222;
				case 8:
					if (((CDiaryMatch)(this)).FightResult != 0)
					{
						num = 14;
						continue;
					}
					goto IL_00db;
				case 11:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CDiaryMatch)(this)).OurHPCompare))));
						goto IL_0100;
					}
					IL_0222:
					num = 8;
					continue;
					IL_00db:
					num = 15;
					continue;
					IL_00c5:
					num = 9;
					continue;
					IL_00ba:
					num = 7;
					continue;
					IL_0100:
					num = 0;
					continue;
					IL_0302:
					num = 10;
					continue;
					IL_00f5:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CDiaryMatch other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1022_default;
			__obf_state_1022_7:
				if (((CDiaryMatch)(other)).OurHPCompare != EDiaryHPCompare.None)
				{
					goto __obf_state_1022_2;
				}
				goto IL_01f4;
			__obf_state_1022_11:
				((CDiaryMatch)(this)).DiaryID = (((CDiaryMatch)(other)).DiaryID);
				goto IL_0052;
			__obf_state_1022_4:
				((CDiaryMatch)(this)).EnemyHP = (((CDiaryMatch)(other)).EnemyHP);
				goto IL_01d4;
			__obf_state_1022_13:
				if (((CDiaryMatch)(other)).OurHP != 0)
				{
					goto __obf_state_1022_9;
				}
				goto IL_0152;
			__obf_state_1022_5:
				if (((CDiaryMatch)(other)).EnemyHP != 0)
				{
					goto __obf_state_1022_4;
				}
				goto IL_01d4;
			__obf_state_1022_6:
				((CDiaryMatch)(this)).Priority = (((CDiaryMatch)(other)).Priority);
				goto IL_01ff;
			__obf_state_1022_default:
				if (((CDiaryMatch)(other)).DiaryID != 0)
				{
					goto __obf_state_1022_11;
				}
				goto IL_0052;
			__obf_state_1022_10:
				if (((CDiaryMatch)(other)).EnemyHPCompare != EDiaryHPCompare.None)
				{
					goto __obf_state_1022_8;
				}
				goto IL_0097;
			__obf_state_1022_1:
				if (((CDiaryMatch)(other)).Priority != 0)
				{
					goto __obf_state_1022_6;
				}
				goto IL_01ff;
			__obf_state_1022_8:
				((CDiaryMatch)(this)).EnemyHPCompare = (Cfg.Cultivation.EDiaryHPCompare)((int)((CDiaryMatch)(other)).EnemyHPCompare);
				goto IL_0097;
			__obf_state_1022_9:
				((CDiaryMatch)(this)).OurHP = (((CDiaryMatch)(other)).OurHP);
				goto IL_0152;
			__obf_state_1022_2:
				((CDiaryMatch)(this)).OurHPCompare = (Cfg.Cultivation.EDiaryHPCompare)((int)((CDiaryMatch)(other)).OurHPCompare);
				goto IL_01f4;
			__obf_state_1022_12:
				if (((CDiaryMatch)(other)).FightResult != 0)
				{
					goto __obf_state_1022_3;
				}
				goto IL_006f;
			__obf_state_1022_3:
				((CDiaryMatch)(this)).FightResult = (((CDiaryMatch)(other)).FightResult);
				goto IL_006f;
			__obf_state_1022_0:
				{
					((RepeatedField<DiaryTextItem>)(textList_)).Add((IEnumerable<DiaryTextItem>)(other.textList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006f:
				goto __obf_state_1022_7;
			IL_01d4:
				goto __obf_state_1022_0;
			IL_0097:
				goto __obf_state_1022_5;
			IL_0052:
				goto __obf_state_1022_1;
			IL_01ff:
				goto __obf_state_1022_12;
			IL_01f4:
				goto __obf_state_1022_13;
			IL_0152:
				goto __obf_state_1022_10;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 16;
				while (true)
				{
					switch (num)
					{
					case 9:
						if (num2 != (uint)32)
						{
							goto IL_008a;
						}
						num = 1;
						continue;
					case 14:
						((CDiaryMatch)(this)).EnemyHP = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((RepeatedField<DiaryTextItem>)(textList_)).AddEntriesFrom(ref input, (FieldCodec<DiaryTextItem>)(_repeated_textList_codec));
						break;
					case 7:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 8;
							continue;
						}
						goto IL_008a;
					case 8:
						((CDiaryMatch)(this)).EnemyHPCompare = (Cfg.Cultivation.EDiaryHPCompare)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 19:
						if (num2 != (uint)16)
						{
							goto IL_008a;
						}
						num = 13;
						continue;
					case 3:
						num = ((num2 != (uint)8) ? 19 : 18);
						continue;
					case 1:
						((CDiaryMatch)(this)).OurHPCompare = (Cfg.Cultivation.EDiaryHPCompare)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 15 : 6);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						num = ((num2 == (uint)(40)) ? 12 : 7);
						continue;
					case 12:
						((CDiaryMatch)(this)).OurHP = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 == (uint)(24)) ? 17 : 9);
						continue;
					case 0:
						if (num2 != (uint)66)
						{
							goto IL_008a;
						}
						num = 11;
						continue;
					default:
						num = ((num2 > (uint)32) ? 4 : 10);
						continue;
					case 13:
						((CDiaryMatch)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((CDiaryMatch)(this)).DiaryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 15:
						num = ((num2 == (uint)56) ? 14 : 0);
						continue;
					case 17:
						((CDiaryMatch)(this)).FightResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						{
							num = ((num2 > (uint)16) ? 20 : 3);
							continue;
						}
						IL_008a:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
