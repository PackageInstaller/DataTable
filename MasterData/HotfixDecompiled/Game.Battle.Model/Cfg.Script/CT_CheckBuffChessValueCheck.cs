namespace Cfg.Script
{
	public sealed class CT_CheckBuffChessValueCheck : IMessage<CT_CheckBuffChessValueCheck>, IMessage, IEquatable<CT_CheckBuffChessValueCheck>, IDeepCloneable<CT_CheckBuffChessValueCheck>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckBuffChessValueCheck> _parser = new MessageParser<CT_CheckBuffChessValueCheck>(() => new CT_CheckBuffChessValueCheck());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int BuffTypeFieldNumber = 2;

		private global::Cfg.Board.ECellBuff buffType_;

		public const int CheckRangeFieldNumber = 3;

		private EBoardArea checkRange_;

		public const int CheckTypeFieldNumber = 4;

		private EChessCheckType checkType_;

		public const int CmpTypeFieldNumber = 5;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 6;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckBuffChessValueCheck> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[56];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckBuffChessValueCheck.Descriptor;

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
		public EBoardArea CheckRange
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
		public EChessCheckType CheckType
		{
			get
			{
				return checkType_;
			}
			set
			{
				checkType_ = value;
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
		public CT_CheckBuffChessValueCheck()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckBuffChessValueCheck(CT_CheckBuffChessValueCheck other)
			: this()
		{
			invert_ = other.invert_;
			buffType_ = other.buffType_;
			checkRange_ = other.checkRange_;
			checkType_ = other.checkType_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckBuffChessValueCheck Clone()
		{
			return new CT_CheckBuffChessValueCheck(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Equals((Cfg.Script.CT_CheckBuffChessValueCheck)(other as CT_CheckBuffChessValueCheck));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckBuffChessValueCheck other)
		{
			int num = ((other != null) ? 3 : 8);
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Value != ((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).Value) ? 0 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CmpType == ((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).CmpType) ? 14 : 2);
					break;
				case 10:
					num = ((((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckRange == ((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).CheckRange) ? 12 : 4);
					break;
				case 15:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 12:
					num = ((((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckType != ((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).CheckType) ? 5 : 6);
					break;
				case 0:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Invert == ((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).Invert) ? 13 : 9);
					break;
				case 3:
					num = ((other != this) ? 11 : 15);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).BuffType == ((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).BuffType) ? 10 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CmpType.GetHashCode()));
					goto IL_0209;
				case 9:
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckRange != EBoardArea.AllBoard)
					{
						num = 10;
						continue;
					}
					goto IL_00eb;
				case 10:
					num2 ^= ((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckRange.GetHashCode();
					goto IL_00eb;
				case 13:
					num2 ^= ((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).BuffType.GetHashCode();
					goto IL_00f7;
				case 8:
					num2 ^= ((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Invert.GetHashCode();
					goto IL_0054;
				case 1:
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 13;
						continue;
					}
					goto IL_00f7;
				case 12:
					num2 ^= ((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Value.GetHashCode();
					goto IL_004b;
				case 7:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Invert)
					{
						num = 8;
						continue;
					}
					goto IL_0054;
				case 6:
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 3;
						continue;
					}
					goto IL_0209;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Value != 0)
					{
						num = 12;
						continue;
					}
					goto IL_004b;
				case 0:
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckType != EChessCheckType.TotalStar)
					{
						num = 11;
						continue;
					}
					goto IL_0221;
				case 11:
					{
						num2 ^= ((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckType.GetHashCode();
						goto IL_0221;
					}
					IL_00f7:
					num = 9;
					continue;
					IL_0221:
					num = 6;
					continue;
					IL_0209:
					num = 2;
					continue;
					IL_00eb:
					num = 0;
					continue;
					IL_004b:
					num = 7;
					continue;
					IL_0054:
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
						goto __obf_state_559_default;
			__obf_state_559_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01ca;
			__obf_state_559_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Value));
				goto IL_009a;
			__obf_state_559_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_559_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckType));
				goto IL_00de;
			__obf_state_559_12:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_559_6;
				}
				goto IL_018a;
			__obf_state_559_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckRange));
				goto IL_00a5;
			__obf_state_559_8:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_559_11;
				}
				goto IL_0258;
			__obf_state_559_2:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckRange != EBoardArea.AllBoard)
				{
					goto __obf_state_559_4;
				}
				goto IL_00a5;
			__obf_state_559_5:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Value != 0)
				{
					goto __obf_state_559_13;
				}
				goto IL_009a;
			__obf_state_559_default:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Invert)
				{
					goto __obf_state_559_0;
				}
				goto IL_01ca;
			__obf_state_559_9:
				if (_unknownFields != null)
				{
					goto __obf_state_559_10;
				}
				return;
			__obf_state_559_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).BuffType));
				goto IL_0258;
			__obf_state_559_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CmpType));
				goto IL_018a;
			__obf_state_559_1:
				{
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckType != EChessCheckType.TotalStar)
					{
						goto __obf_state_559_7;
					}
					goto IL_00de;
				}
			IL_00de:
				goto __obf_state_559_12;
			IL_009a:
				goto __obf_state_559_9;
			IL_0258:
				goto __obf_state_559_2;
			IL_00a5:
				goto __obf_state_559_1;
			IL_01ca:
				goto __obf_state_559_8;
			IL_018a:
				goto __obf_state_559_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 13;
						continue;
					}
					goto IL_01f8;
				case 12:
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckRange != EBoardArea.AllBoard)
					{
						num = 5;
						continue;
					}
					goto IL_006e;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckType));
					goto IL_0051;
				case 0:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0218;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).BuffType));
					goto IL_025d;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_0218;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Value))));
					goto IL_0223;
				case 10:
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Value != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0223;
				case 6:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckRange));
					goto IL_006e;
				case 9:
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 7;
						continue;
					}
					goto IL_025d;
				case 3:
					if (((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckType != EChessCheckType.TotalStar)
					{
						num = 8;
						continue;
					}
					goto IL_0051;
				case 13:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CmpType));
						goto IL_01f8;
					}
					IL_0051:
					num = 1;
					continue;
					IL_01f8:
					num = 10;
					continue;
					IL_006e:
					num = 3;
					continue;
					IL_0223:
					num = 6;
					continue;
					IL_025d:
					num = 12;
					continue;
					IL_0218:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckBuffChessValueCheck other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_560_default;
			__obf_state_560_12:
				((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Value = (((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).Value);
				goto IL_00f4;
			__obf_state_560_2:
				((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).BuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).BuffType);
				goto IL_00de;
			__obf_state_560_4:
				((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckType = (Cfg.Script.EChessCheckType)((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).CheckType);
				goto IL_00d2;
			__obf_state_560_11:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).CheckType != EChessCheckType.TotalStar)
				{
					goto __obf_state_560_4;
				}
				goto IL_00d2;
			__obf_state_560_5:
				((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).CmpType);
				goto IL_004a;
			__obf_state_560_0:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_560_2;
				}
				goto IL_00de;
			__obf_state_560_6:
				((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckRange = (Cfg.Script.EBoardArea)((int)((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).CheckRange);
				goto IL_006d;
			__obf_state_560_default:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).Invert)
				{
					goto __obf_state_560_7;
				}
				goto IL_014e;
			__obf_state_560_1:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).CheckRange != EBoardArea.AllBoard)
				{
					goto __obf_state_560_6;
				}
				goto IL_006d;
			__obf_state_560_7:
				((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Invert = ((((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_014e;
			__obf_state_560_10:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).Value != 0)
				{
					goto __obf_state_560_12;
				}
				goto IL_00f4;
			__obf_state_560_3:
				if (((Cfg.Script.CT_CheckBuffChessValueCheck)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_560_5;
				}
				goto IL_004a;
			__obf_state_560_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d2:
				goto __obf_state_560_3;
			IL_00de:
				goto __obf_state_560_1;
			IL_014e:
				goto __obf_state_560_0;
			IL_006d:
				goto __obf_state_560_11;
			IL_004a:
				goto __obf_state_560_10;
			IL_00f4:
				goto __obf_state_560_8;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 7:
						num = ((num2 == (uint)32) ? 6 : 12);
						continue;
					case 14:
						((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 8:
						((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)(24))
						{
							goto IL_0111;
						}
						num = 5;
						continue;
					case 13:
						num = ((num2 != (uint)16) ? 2 : 1);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckType = (Cfg.Script.EChessCheckType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 7 : 4);
						continue;
					case 10:
						((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).CheckRange = (Cfg.Script.EBoardArea)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						((Cfg.Script.CT_CheckBuffChessValueCheck)(this)).BuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						num = ((num2 == (uint)(40)) ? 10 : 11);
						continue;
					case 11:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0111;
						}
						num = 8;
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 4:
						{
							num = ((num2 == (uint)8) ? 14 : 13);
							continue;
						}
						IL_0111:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
