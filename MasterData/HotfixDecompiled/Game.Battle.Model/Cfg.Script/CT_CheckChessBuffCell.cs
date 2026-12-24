namespace Cfg.Script
{
	public sealed class CT_CheckChessBuffCell : IMessage<CT_CheckChessBuffCell>, IMessage, IEquatable<CT_CheckChessBuffCell>, IDeepCloneable<CT_CheckChessBuffCell>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckChessBuffCell> _parser = new MessageParser<CT_CheckChessBuffCell>(() => new CT_CheckChessBuffCell());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int BuffTypeFieldNumber = 2;

		private global::Cfg.Board.ECellBuff buffType_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckChessBuffCell> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[57];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckChessBuffCell.Descriptor;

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
		public CT_CheckChessBuffCell()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckChessBuffCell(CT_CheckChessBuffCell other)
			: this()
		{
			invert_ = other.invert_;
			buffType_ = other.buffType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckChessBuffCell Clone()
		{
			return new CT_CheckChessBuffCell(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckChessBuffCell)(this)).Equals((Cfg.Script.CT_CheckChessBuffCell)(other as CT_CheckChessBuffCell));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckChessBuffCell other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Script.CT_CheckChessBuffCell)(this)).BuffType != ((Cfg.Script.CT_CheckChessBuffCell)(other)).BuffType) ? 6 : 1);
					break;
				case 4:
					num = ((((Cfg.Script.CT_CheckChessBuffCell)(this)).Invert == ((Cfg.Script.CT_CheckChessBuffCell)(other)).Invert) ? 5 : 7);
					break;
				case 0:
					num = ((other == this) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckChessBuffCell)(this)).Invert.GetHashCode();
					goto IL_008c;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckChessBuffCell)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_008c;
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckChessBuffCell)(this)).BuffType.GetHashCode();
					goto IL_0097;
				case 0:
					if (((Cfg.Script.CT_CheckChessBuffCell)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 5;
						continue;
					}
					goto IL_0097;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_008c:
					num = 0;
					continue;
					IL_0097:
					num = 4;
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
						goto __obf_state_561_default;
			__obf_state_561_2:
				if (((Cfg.Script.CT_CheckChessBuffCell)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_561_1;
				}
				goto IL_003d;
			__obf_state_561_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_561_default:
				if (((Cfg.Script.CT_CheckChessBuffCell)(this)).Invert)
				{
					goto __obf_state_561_4;
				}
				goto IL_0070;
			__obf_state_561_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckChessBuffCell)(this)).BuffType));
				goto IL_003d;
			__obf_state_561_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckChessBuffCell)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0070;
			__obf_state_561_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_561_5;
					}
					return;
				}
			IL_003d:
				goto __obf_state_561_0;
			IL_0070:
				goto __obf_state_561_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += 2;
					goto IL_009a;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckChessBuffCell)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_009a;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckChessBuffCell)(this)).BuffType));
					goto IL_0046;
				case 1:
					{
						if (((Cfg.Script.CT_CheckChessBuffCell)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
						{
							num = 5;
							continue;
						}
						goto IL_0046;
					}
					IL_0046:
					num = 2;
					continue;
					IL_009a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckChessBuffCell other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_562_default;
			__obf_state_562_3:
				if (((Cfg.Script.CT_CheckChessBuffCell)(other)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_562_4;
				}
				goto IL_003e;
			__obf_state_562_1:
				((Cfg.Script.CT_CheckChessBuffCell)(this)).Invert = ((((Cfg.Script.CT_CheckChessBuffCell)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_004e;
			__obf_state_562_4:
				((Cfg.Script.CT_CheckChessBuffCell)(this)).BuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Script.CT_CheckChessBuffCell)(other)).BuffType);
				goto IL_003e;
			__obf_state_562_default:
				if (((Cfg.Script.CT_CheckChessBuffCell)(other)).Invert)
				{
					goto __obf_state_562_1;
				}
				goto IL_004e;
			__obf_state_562_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003e:
				goto __obf_state_562_0;
			IL_004e:
				goto __obf_state_562_3;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 4:
						((Cfg.Script.CT_CheckChessBuffCell)(this)).BuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						num = ((num2 == (uint)16) ? 4 : 5);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Script.CT_CheckChessBuffCell)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}
