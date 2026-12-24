namespace Vcm.Protocol
{
	public sealed class AwardNotify : IMessage<AwardNotify>, IMessage, IEquatable<AwardNotify>, IDeepCloneable<AwardNotify>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<AwardNotify> _parser = new MessageParser<AwardNotify>(() => new AwardNotify());

		private UnknownFieldSet _unknownFields;

		public const int AwardItemFieldNumber = 1;

		private static readonly FieldCodec<ItemMsg> _repeated_awardItem_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> awardItem_ = new RepeatedField<ItemMsg>();

		public const int MailItemFieldNumber = 2;

		private static readonly FieldCodec<ItemMsg> _repeated_mailItem_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> mailItem_ = new RepeatedField<ItemMsg>();

		public const int ShowItemFieldNumber = 3;

		private static readonly FieldCodec<ItemMsg> _repeated_showItem_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> showItem_ = new RepeatedField<ItemMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<AwardNotify> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((-603827156), (603827175))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => AwardNotify.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> AwardItem => awardItem_;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> MailItem => mailItem_;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> ShowItem => showItem_;

		[DebuggerNonUserCode]
		public AwardNotify()
		{
		}

		[DebuggerNonUserCode]
		public AwardNotify(AwardNotify other)
			: this()
		{
			awardItem_ = ((RepeatedField<ItemMsg>)(other.awardItem_)).Clone();
			mailItem_ = ((RepeatedField<ItemMsg>)(other.mailItem_)).Clone();
			showItem_ = ((RepeatedField<ItemMsg>)(other.showItem_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AwardNotify Clone()
		{
			return new AwardNotify(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((AwardNotify)(this)).Equals((AwardNotify)(other as AwardNotify));
		}

		[DebuggerNonUserCode]
		public bool Equals(AwardNotify other)
		{
			int num = ((other != null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 9 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((!((RepeatedField<ItemMsg>)(mailItem_)).Equals((RepeatedField<ItemMsg>)(other.mailItem_))) ? 5 : 4);
					break;
				case 4:
					num = ((!((RepeatedField<ItemMsg>)(showItem_)).Equals((RepeatedField<ItemMsg>)(other.showItem_))) ? 2 : 7);
					break;
				case 9:
					num = (((RepeatedField<ItemMsg>)(awardItem_)).Equals((RepeatedField<ItemMsg>)(other.awardItem_)) ? 8 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 7:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= awardItem_.GetHashCode();
					num2 ^= mailItem_.GetHashCode();
					num2 ^= showItem_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<ItemMsg>)(awardItem_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_awardItem_codec));
				((RepeatedField<ItemMsg>)(mailItem_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_mailItem_codec));
				((RepeatedField<ItemMsg>)(showItem_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_showItem_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<ItemMsg>)(awardItem_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_awardItem_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ItemMsg>)(mailItem_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_mailItem_codec))));
					num2 += ((RepeatedField<ItemMsg>)(showItem_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_showItem_codec));
					if (_unknownFields != null)
					{
						goto IL_0033;
					}
					break;
				}
				break;
				IL_0033:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AwardNotify other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ItemMsg>)(awardItem_)).Add((IEnumerable<ItemMsg>)(other.awardItem_));
				((RepeatedField<ItemMsg>)(mailItem_)).Add((IEnumerable<ItemMsg>)(other.mailItem_));
				((RepeatedField<ItemMsg>)(showItem_)).Add((IEnumerable<ItemMsg>)(other.showItem_));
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
					case 3:
						num = ((num2 != (uint)(26)) ? 0 : 2);
						continue;
					case 6:
						((RepeatedField<ItemMsg>)(awardItem_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_awardItem_codec));
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 2:
						((RepeatedField<ItemMsg>)(showItem_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_showItem_codec));
						break;
					case 1:
						((RepeatedField<ItemMsg>)(mailItem_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_mailItem_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 6 : 5);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)18) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
