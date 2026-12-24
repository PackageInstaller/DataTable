namespace Vcm.Protocol
{
	public sealed class MailCacheAttachmentListMsg : IMessage<MailCacheAttachmentListMsg>, IMessage, IEquatable<MailCacheAttachmentListMsg>, IDeepCloneable<MailCacheAttachmentListMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MailCacheAttachmentListMsg> _parser = new MessageParser<MailCacheAttachmentListMsg>(() => new MailCacheAttachmentListMsg());

		private UnknownFieldSet _unknownFields;

		public const int AttachmentListFieldNumber = 1;

		private static readonly FieldCodec<MailCacheAttachmentMsg> _repeated_attachmentList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<MailCacheAttachmentMsg>)(MailCacheAttachmentMsg.Parser));

		private readonly RepeatedField<MailCacheAttachmentMsg> attachmentList_ = new RepeatedField<MailCacheAttachmentMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<MailCacheAttachmentListMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((2138361805), (-2138361779))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MailCacheAttachmentListMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<MailCacheAttachmentMsg> AttachmentList => attachmentList_;

		[DebuggerNonUserCode]
		public MailCacheAttachmentListMsg()
		{
		}

		[DebuggerNonUserCode]
		public MailCacheAttachmentListMsg(MailCacheAttachmentListMsg other)
			: this()
		{
			attachmentList_ = ((RepeatedField<MailCacheAttachmentMsg>)(other.attachmentList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MailCacheAttachmentListMsg Clone()
		{
			return new MailCacheAttachmentListMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MailCacheAttachmentListMsg)(this)).Equals((MailCacheAttachmentListMsg)(other as MailCacheAttachmentListMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(MailCacheAttachmentListMsg other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 2 : 3);
					break;
				case 3:
					num = (((RepeatedField<MailCacheAttachmentMsg>)(attachmentList_)).Equals((RepeatedField<MailCacheAttachmentMsg>)(other.attachmentList_)) ? 4 : 5);
					break;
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= attachmentList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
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
				((RepeatedField<MailCacheAttachmentMsg>)(attachmentList_)).WriteTo(ref output, (FieldCodec<MailCacheAttachmentMsg>)(_repeated_attachmentList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<MailCacheAttachmentMsg>)(attachmentList_)).CalculateSize((FieldCodec<MailCacheAttachmentMsg>)(_repeated_attachmentList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MailCacheAttachmentListMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<MailCacheAttachmentMsg>)(attachmentList_)).Add((IEnumerable<MailCacheAttachmentMsg>)(other.attachmentList_));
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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 1);
						continue;
					case 3:
						((RepeatedField<MailCacheAttachmentMsg>)(attachmentList_)).AddEntriesFrom(ref input, (FieldCodec<MailCacheAttachmentMsg>)(_repeated_attachmentList_codec));
						break;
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
