namespace Vcm.Protocol
{
	public sealed class MailOffeventInfoListMsg : IMessage<MailOffeventInfoListMsg>, IMessage, IEquatable<MailOffeventInfoListMsg>, IDeepCloneable<MailOffeventInfoListMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MailOffeventInfoListMsg> _parser = new MessageParser<MailOffeventInfoListMsg>(() => new MailOffeventInfoListMsg());

		private UnknownFieldSet _unknownFields;

		public const int OffeventInfoListFieldNumber = 1;

		private static readonly FieldCodec<MailOffeventInfoMsg> _repeated_offeventInfoList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<MailOffeventInfoMsg>)(MailOffeventInfoMsg.Parser));

		private readonly RepeatedField<MailOffeventInfoMsg> offeventInfoList_ = new RepeatedField<MailOffeventInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<MailOffeventInfoListMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MailOffeventInfoListMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<MailOffeventInfoMsg> OffeventInfoList => offeventInfoList_;

		[DebuggerNonUserCode]
		public MailOffeventInfoListMsg()
		{
		}

		[DebuggerNonUserCode]
		public MailOffeventInfoListMsg(MailOffeventInfoListMsg other)
			: this()
		{
			offeventInfoList_ = ((RepeatedField<MailOffeventInfoMsg>)(other.offeventInfoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MailOffeventInfoListMsg Clone()
		{
			return new MailOffeventInfoListMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MailOffeventInfoListMsg)(this)).Equals((MailOffeventInfoListMsg)(other as MailOffeventInfoListMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(MailOffeventInfoListMsg other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 4 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<MailOffeventInfoMsg>)(offeventInfoList_)).Equals((RepeatedField<MailOffeventInfoMsg>)(other.offeventInfoList_)) ? 5 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 5:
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
					num2 ^= offeventInfoList_.GetHashCode();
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
				default:
					((RepeatedField<MailOffeventInfoMsg>)(offeventInfoList_)).WriteTo(ref output, (FieldCodec<MailOffeventInfoMsg>)(_repeated_offeventInfoList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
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
					num2 += ((RepeatedField<MailOffeventInfoMsg>)(offeventInfoList_)).CalculateSize((FieldCodec<MailOffeventInfoMsg>)(_repeated_offeventInfoList_codec));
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
		public void MergeFrom(MailOffeventInfoListMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<MailOffeventInfoMsg>)(offeventInfoList_)).Add((IEnumerable<MailOffeventInfoMsg>)(other.offeventInfoList_));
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
						((RepeatedField<MailOffeventInfoMsg>)(offeventInfoList_)).AddEntriesFrom(ref input, (FieldCodec<MailOffeventInfoMsg>)(_repeated_offeventInfoList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
