namespace Cfg.Board
{
	public sealed class ChessNumGroup : IMessage<ChessNumGroup>, IMessage, IEquatable<ChessNumGroup>, IDeepCloneable<ChessNumGroup>, IBufferMessage
	{
		private static readonly MessageParser<ChessNumGroup> _parser = new MessageParser<ChessNumGroup>(() => new ChessNumGroup());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private EChessNumericType type_;

		public const int BaseValueFieldNumber = 2;

		private long baseValue_;

		public const int AddValueFieldNumber = 3;

		private long addValue_;

		[DebuggerNonUserCode]
		public static MessageParser<ChessNumGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.ChessNumGroup.Descriptor;

		[DebuggerNonUserCode]
		public EChessNumericType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long BaseValue
		{
			get
			{
				return baseValue_;
			}
			set
			{
				baseValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long AddValue
		{
			get
			{
				return addValue_;
			}
			set
			{
				addValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessNumGroup()
		{
		}

		[DebuggerNonUserCode]
		public ChessNumGroup(ChessNumGroup other)
			: this()
		{
			type_ = other.type_;
			baseValue_ = other.baseValue_;
			addValue_ = other.addValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessNumGroup Clone()
		{
			return new ChessNumGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.ChessNumGroup)(this)).Equals((Cfg.Board.ChessNumGroup)(other as ChessNumGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessNumGroup other)
		{
			int num = ((other != null) ? 3 : 6);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Board.ChessNumGroup)(this)).AddValue == ((Cfg.Board.ChessNumGroup)(other)).AddValue) ? 4 : 9);
					break;
				case 1:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Board.ChessNumGroup)(this)).Type != ((Cfg.Board.ChessNumGroup)(other)).Type) ? 7 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 5 : 0);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Board.ChessNumGroup)(this)).BaseValue == ((Cfg.Board.ChessNumGroup)(other)).BaseValue) ? 8 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= ((Cfg.Board.ChessNumGroup)(this)).AddValue.GetHashCode();
					goto IL_0115;
				case 2:
					if (((Cfg.Board.ChessNumGroup)(this)).AddValue != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_0115;
				case 6:
					if (((Cfg.Board.ChessNumGroup)(this)).BaseValue != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 3:
					num2 ^= ((Cfg.Board.ChessNumGroup)(this)).Type.GetHashCode();
					goto IL_0031;
				default:
					num2 = 1;
					if (((Cfg.Board.ChessNumGroup)(this)).Type != EChessNumericType.None)
					{
						num = 3;
						continue;
					}
					goto IL_0031;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.ChessNumGroup)(this)).BaseValue.GetHashCode()));
					goto IL_0039;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0115:
					num = 0;
					continue;
					IL_0031:
					num = 6;
					continue;
					IL_0039:
					num = 2;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (((Cfg.Board.ChessNumGroup)(this)).Type != EChessNumericType.None)
					{
						num = 3;
						continue;
					}
					goto IL_0046;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(25))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Board.ChessNumGroup)(this)).AddValue));
					break;
				case 2:
					if (((Cfg.Board.ChessNumGroup)(this)).AddValue != 0L)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 6:
					if (((Cfg.Board.ChessNumGroup)(this)).BaseValue != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_013f;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.ChessNumGroup)(this)).Type));
					goto IL_0046;
				case 4:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)17)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Board.ChessNumGroup)(this)).BaseValue));
						goto IL_013f;
					}
					IL_013f:
					num = 2;
					continue;
					IL_0046:
					num = 6;
					continue;
				}
				num = 5;
			}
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
					num2 += 9;
					goto IL_0115;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((Cfg.Board.ChessNumGroup)(this)).BaseValue != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0115;
				case 0:
					num2 = ExprUtility.Add((num2), (9));
					goto IL_0120;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Board.ChessNumGroup)(this)).Type != EChessNumericType.None)
					{
						num = 7;
						continue;
					}
					goto IL_010a;
				case 2:
					if (((Cfg.Board.ChessNumGroup)(this)).AddValue != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0120;
				case 7:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.ChessNumGroup)(this)).Type))));
						goto IL_010a;
					}
					IL_0115:
					num = 2;
					continue;
					IL_010a:
					num = 5;
					continue;
					IL_0120:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessNumGroup other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1401_default;
			__obf_state_1401_3:
				if (((Cfg.Board.ChessNumGroup)(other)).BaseValue != 0L)
				{
					goto __obf_state_1401_2;
				}
				goto IL_00b2;
			__obf_state_1401_2:
				((Cfg.Board.ChessNumGroup)(this)).BaseValue = (((Cfg.Board.ChessNumGroup)(other)).BaseValue);
				goto IL_00b2;
			__obf_state_1401_4:
				((Cfg.Board.ChessNumGroup)(this)).AddValue = (((Cfg.Board.ChessNumGroup)(other)).AddValue);
				goto IL_0058;
			__obf_state_1401_1:
				if (((Cfg.Board.ChessNumGroup)(other)).AddValue != 0L)
				{
					goto __obf_state_1401_4;
				}
				goto IL_0058;
			__obf_state_1401_default:
				if (((Cfg.Board.ChessNumGroup)(other)).Type != EChessNumericType.None)
				{
					goto __obf_state_1401_5;
				}
				goto IL_00d5;
			__obf_state_1401_5:
				((Cfg.Board.ChessNumGroup)(this)).Type = (Cfg.Board.EChessNumericType)((int)((Cfg.Board.ChessNumGroup)(other)).Type);
				goto IL_00d5;
			__obf_state_1401_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d5:
				goto __obf_state_1401_3;
			IL_00b2:
				goto __obf_state_1401_1;
			IL_0058:
				goto __obf_state_1401_6;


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
					case 5:
						((Cfg.Board.ChessNumGroup)(this)).Type = (Cfg.Board.EChessNumericType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					case 3:
						num = ((num2 == (uint)17) ? 2 : 1);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 2:
						((Cfg.Board.ChessNumGroup)(this)).BaseValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 1:
						num = ((num2 == (uint)ExprUtility.Xor((1470916642), (1470916667))) ? 6 : 7);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Board.ChessNumGroup)(this)).AddValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					}
					break;
				}
			}
		}
	}
}
