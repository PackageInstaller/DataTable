namespace Cfg.Assist
{
	public sealed class CAssistUpgrade : IMessage<CAssistUpgrade>, IMessage, IEquatable<CAssistUpgrade>, IDeepCloneable<CAssistUpgrade>, IBufferMessage
	{
		private static readonly MessageParser<CAssistUpgrade> _parser = new MessageParser<CAssistUpgrade>(() => new CAssistUpgrade());

		private UnknownFieldSet _unknownFields;

		public const int CardIdFieldNumber = 1;

		private int cardId_;

		public const int CardUpgradeFieldNumber = 2;

		private static readonly FieldCodec<CAssistUpgrad> _repeated_cardUpgrade_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Assist.CAssistUpgrad>)(Cfg.Assist.CAssistUpgrad.Parser));

		private readonly RepeatedField<CAssistUpgrad> cardUpgrade_ = new RepeatedField<CAssistUpgrad>();

		[DebuggerNonUserCode]
		public static MessageParser<CAssistUpgrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Assist.CAssistUpgrade.Descriptor;

		[DebuggerNonUserCode]
		public int CardId
		{
			get
			{
				return cardId_;
			}
			set
			{
				cardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CAssistUpgrad> CardUpgrade => cardUpgrade_;

		[DebuggerNonUserCode]
		public CAssistUpgrade()
		{
		}

		[DebuggerNonUserCode]
		public CAssistUpgrade(CAssistUpgrade other)
			: this()
		{
			cardId_ = other.cardId_;
			cardUpgrade_ = ((RepeatedField<Cfg.Assist.CAssistUpgrad>)(other.cardUpgrade_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAssistUpgrade Clone()
		{
			return new CAssistUpgrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Assist.CAssistUpgrade)(this)).Equals((Cfg.Assist.CAssistUpgrade)(other as CAssistUpgrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAssistUpgrade other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!((RepeatedField<Cfg.Assist.CAssistUpgrad>)(cardUpgrade_)).Equals((RepeatedField<Cfg.Assist.CAssistUpgrad>)(other.cardUpgrade_))) ? 1 : 0);
					break;
				case 2:
					num = ((((Cfg.Assist.CAssistUpgrade)(this)).CardId != ((Cfg.Assist.CAssistUpgrade)(other)).CardId) ? 3 : 7);
					break;
				case 4:
					num = ((other != this) ? 2 : 6);
					break;
				case 6:
					return (byte)(1) != 0;
				case 0:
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
				case 3:
					num2 ^= ((Cfg.Assist.CAssistUpgrade)(this)).CardId.GetHashCode();
					goto IL_009d;
				case 2:
					num2 ^= cardUpgrade_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Assist.CAssistUpgrade)(this)).CardId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009d;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_009d:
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
				case 2:
					((RepeatedField<Cfg.Assist.CAssistUpgrad>)(cardUpgrade_)).WriteTo(ref output, (FieldCodec<Cfg.Assist.CAssistUpgrad>)(_repeated_cardUpgrade_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistUpgrade)(this)).CardId));
					break;
				default:
					if (((Cfg.Assist.CAssistUpgrade)(this)).CardId != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 2;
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
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistUpgrade)(this)).CardId))));
					goto IL_00bb;
				default:
					num2 = 0;
					if (((Cfg.Assist.CAssistUpgrade)(this)).CardId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00bb;
				case 2:
					num2 += ((RepeatedField<Cfg.Assist.CAssistUpgrad>)(cardUpgrade_)).CalculateSize((FieldCodec<Cfg.Assist.CAssistUpgrad>)(_repeated_cardUpgrade_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00bb:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAssistUpgrade other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1436_default;
			__obf_state_1436_default:
				if (((Cfg.Assist.CAssistUpgrade)(other)).CardId != 0)
				{
					goto __obf_state_1436_0;
				}
				goto IL_001c;
			__obf_state_1436_0:
				((Cfg.Assist.CAssistUpgrade)(this)).CardId = (((Cfg.Assist.CAssistUpgrade)(other)).CardId);
				goto IL_001c;
			__obf_state_1436_2:
				{
					((RepeatedField<Cfg.Assist.CAssistUpgrad>)(cardUpgrade_)).Add((IEnumerable<Cfg.Assist.CAssistUpgrad>)(other.cardUpgrade_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1436_2;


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
					case 5:
						num = ((num2 != (uint)18) ? 0 : 4);
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						((Cfg.Assist.CAssistUpgrade)(this)).CardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((RepeatedField<Cfg.Assist.CAssistUpgrad>)(cardUpgrade_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Assist.CAssistUpgrad>)(_repeated_cardUpgrade_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
