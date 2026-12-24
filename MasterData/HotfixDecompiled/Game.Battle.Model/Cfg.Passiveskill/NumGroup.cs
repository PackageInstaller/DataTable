namespace Cfg.Passiveskill
{
	public sealed class NumGroup : IMessage<NumGroup>, IMessage, IEquatable<NumGroup>, IDeepCloneable<NumGroup>, IBufferMessage
	{
		private static readonly MessageParser<NumGroup> _parser = new MessageParser<NumGroup>(() => new NumGroup());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private global::Cfg.Board.EChessNumericType type_;

		public const int ValueFieldNumber = 2;

		private long value_;

		[DebuggerNonUserCode]
		public static MessageParser<NumGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.NumGroup.Descriptor;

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
		public NumGroup()
		{
		}

		[DebuggerNonUserCode]
		public NumGroup(NumGroup other)
			: this()
		{
			type_ = other.type_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public NumGroup Clone()
		{
			return new NumGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.NumGroup)(this)).Equals((Cfg.Passiveskill.NumGroup)(other as NumGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(NumGroup other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Passiveskill.NumGroup)(this)).Type != ((Cfg.Passiveskill.NumGroup)(other)).Type) ? 5 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 6 : 4);
					break;
				case 6:
					return (byte)(1) != 0;
				case 3:
					num = ((((Cfg.Passiveskill.NumGroup)(this)).Value == ((Cfg.Passiveskill.NumGroup)(other)).Value) ? 7 : 2);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Cfg.Passiveskill.NumGroup)(this)).Value != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_008d;
				default:
					num2 = 1;
					if (((Cfg.Passiveskill.NumGroup)(this)).Type != global::Cfg.Board.EChessNumericType.None)
					{
						num = 3;
						continue;
					}
					goto IL_0038;
				case 1:
					num2 ^= ((Cfg.Passiveskill.NumGroup)(this)).Value.GetHashCode();
					goto IL_008d;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Passiveskill.NumGroup)(this)).Type.GetHashCode();
					goto IL_0038;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_008d:
					num = 5;
					continue;
					IL_0038:
					num = 0;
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
						goto __obf_state_634_default;
			__obf_state_634_default:
				if (((Cfg.Passiveskill.NumGroup)(this)).Type != global::Cfg.Board.EChessNumericType.None)
				{
					goto __obf_state_634_3;
				}
				goto IL_0045;
			__obf_state_634_0:
				if (_unknownFields != null)
				{
					goto __obf_state_634_2;
				}
				return;
			__obf_state_634_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)17)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Passiveskill.NumGroup)(this)).Value));
				goto IL_0094;
			__obf_state_634_4:
				if (((Cfg.Passiveskill.NumGroup)(this)).Value != 0L)
				{
					goto __obf_state_634_1;
				}
				goto IL_0094;
			__obf_state_634_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.NumGroup)(this)).Type));
				goto IL_0045;
			__obf_state_634_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0094:
				goto __obf_state_634_0;
			IL_0045:
				goto __obf_state_634_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Passiveskill.NumGroup)(this)).Value != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_004d;
				default:
					num2 = 0;
					if (((Cfg.Passiveskill.NumGroup)(this)).Type != global::Cfg.Board.EChessNumericType.None)
					{
						num = 3;
						continue;
					}
					goto IL_0036;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.NumGroup)(this)).Type))));
					goto IL_0036;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						num2 += 9;
						goto IL_004d;
					}
					IL_004d:
					num = 0;
					continue;
					IL_0036:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(NumGroup other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_635_default;
			__obf_state_635_default:
				if (((Cfg.Passiveskill.NumGroup)(other)).Type != global::Cfg.Board.EChessNumericType.None)
				{
					goto __obf_state_635_0;
				}
				goto IL_0039;
			__obf_state_635_1:
				if (((Cfg.Passiveskill.NumGroup)(other)).Value != 0L)
				{
					goto __obf_state_635_4;
				}
				goto IL_0050;
			__obf_state_635_4:
				((Cfg.Passiveskill.NumGroup)(this)).Value = (((Cfg.Passiveskill.NumGroup)(other)).Value);
				goto IL_0050;
			__obf_state_635_0:
				((Cfg.Passiveskill.NumGroup)(this)).Type = (Cfg.Board.EChessNumericType)((int)((Cfg.Passiveskill.NumGroup)(other)).Type);
				goto IL_0039;
			__obf_state_635_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_635_1;
			IL_0050:
				goto __obf_state_635_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Passiveskill.NumGroup)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 1:
						num = ((num2 != (uint)17) ? 0 : 4);
						continue;
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 3:
						((Cfg.Passiveskill.NumGroup)(this)).Type = (Cfg.Board.EChessNumericType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
