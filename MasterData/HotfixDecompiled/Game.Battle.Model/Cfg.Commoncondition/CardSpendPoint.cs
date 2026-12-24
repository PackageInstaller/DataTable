namespace Cfg.Commoncondition
{
	public sealed class CardSpendPoint : IMessage<CardSpendPoint>, IMessage, IEquatable<CardSpendPoint>, IDeepCloneable<CardSpendPoint>, IBufferMessage
	{
		private static readonly MessageParser<CardSpendPoint> _parser = new MessageParser<CardSpendPoint>(() => new CardSpendPoint());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<CardSpendPoint> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Xor((597055633), (597055631))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CardSpendPoint.Descriptor;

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
		public CardSpendPoint()
		{
		}

		[DebuggerNonUserCode]
		public CardSpendPoint(CardSpendPoint other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CardSpendPoint Clone()
		{
			return new CardSpendPoint(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CardSpendPoint)(this)).Equals((Cfg.Commoncondition.CardSpendPoint)(other as CardSpendPoint));
		}

		[DebuggerNonUserCode]
		public bool Equals(CardSpendPoint other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Commoncondition.CardSpendPoint)(this)).Num == ((Cfg.Commoncondition.CardSpendPoint)(other)).Num) ? 4 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				case 4:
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
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CardSpendPoint)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0062;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((Cfg.Commoncondition.CardSpendPoint)(this)).Num.GetHashCode();
						goto IL_0062;
					}
					IL_0062:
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
						goto __obf_state_1233_default;
			__obf_state_1233_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1233_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1233_1;
				}
				return;
			__obf_state_1233_default:
				if (((Cfg.Commoncondition.CardSpendPoint)(this)).Num != 0)
				{
					goto __obf_state_1233_2;
				}
				goto IL_0043;
			__obf_state_1233_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CardSpendPoint)(this)).Num));
					goto IL_0043;
				}
			IL_0043:
				goto __obf_state_1233_0;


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
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CardSpendPoint)(this)).Num));
					goto IL_001e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.CardSpendPoint)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_001e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CardSpendPoint other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1234_default;
			__obf_state_1234_1:
				((Cfg.Commoncondition.CardSpendPoint)(this)).Num = (((Cfg.Commoncondition.CardSpendPoint)(other)).Num);
				goto IL_001c;
			__obf_state_1234_default:
				if (((Cfg.Commoncondition.CardSpendPoint)(other)).Num != 0)
				{
					goto __obf_state_1234_1;
				}
				goto IL_001c;
			__obf_state_1234_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1234_0;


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
					case 1:
						((Cfg.Commoncondition.CardSpendPoint)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
