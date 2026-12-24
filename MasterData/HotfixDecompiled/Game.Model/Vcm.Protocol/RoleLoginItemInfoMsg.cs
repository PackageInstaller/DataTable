namespace Vcm.Protocol
{
	public sealed class RoleLoginItemInfoMsg : IMessage<RoleLoginItemInfoMsg>, IMessage, IEquatable<RoleLoginItemInfoMsg>, IDeepCloneable<RoleLoginItemInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginItemInfoMsg> _parser = new MessageParser<RoleLoginItemInfoMsg>(() => new RoleLoginItemInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int VirtualItemFieldNumber = 1;

		private static readonly FieldCodec<ItemMsg> _repeated_virtualItem_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> virtualItem_ = new RepeatedField<ItemMsg>();

		public const int MainBagItemListFieldNumber = 2;

		private static readonly FieldCodec<ItemMsg> _repeated_mainBagItemList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> mainBagItemList_ = new RepeatedField<ItemMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginItemInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginItemInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> VirtualItem => virtualItem_;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> MainBagItemList => mainBagItemList_;

		[DebuggerNonUserCode]
		public RoleLoginItemInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public RoleLoginItemInfoMsg(RoleLoginItemInfoMsg other)
			: this()
		{
			virtualItem_ = ((RepeatedField<ItemMsg>)(other.virtualItem_)).Clone();
			mainBagItemList_ = ((RepeatedField<ItemMsg>)(other.mainBagItemList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RoleLoginItemInfoMsg Clone()
		{
			return new RoleLoginItemInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginItemInfoMsg)(this)).Equals((RoleLoginItemInfoMsg)(other as RoleLoginItemInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginItemInfoMsg other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!((RepeatedField<ItemMsg>)(mainBagItemList_)).Equals((RepeatedField<ItemMsg>)(other.mainBagItemList_))) ? 5 : 4);
					break;
				case 2:
					num = (((RepeatedField<ItemMsg>)(virtualItem_)).Equals((RepeatedField<ItemMsg>)(other.virtualItem_)) ? 0 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 2 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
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
					num2 ^= virtualItem_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (mainBagItemList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_005a:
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
					((RepeatedField<ItemMsg>)(virtualItem_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_virtualItem_codec));
					((RepeatedField<ItemMsg>)(mainBagItemList_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_mainBagItemList_codec));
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
					num2 += ((RepeatedField<ItemMsg>)(virtualItem_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_virtualItem_codec));
					num2 += ((RepeatedField<ItemMsg>)(mainBagItemList_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_mainBagItemList_codec));
					if (_unknownFields != null)
					{
						goto IL_005c;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_005c:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginItemInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ItemMsg>)(virtualItem_)).Add((IEnumerable<ItemMsg>)(other.virtualItem_));
				((RepeatedField<ItemMsg>)(mainBagItemList_)).Add((IEnumerable<ItemMsg>)(other.mainBagItemList_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<ItemMsg>)(mainBagItemList_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_mainBagItemList_codec));
						break;
					case 1:
						((RepeatedField<ItemMsg>)(virtualItem_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_virtualItem_codec));
						break;
					case 5:
						num = ((num2 != (uint)18) ? 4 : 0);
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
