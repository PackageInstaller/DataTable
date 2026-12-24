namespace Cfg.Commoncondition
{
	public sealed class CardFeatureActive : IMessage<CardFeatureActive>, IMessage, IEquatable<CardFeatureActive>, IDeepCloneable<CardFeatureActive>, IBufferMessage
	{
		private static readonly MessageParser<CardFeatureActive> _parser = new MessageParser<CardFeatureActive>(() => new CardFeatureActive());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<CardFeatureActive> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1468429859), (1466438143))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CardFeatureActive.Descriptor;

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
		public CardFeatureActive()
		{
		}

		[DebuggerNonUserCode]
		public CardFeatureActive(CardFeatureActive other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CardFeatureActive Clone()
		{
			return new CardFeatureActive(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CardFeatureActive)(this)).Equals((Cfg.Commoncondition.CardFeatureActive)(other as CardFeatureActive));
		}

		[DebuggerNonUserCode]
		public bool Equals(CardFeatureActive other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Commoncondition.CardFeatureActive)(this)).Num != ((Cfg.Commoncondition.CardFeatureActive)(other)).Num) ? 5 : 3);
					break;
				case 4:
					num = ((other != this) ? 1 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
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
					num2 = 1;
					if (((Cfg.Commoncondition.CardFeatureActive)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CardFeatureActive)(this)).Num.GetHashCode()));
					goto IL_001e;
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
					IL_001e:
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
						goto __obf_state_1241_default;
			__obf_state_1241_default:
				if (((Cfg.Commoncondition.CardFeatureActive)(this)).Num != 0)
				{
					goto __obf_state_1241_0;
				}
				goto IL_0065;
			__obf_state_1241_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CardFeatureActive)(this)).Num));
				goto IL_0065;
			__obf_state_1241_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1241_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1241_1;
					}
					return;
				}
			IL_0065:
				goto __obf_state_1241_3;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CardFeatureActive)(this)).Num));
					goto IL_003d;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.CardFeatureActive)(this)).Num != 0)
						{
							num = 2;
							continue;
						}
						goto IL_003d;
					}
					IL_003d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CardFeatureActive other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1242_default;
			__obf_state_1242_0:
				((Cfg.Commoncondition.CardFeatureActive)(this)).Num = (((Cfg.Commoncondition.CardFeatureActive)(other)).Num);
				goto IL_001c;
			__obf_state_1242_default:
				if (((Cfg.Commoncondition.CardFeatureActive)(other)).Num != 0)
				{
					goto __obf_state_1242_0;
				}
				goto IL_001c;
			__obf_state_1242_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1242_1;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 0:
						((Cfg.Commoncondition.CardFeatureActive)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
