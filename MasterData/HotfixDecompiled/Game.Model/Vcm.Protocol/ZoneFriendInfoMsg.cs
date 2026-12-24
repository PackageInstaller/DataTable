namespace Vcm.Protocol
{
	public sealed class ZoneFriendInfoMsg : IMessage<ZoneFriendInfoMsg>, IMessage, IEquatable<ZoneFriendInfoMsg>, IDeepCloneable<ZoneFriendInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFriendInfoMsg> _parser = new MessageParser<ZoneFriendInfoMsg>(() => new ZoneFriendInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int NotifyTypeFieldNumber = 1;

		private int notifyType_;

		public const int ListItemFieldNumber = 2;

		private static readonly FieldCodec<ZoneFriendListItem> _repeated_listItem_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneFriendListItem>)(ZoneFriendListItem.Parser));

		private readonly RepeatedField<ZoneFriendListItem> listItem_ = new RepeatedField<ZoneFriendListItem>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFriendInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFriendInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int NotifyType
		{
			get
			{
				return notifyType_;
			}
			set
			{
				notifyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneFriendListItem> ListItem => listItem_;

		[DebuggerNonUserCode]
		public ZoneFriendInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFriendInfoMsg(ZoneFriendInfoMsg other)
			: this()
		{
			notifyType_ = other.notifyType_;
			listItem_ = ((RepeatedField<ZoneFriendListItem>)(other.listItem_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFriendInfoMsg Clone()
		{
			return new ZoneFriendInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFriendInfoMsg)(this)).Equals((ZoneFriendInfoMsg)(other as ZoneFriendInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFriendInfoMsg other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 1 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((!((RepeatedField<ZoneFriendListItem>)(listItem_)).Equals((RepeatedField<ZoneFriendListItem>)(other.listItem_))) ? 4 : 3);
					break;
				case 1:
					num = ((((ZoneFriendInfoMsg)(this)).NotifyType != ((ZoneFriendInfoMsg)(other)).NotifyType) ? 2 : 0);
					break;
				case 7:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 0:
					num2 = ExprUtility.Xor((num2), (listItem_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneFriendInfoMsg)(this)).NotifyType.GetHashCode()));
					goto IL_0047;
				default:
					num2 = 1;
					if (((ZoneFriendInfoMsg)(this)).NotifyType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0047;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0047:
					num = 0;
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
						goto __obf_state_513_default;
			__obf_state_513_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_513_default:
				if (((ZoneFriendInfoMsg)(this)).NotifyType != 0)
				{
					goto __obf_state_513_1;
				}
				goto IL_0078;
			__obf_state_513_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFriendInfoMsg)(this)).NotifyType));
				goto IL_0078;
			__obf_state_513_2:
				{
					((RepeatedField<ZoneFriendListItem>)(listItem_)).WriteTo(ref output, (FieldCodec<ZoneFriendListItem>)(_repeated_listItem_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_513_3;
					}
					return;
				}
			IL_0078:
				goto __obf_state_513_2;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFriendInfoMsg)(this)).NotifyType));
					goto IL_0021;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneFriendListItem>)(listItem_)).CalculateSize((FieldCodec<ZoneFriendListItem>)(_repeated_listItem_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneFriendInfoMsg)(this)).NotifyType != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0021;
					}
					IL_0021:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFriendInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_514_default;
			__obf_state_514_default:
				if (((ZoneFriendInfoMsg)(other)).NotifyType != 0)
				{
					goto __obf_state_514_1;
				}
				goto IL_0034;
			__obf_state_514_1:
				((ZoneFriendInfoMsg)(this)).NotifyType = (((ZoneFriendInfoMsg)(other)).NotifyType);
				goto IL_0034;
			__obf_state_514_2:
				{
					((RepeatedField<ZoneFriendListItem>)(listItem_)).Add((IEnumerable<ZoneFriendListItem>)(other.listItem_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_514_2;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					case 0:
						((RepeatedField<ZoneFriendListItem>)(listItem_)).AddEntriesFrom(ref input, (FieldCodec<ZoneFriendListItem>)(_repeated_listItem_codec));
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneFriendInfoMsg)(this)).NotifyType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)18) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
