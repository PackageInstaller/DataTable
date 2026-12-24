namespace Cfg.Commoncondition
{
	public sealed class ChessCardActivation : IMessage<ChessCardActivation>, IMessage, IEquatable<ChessCardActivation>, IDeepCloneable<ChessCardActivation>, IBufferMessage
	{
		private static readonly MessageParser<ChessCardActivation> _parser = new MessageParser<ChessCardActivation>(() => new ChessCardActivation());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<ChessCardActivation> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.ChessCardActivation.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessCardActivation()
		{
		}

		[DebuggerNonUserCode]
		public ChessCardActivation(ChessCardActivation other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChessCardActivation Clone()
		{
			return new ChessCardActivation(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.ChessCardActivation)(this)).Equals((Cfg.Commoncondition.ChessCardActivation)(other as ChessCardActivation));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChessCardActivation other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = ((((Cfg.Commoncondition.ChessCardActivation)(this)).Num != ((Cfg.Commoncondition.ChessCardActivation)(other)).Num) ? 3 : 0);
					break;
				case 4:
					num = ((other == this) ? 1 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.ChessCardActivation)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0082;
				case 0:
					num2 ^= ((Cfg.Commoncondition.ChessCardActivation)(this)).Num.GetHashCode();
					goto IL_0082;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0082:
					num = 3;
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
						goto __obf_state_1197_default;
			__obf_state_1197_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ChessCardActivation)(this)).Num));
				goto IL_0065;
			__obf_state_1197_default:
				if (((Cfg.Commoncondition.ChessCardActivation)(this)).Num != 0)
				{
					goto __obf_state_1197_0;
				}
				goto IL_0065;
			__obf_state_1197_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1197_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1197_1;
					}
					return;
				}
			IL_0065:
				goto __obf_state_1197_3;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ChessCardActivation)(this)).Num));
					goto IL_0030;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.ChessCardActivation)(this)).Num != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0030;
					}
					IL_0030:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChessCardActivation other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1198_default;
			__obf_state_1198_0:
				((Cfg.Commoncondition.ChessCardActivation)(this)).Num = (((Cfg.Commoncondition.ChessCardActivation)(other)).Num);
				goto IL_0041;
			__obf_state_1198_default:
				if (((Cfg.Commoncondition.ChessCardActivation)(other)).Num != 0)
				{
					goto __obf_state_1198_0;
				}
				goto IL_0041;
			__obf_state_1198_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_1198_2;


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
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((Cfg.Commoncondition.ChessCardActivation)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
