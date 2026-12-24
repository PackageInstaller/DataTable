namespace Cfg.Script
{
	public sealed class CT_CheckCharacterRangeChessCnt : IMessage<CT_CheckCharacterRangeChessCnt>, IMessage, IEquatable<CT_CheckCharacterRangeChessCnt>, IDeepCloneable<CT_CheckCharacterRangeChessCnt>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckCharacterRangeChessCnt> _parser = new MessageParser<CT_CheckCharacterRangeChessCnt>(() => new CT_CheckCharacterRangeChessCnt());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int IpidFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipid_;

		public const int CheckRangeFieldNumber = 3;

		private EChessCheckRange checkRange_;

		public const int BuffTypeFieldNumber = 4;

		private global::Cfg.Board.ECellBuff buffType_;

		public const int LevelMinFieldNumber = 5;

		private int levelMin_;

		public const int LevelMaxFieldNumber = 6;

		private int levelMax_;

		public const int CmpTypeFieldNumber = 7;

		private ENumericCmpType cmpType_;

		public const int TargetTagsFieldNumber = 8;

		private static readonly FieldCodec<global::Cfg.Board.EChessTag> _repeated_targetTags_codec = FieldCodec.ForEnum(((uint)64), (Func<Cfg.Board.EChessTag, int>)((Func<global::Cfg.Board.EChessTag, int>)((global::Cfg.Board.EChessTag x) => (int)x)), (Func<int, Cfg.Board.EChessTag>)((Func<int, global::Cfg.Board.EChessTag>)((int x) => (global::Cfg.Board.EChessTag)x)));

		private readonly RepeatedField<global::Cfg.Board.EChessTag> targetTags_ = new RepeatedField<global::Cfg.Board.EChessTag>();

		public const int ValueFieldNumber = 9;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckCharacterRangeChessCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[0x7D30D9B4 ^ 2100353423];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckCharacterRangeChessCnt.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum Ipid
		{
			get
			{
				return ipid_;
			}
			set
			{
				ipid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EChessCheckRange CheckRange
		{
			get
			{
				return checkRange_;
			}
			set
			{
				checkRange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Board.ECellBuff BuffType
		{
			get
			{
				return buffType_;
			}
			set
			{
				buffType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LevelMin
		{
			get
			{
				return levelMin_;
			}
			set
			{
				levelMin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LevelMax
		{
			get
			{
				return levelMax_;
			}
			set
			{
				levelMax_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ENumericCmpType CmpType
		{
			get
			{
				return cmpType_;
			}
			set
			{
				cmpType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Board.EChessTag> TargetTags => targetTags_;

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterRangeChessCnt()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterRangeChessCnt(CT_CheckCharacterRangeChessCnt other)
			: this()
		{
			invert_ = other.invert_;
			ipid_ = other.ipid_;
			checkRange_ = other.checkRange_;
			buffType_ = other.buffType_;
			levelMin_ = other.levelMin_;
			levelMax_ = other.levelMax_;
			cmpType_ = other.cmpType_;
			targetTags_ = ((RepeatedField<Cfg.Board.EChessTag>)(other.targetTags_)).Clone();
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterRangeChessCnt Clone()
		{
			return new CT_CheckCharacterRangeChessCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Equals((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other as CT_CheckCharacterRangeChessCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckCharacterRangeChessCnt other)
		{
			int num = ((other == null) ? 15 : 7);
			while (true)
			{
				switch (num)
				{
				case 18:
					num = ((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CmpType == ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).CmpType) ? 17 : 14);
					break;
				case 11:
					return (byte)(0) != 0;
				case 12:
					num = ((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMin == ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).LevelMin) ? 9 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 13 : 1);
					break;
				case 4:
					num = ((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Value == ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).Value) ? 21 : 0);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = ((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).BuffType == ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).BuffType) ? 12 : 19);
					break;
				case 0:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Invert != ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).Invert) ? 11 : 5);
					break;
				case 14:
					return (byte)(0) != 0;
				case 17:
					num = (((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).Equals((RepeatedField<Cfg.Board.EChessTag>)(other.targetTags_)) ? 4 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CheckRange != ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).CheckRange) ? 8 : 16);
					break;
				case 9:
					num = ((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMax != ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).LevelMax) ? 20 : 18);
					break;
				case 5:
					num = ((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Ipid != ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).Ipid) ? 10 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 20:
					return (byte)(0) != 0;
				case 21:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).BuffType.GetHashCode()));
					goto IL_01b3;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMin.GetHashCode()));
					goto IL_02ac;
				case 3:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 10;
						continue;
					}
					goto IL_01b3;
				case 11:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMin != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02ac;
				case 7:
					num2 = ExprUtility.Xor((num2), (targetTags_.GetHashCode()));
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Value != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01e7;
				case 4:
					num2 ^= ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Invert.GetHashCode();
					goto IL_01a7;
				case 8:
					num2 ^= ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CheckRange.GetHashCode();
					goto IL_0294;
				case 16:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 15:
					num2 ^= ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Ipid.GetHashCode();
					goto IL_010d;
				case 12:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CmpType.GetHashCode()));
					goto IL_0206;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 17:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 15;
						continue;
					}
					goto IL_010d;
				case 13:
					num2 ^= ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Value.GetHashCode();
					goto IL_01e7;
				case 6:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 12;
						continue;
					}
					goto IL_0206;
				case 1:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMax != 0)
					{
						num = 14;
						continue;
					}
					goto IL_022a;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Invert)
					{
						num = 4;
						continue;
					}
					goto IL_01a7;
				case 2:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 8;
						continue;
					}
					goto IL_0294;
				case 14:
					{
						num2 ^= ((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMax.GetHashCode();
						goto IL_022a;
					}
					IL_01e7:
					num = 16;
					continue;
					IL_022a:
					num = 6;
					continue;
					IL_01b3:
					num = 11;
					continue;
					IL_0206:
					num = 7;
					continue;
					IL_010d:
					num = 2;
					continue;
					IL_0294:
					num = 3;
					continue;
					IL_01a7:
					num = 17;
					continue;
					IL_02ac:
					num = 1;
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
						goto __obf_state_565_default;
			__obf_state_565_16:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_565_15;
				}
				goto IL_0298;
			__obf_state_565_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_565_17:
				if (_unknownFields != null)
				{
					goto __obf_state_565_1;
				}
				return;
			__obf_state_565_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Value));
				goto IL_00d7;
			__obf_state_565_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMax));
				goto IL_00ed;
			__obf_state_565_9:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_565_4;
				}
				goto IL_0224;
			__obf_state_565_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMin));
				goto IL_022f;
			__obf_state_565_12:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_565_7;
				}
				goto IL_0219;
			__obf_state_565_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).BuffType));
				goto IL_0224;
			__obf_state_565_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0061;
			__obf_state_565_3:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMax != 0)
				{
					goto __obf_state_565_14;
				}
				goto IL_00ed;
			__obf_state_565_default:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Invert)
				{
					goto __obf_state_565_0;
				}
				goto IL_0061;
			__obf_state_565_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Ipid));
				goto IL_0298;
			__obf_state_565_11:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_565_5;
				}
				goto IL_01a6;
			__obf_state_565_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CmpType));
				goto IL_01a6;
			__obf_state_565_13:
				((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).WriteTo(ref output, (FieldCodec<Cfg.Board.EChessTag>)(_repeated_targetTags_codec));
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Value != 0)
				{
					goto __obf_state_565_8;
				}
				goto IL_00d7;
			__obf_state_565_6:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMin != 0)
				{
					goto __obf_state_565_10;
				}
				goto IL_022f;
			__obf_state_565_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CheckRange));
					goto IL_0219;
				}
			IL_00ed:
				goto __obf_state_565_11;
			IL_00d7:
				goto __obf_state_565_17;
			IL_01a6:
				goto __obf_state_565_13;
			IL_0298:
				goto __obf_state_565_12;
			IL_0061:
				goto __obf_state_565_16;
			IL_0219:
				goto __obf_state_565_9;
			IL_022f:
				goto __obf_state_565_3;
			IL_0224:
				goto __obf_state_565_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMin != 0)
					{
						num = 16;
						continue;
					}
					goto IL_02d9;
				case 6:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 13;
						continue;
					}
					goto IL_00e3;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CheckRange))));
					goto IL_01db;
				case 8:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 10;
						continue;
					}
					goto IL_0233;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Ipid));
					goto IL_01d0;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Invert)
					{
						num = 7;
						continue;
					}
					goto IL_00d8;
				case 17:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 12;
						continue;
					}
					goto IL_01d0;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMax));
					goto IL_02a8;
				case 4:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMax != 0)
					{
						num = 1;
						continue;
					}
					goto IL_02a8;
				case 11:
					num2 += ((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).CalculateSize((FieldCodec<Cfg.Board.EChessTag>)(_repeated_targetTags_codec));
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Value != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02b3;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CmpType))));
					goto IL_00e3;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Value))))));
					goto IL_02b3;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 9:
					if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 2;
						continue;
					}
					goto IL_01db;
				case 7:
					num2 += 2;
					goto IL_00d8;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).BuffType))));
					goto IL_0233;
				case 16:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMin));
						goto IL_02d9;
					}
					IL_0233:
					num = 3;
					continue;
					IL_01db:
					num = 8;
					continue;
					IL_02b3:
					num = 0;
					continue;
					IL_02a8:
					num = 6;
					continue;
					IL_02d9:
					num = 4;
					continue;
					IL_00e3:
					num = 11;
					continue;
					IL_00d8:
					num = 17;
					continue;
					IL_01d0:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckCharacterRangeChessCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_566_default;
			__obf_state_566_15:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_566_5;
				}
				goto IL_0189;
			__obf_state_566_1:
				((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).Ipid);
				goto IL_0146;
			__obf_state_566_5:
				((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).CmpType);
				goto IL_0189;
			__obf_state_566_0:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_566_3;
				}
				goto IL_008a;
			__obf_state_566_12:
				((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Invert = ((((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0244;
			__obf_state_566_3:
				((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).BuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).BuffType);
				goto IL_008a;
			__obf_state_566_14:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_566_11;
				}
				goto IL_00cd;
			__obf_state_566_11:
				((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CheckRange = (Cfg.Script.EChessCheckRange)((int)((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).CheckRange);
				goto IL_00cd;
			__obf_state_566_8:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).LevelMax != 0)
				{
					goto __obf_state_566_13;
				}
				goto IL_013b;
			__obf_state_566_7:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_566_1;
				}
				goto IL_0146;
			__obf_state_566_6:
				((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMin = (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).LevelMin);
				goto IL_011a;
			__obf_state_566_2:
				((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Value = (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).Value);
				goto IL_0130;
			__obf_state_566_default:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).Invert)
				{
					goto __obf_state_566_12;
				}
				goto IL_0244;
			__obf_state_566_13:
				((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMax = (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).LevelMax);
				goto IL_013b;
			__obf_state_566_10:
				((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).Add((IEnumerable<Cfg.Board.EChessTag>)(other.targetTags_));
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).Value != 0)
				{
					goto __obf_state_566_2;
				}
				goto IL_0130;
			__obf_state_566_16:
				if (((Cfg.Script.CT_CheckCharacterRangeChessCnt)(other)).LevelMin != 0)
				{
					goto __obf_state_566_6;
				}
				goto IL_011a;
			__obf_state_566_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0189:
				goto __obf_state_566_10;
			IL_008a:
				goto __obf_state_566_16;
			IL_0130:
				goto __obf_state_566_4;
			IL_011a:
				goto __obf_state_566_8;
			IL_0146:
				goto __obf_state_566_14;
			IL_013b:
				goto __obf_state_566_15;
			IL_00cd:
				goto __obf_state_566_0;
			IL_0244:
				goto __obf_state_566_7;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 11:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 4 : 20);
						continue;
					default:
						num = ((num2 <= (uint)(40)) ? 9 : 8);
						continue;
					case 5:
						((RepeatedField<Cfg.Board.EChessTag>)(targetTags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.EChessTag>)(_repeated_targetTags_codec));
						break;
					case 21:
						((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).BuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						if (num2 != (uint)56)
						{
							goto IL_02b7;
						}
						num = 0;
						continue;
					case 15:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 13 : 22);
						continue;
					case 18:
						((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 16:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						num = ((num2 <= (uint)56) ? 11 : 19);
						continue;
					case 10:
						num = ((num2 == (uint)8) ? 17 : 14);
						continue;
					case 14:
						if (num2 != (uint)16)
						{
							goto IL_02b7;
						}
						num = 2;
						continue;
					case 20:
						((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMax = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 == (uint)72)
						{
							num = 18;
							continue;
						}
						goto IL_02b7;
					case 7:
						if (num2 != (uint)(40))
						{
							goto IL_02b7;
						}
						num = 23;
						continue;
					case 13:
						num = ((num2 == (uint)32) ? 21 : 7);
						continue;
					case 19:
						if (num2 != (uint)64)
						{
							num = 12;
							continue;
						}
						goto IL_0089;
					case 0:
						((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						if (num2 != (uint)66)
						{
							num = 1;
							continue;
						}
						goto IL_0089;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 9:
						num = ((num2 <= (uint)16) ? 10 : 15);
						continue;
					case 22:
						((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).CheckRange = (Cfg.Script.EChessCheckRange)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 23:
						{
							((Cfg.Script.CT_CheckCharacterRangeChessCnt)(this)).LevelMin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0089:
						num = 5;
						continue;
						IL_02b7:
						num = 16;
						continue;
					}
					break;
				}
			}
		}
	}
}
