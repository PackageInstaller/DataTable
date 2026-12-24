namespace Vcm.Protocol
{
	public sealed class ZoneActVtuberBlessSendInfo : IMessage<ZoneActVtuberBlessSendInfo>, IMessage, IEquatable<ZoneActVtuberBlessSendInfo>, IDeepCloneable<ZoneActVtuberBlessSendInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActVtuberBlessSendInfo> _parser = new MessageParser<ZoneActVtuberBlessSendInfo>(() => new ZoneActVtuberBlessSendInfo());

		private UnknownFieldSet _unknownFields;

		public const int ItemListFieldNumber = 1;

		private static readonly FieldCodec<ZoneActVtuberBlessSendItem> _repeated_itemList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneActVtuberBlessSendItem>)(ZoneActVtuberBlessSendItem.Parser));

		private readonly RepeatedField<ZoneActVtuberBlessSendItem> itemList_ = new RepeatedField<ZoneActVtuberBlessSendItem>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActVtuberBlessSendInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActVtuberBlessSendInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneActVtuberBlessSendItem> ItemList => itemList_;

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessSendInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessSendInfo(ZoneActVtuberBlessSendInfo other)
			: this()
		{
			itemList_ = ((RepeatedField<ZoneActVtuberBlessSendItem>)(other.itemList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessSendInfo Clone()
		{
			return new ZoneActVtuberBlessSendInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActVtuberBlessSendInfo)(this)).Equals((ZoneActVtuberBlessSendInfo)(other as ZoneActVtuberBlessSendInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActVtuberBlessSendInfo other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!((RepeatedField<ZoneActVtuberBlessSendItem>)(itemList_)).Equals((RepeatedField<ZoneActVtuberBlessSendItem>)(other.itemList_))) ? 5 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 3 : 1);
					break;
				case 0:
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
				((RepeatedField<ZoneActVtuberBlessSendItem>)(itemList_)).WriteTo(ref output, (FieldCodec<ZoneActVtuberBlessSendItem>)(_repeated_itemList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneActVtuberBlessSendItem>)(itemList_)).CalculateSize((FieldCodec<ZoneActVtuberBlessSendItem>)(_repeated_itemList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActVtuberBlessSendInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneActVtuberBlessSendItem>)(itemList_)).Add((IEnumerable<ZoneActVtuberBlessSendItem>)(other.itemList_));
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
					case 3:
						((RepeatedField<ZoneActVtuberBlessSendItem>)(itemList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneActVtuberBlessSendItem>)(_repeated_itemList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
