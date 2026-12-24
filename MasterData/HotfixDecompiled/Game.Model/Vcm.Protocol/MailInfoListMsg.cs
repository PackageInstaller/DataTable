namespace Vcm.Protocol
{
	public sealed class MailInfoListMsg : IMessage<MailInfoListMsg>, IMessage, IEquatable<MailInfoListMsg>, IDeepCloneable<MailInfoListMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MailInfoListMsg> _parser = new MessageParser<MailInfoListMsg>(() => new MailInfoListMsg());

		private UnknownFieldSet _unknownFields;

		public const int MailListFieldNumber = 1;

		private static readonly FieldCodec<MailInfoMsg> _repeated_mailList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<MailInfoMsg>)(MailInfoMsg.Parser));

		private readonly RepeatedField<MailInfoMsg> mailList_ = new RepeatedField<MailInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<MailInfoListMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1461353317), (-1461353341))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MailInfoListMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<MailInfoMsg> MailList => mailList_;

		[DebuggerNonUserCode]
		public MailInfoListMsg()
		{
		}

		[DebuggerNonUserCode]
		public MailInfoListMsg(MailInfoListMsg other)
			: this()
		{
			mailList_ = ((RepeatedField<MailInfoMsg>)(other.mailList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MailInfoListMsg Clone()
		{
			return new MailInfoListMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MailInfoListMsg)(this)).Equals((MailInfoListMsg)(other as MailInfoListMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(MailInfoListMsg other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<MailInfoMsg>)(mailList_)).Equals((RepeatedField<MailInfoMsg>)(other.mailList_))) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 5 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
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
					num2 = 1;
					num2 ^= mailList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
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
				((RepeatedField<MailInfoMsg>)(mailList_)).WriteTo(ref output, (FieldCodec<MailInfoMsg>)(_repeated_mailList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<MailInfoMsg>)(mailList_)).CalculateSize((FieldCodec<MailInfoMsg>)(_repeated_mailList_codec))));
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
		public void MergeFrom(MailInfoListMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<MailInfoMsg>)(mailList_)).Add((IEnumerable<MailInfoMsg>)(other.mailList_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 3);
						continue;
					case 2:
						((RepeatedField<MailInfoMsg>)(mailList_)).AddEntriesFrom(ref input, (FieldCodec<MailInfoMsg>)(_repeated_mailList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
