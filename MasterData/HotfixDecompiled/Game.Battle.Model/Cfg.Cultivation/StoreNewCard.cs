namespace Cfg.Cultivation
{
	public sealed class StoreNewCard : IMessage<StoreNewCard>, IMessage, IEquatable<StoreNewCard>, IDeepCloneable<StoreNewCard>, IBufferMessage
	{
		private static readonly MessageParser<StoreNewCard> _parser = new MessageParser<StoreNewCard>(() => new StoreNewCard());

		private UnknownFieldSet _unknownFields;

		public const int CardIDFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_cardID_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> cardID_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<StoreNewCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[71];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.StoreNewCard.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> CardID => cardID_;

		[DebuggerNonUserCode]
		public StoreNewCard()
		{
		}

		[DebuggerNonUserCode]
		public StoreNewCard(StoreNewCard other)
			: this()
		{
			cardID_ = ((RepeatedField<int>)(other.cardID_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoreNewCard Clone()
		{
			return new StoreNewCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.StoreNewCard)(this)).Equals((Cfg.Cultivation.StoreNewCard)(other as StoreNewCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoreNewCard other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<int>)(cardID_)).Equals((RepeatedField<int>)(other.cardID_))) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 1 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= cardID_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_005b:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<int>)(cardID_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_cardID_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
			}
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(cardID_)).CalculateSize((FieldCodec<int>)(_repeated_cardID_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoreNewCard other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(cardID_)).Add((IEnumerable<int>)(other.cardID_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						if (num2 != (uint)8)
						{
							num = 2;
							continue;
						}
						goto IL_0026;
					case 2:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 1;
							continue;
						}
						goto IL_0026;
					case 0:
						{
							((RepeatedField<int>)(cardID_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_cardID_codec));
							break;
						}
						IL_0026:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
