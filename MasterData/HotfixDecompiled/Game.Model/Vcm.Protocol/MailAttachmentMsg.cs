namespace Vcm.Protocol
{
	public sealed class MailAttachmentMsg : IMessage<MailAttachmentMsg>, IMessage, IEquatable<MailAttachmentMsg>, IDeepCloneable<MailAttachmentMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MailAttachmentMsg> _parser = new MessageParser<MailAttachmentMsg>(() => new MailAttachmentMsg());

		private UnknownFieldSet _unknownFields;

		public const int ItemListFieldNumber = 1;

		private static readonly FieldCodec<ItemMsg> _repeated_itemList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> itemList_ = new RepeatedField<ItemMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<MailAttachmentMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[20];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MailAttachmentMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> ItemList => itemList_;

		[DebuggerNonUserCode]
		public MailAttachmentMsg()
		{
		}

		[DebuggerNonUserCode]
		public MailAttachmentMsg(MailAttachmentMsg other)
			: this()
		{
			itemList_ = ((RepeatedField<ItemMsg>)(other.itemList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MailAttachmentMsg Clone()
		{
			return new MailAttachmentMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MailAttachmentMsg)(this)).Equals((MailAttachmentMsg)(other as MailAttachmentMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(MailAttachmentMsg other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<ItemMsg>)(itemList_)).Equals((RepeatedField<ItemMsg>)(other.itemList_))) ? 0 : 4);
					break;
				case 5:
					return (byte)(1) != 0;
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
					num2 ^= itemList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0043;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0043:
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
					((RepeatedField<ItemMsg>)(itemList_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_itemList_codec));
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
					num2 += ((RepeatedField<ItemMsg>)(itemList_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_itemList_codec));
					if (_unknownFields != null)
					{
						goto IL_0044;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0044:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MailAttachmentMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ItemMsg>)(itemList_)).Add((IEnumerable<ItemMsg>)(other.itemList_));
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
						num = 3;
						continue;
					case 0:
						((RepeatedField<ItemMsg>)(itemList_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_itemList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
