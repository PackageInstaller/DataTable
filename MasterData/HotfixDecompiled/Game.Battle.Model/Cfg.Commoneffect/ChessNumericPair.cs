namespace Cfg.Commoneffect
{
	public sealed class ChessNumericPair : IMessage<ChessNumericPair>, IMessage, IEquatable<ChessNumericPair>, IDeepCloneable<ChessNumericPair>, IBufferMessage
	{
		private static readonly MessageParser<ChessNumericPair> _parser = new MessageParser<ChessNumericPair>(() => new ChessNumericPair());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private global::Cfg.Board.EChessNumericType type_;

		public const int ValueFieldNumber = 2;

		private long value_;

		[DebuggerNonUserCode]
		public static MessageParser<ChessNumericPair> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ChessNumericPair.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Board.EChessNumericType Type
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
		public long Value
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
		public ChessNumericPair()
		{
		}

		[DebuggerNonUserCode]
		public ChessNumericPair(ChessNumericPair other)
			: this()
		{
			type_ = other.type_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessNumericPair Clone()
		{
			return new ChessNumericPair(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ChessNumericPair)(this)).Equals((Cfg.Commoneffect.ChessNumericPair)(other as ChessNumericPair));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessNumericPair other)
		{
			int num = ((other != null) ? 2 : 7);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.ChessNumericPair)(this)).Type != ((Cfg.Commoneffect.ChessNumericPair)(other)).Type) ? 3 : 1);
					break;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 1:
					num = ((((Cfg.Commoneffect.ChessNumericPair)(this)).Value != ((Cfg.Commoneffect.ChessNumericPair)(other)).Value) ? 6 : 4);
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
				case 3:
					num2 ^= ((Cfg.Commoneffect.ChessNumericPair)(this)).Type.GetHashCode();
					goto IL_0044;
				case 4:
					if (((Cfg.Commoneffect.ChessNumericPair)(this)).Value != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0086;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.ChessNumericPair)(this)).Type != global::Cfg.Board.EChessNumericType.None)
					{
						num = 3;
						continue;
					}
					goto IL_0044;
				case 1:
					num2 ^= ((Cfg.Commoneffect.ChessNumericPair)(this)).Value.GetHashCode();
					goto IL_0086;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0086:
					num = 0;
					continue;
					IL_0044:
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
						goto __obf_state_1079_default;
			__obf_state_1079_1:
				if (((Cfg.Commoneffect.ChessNumericPair)(this)).Value != 0L)
				{
					goto __obf_state_1079_2;
				}
				goto IL_00af;
			__obf_state_1079_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1079_default:
				if (((Cfg.Commoneffect.ChessNumericPair)(this)).Type != global::Cfg.Board.EChessNumericType.None)
				{
					goto __obf_state_1079_3;
				}
				goto IL_0075;
			__obf_state_1079_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)17)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Commoneffect.ChessNumericPair)(this)).Value));
				goto IL_00af;
			__obf_state_1079_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1079_0;
				}
				return;
			__obf_state_1079_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ChessNumericPair)(this)).Type));
					goto IL_0075;
				}
			IL_00af:
				goto __obf_state_1079_5;
			IL_0075:
				goto __obf_state_1079_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.ChessNumericPair)(this)).Type != global::Cfg.Board.EChessNumericType.None)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 = ExprUtility.Add((num2), (9));
					goto IL_0071;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((Cfg.Commoneffect.ChessNumericPair)(this)).Value != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0071;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ChessNumericPair)(this)).Type));
					goto IL_0026;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0026:
					num = 5;
					continue;
					IL_0071:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessNumericPair other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1080_default;
			__obf_state_1080_3:
				if (((Cfg.Commoneffect.ChessNumericPair)(other)).Value != 0L)
				{
					goto __obf_state_1080_4;
				}
				goto IL_0076;
			__obf_state_1080_2:
				((Cfg.Commoneffect.ChessNumericPair)(this)).Type = (Cfg.Board.EChessNumericType)((int)((Cfg.Commoneffect.ChessNumericPair)(other)).Type);
				goto IL_003f;
			__obf_state_1080_default:
				if (((Cfg.Commoneffect.ChessNumericPair)(other)).Type != global::Cfg.Board.EChessNumericType.None)
				{
					goto __obf_state_1080_2;
				}
				goto IL_003f;
			__obf_state_1080_4:
				((Cfg.Commoneffect.ChessNumericPair)(this)).Value = (((Cfg.Commoneffect.ChessNumericPair)(other)).Value);
				goto IL_0076;
			__obf_state_1080_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0076:
				goto __obf_state_1080_1;
			IL_003f:
				goto __obf_state_1080_3;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Commoneffect.ChessNumericPair)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 5);
						continue;
					case 5:
						((Cfg.Commoneffect.ChessNumericPair)(this)).Type = (Cfg.Board.EChessNumericType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						num = ((num2 == (uint)17) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
