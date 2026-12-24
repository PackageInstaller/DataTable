namespace Cfg.Script
{
	public sealed class AT_ChangeChessNumMultiple : IMessage<AT_ChangeChessNumMultiple>, IMessage, IEquatable<AT_ChangeChessNumMultiple>, IDeepCloneable<AT_ChangeChessNumMultiple>, IBufferMessage
	{
		private static readonly MessageParser<AT_ChangeChessNumMultiple> _parser = new MessageParser<AT_ChangeChessNumMultiple>(() => new AT_ChangeChessNumMultiple());

		private UnknownFieldSet _unknownFields;

		public const int ValueFieldNumber = 1;

		private long value_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_ChangeChessNumMultiple> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_ChangeChessNumMultiple.Descriptor;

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
		public AT_ChangeChessNumMultiple()
		{
		}

		[DebuggerNonUserCode]
		public AT_ChangeChessNumMultiple(AT_ChangeChessNumMultiple other)
			: this()
		{
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_ChangeChessNumMultiple Clone()
		{
			return new AT_ChangeChessNumMultiple(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_ChangeChessNumMultiple)(this)).Equals((Cfg.Script.AT_ChangeChessNumMultiple)(other as AT_ChangeChessNumMultiple));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_ChangeChessNumMultiple other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Script.AT_ChangeChessNumMultiple)(this)).Value != ((Cfg.Script.AT_ChangeChessNumMultiple)(other)).Value) ? 1 : 4);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.AT_ChangeChessNumMultiple)(this)).Value.GetHashCode()));
					goto IL_0090;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.AT_ChangeChessNumMultiple)(this)).Value != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0090;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0090:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (((Cfg.Script.AT_ChangeChessNumMultiple)(this)).Value != 0L)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)9)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Script.AT_ChangeChessNumMultiple)(this)).Value));
					break;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (9));
					goto IL_0083;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Script.AT_ChangeChessNumMultiple)(this)).Value != 0L)
						{
							num = 3;
							continue;
						}
						goto IL_0083;
					}
					IL_0083:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_ChangeChessNumMultiple other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_454_default;
			__obf_state_454_default:
				if (((Cfg.Script.AT_ChangeChessNumMultiple)(other)).Value != 0L)
				{
					goto __obf_state_454_1;
				}
				goto IL_0030;
			__obf_state_454_1:
				((Cfg.Script.AT_ChangeChessNumMultiple)(this)).Value = (((Cfg.Script.AT_ChangeChessNumMultiple)(other)).Value);
				goto IL_0030;
			__obf_state_454_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0030:
				goto __obf_state_454_0;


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
					default:
						num = ((num2 != (uint)9) ? 1 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((Cfg.Script.AT_ChangeChessNumMultiple)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					}
					break;
				}
			}
		}
	}
}
