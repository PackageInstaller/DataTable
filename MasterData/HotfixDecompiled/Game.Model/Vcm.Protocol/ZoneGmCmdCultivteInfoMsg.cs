namespace Vcm.Protocol
{
	public sealed class ZoneGmCmdCultivteInfoMsg : IMessage<ZoneGmCmdCultivteInfoMsg>, IMessage, IEquatable<ZoneGmCmdCultivteInfoMsg>, IDeepCloneable<ZoneGmCmdCultivteInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGmCmdCultivteInfoMsg> _parser = new MessageParser<ZoneGmCmdCultivteInfoMsg>(() => new ZoneGmCmdCultivteInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ArrangeReplaceLogicListFieldNumber = 1;

		private static readonly FieldCodec<ZoneGmCmdGetInfoArrangeReplaceLogicMsg> _repeated_arrangeReplaceLogicList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(ZoneGmCmdGetInfoArrangeReplaceLogicMsg.Parser));

		private readonly RepeatedField<ZoneGmCmdGetInfoArrangeReplaceLogicMsg> arrangeReplaceLogicList_ = new RepeatedField<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>();

		public const int ArrangeMustSuccessListFieldNumber = 2;

		private static readonly FieldCodec<ZoneGmCmdGetInfoArrangeMustSuccessMsg> _repeated_arrangeMustSuccessList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(ZoneGmCmdGetInfoArrangeMustSuccessMsg.Parser));

		private readonly RepeatedField<ZoneGmCmdGetInfoArrangeMustSuccessMsg> arrangeMustSuccessList_ = new RepeatedField<ZoneGmCmdGetInfoArrangeMustSuccessMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGmCmdCultivteInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[0x26CB87CA ^ 650872651];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGmCmdCultivteInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneGmCmdGetInfoArrangeReplaceLogicMsg> ArrangeReplaceLogicList => arrangeReplaceLogicList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneGmCmdGetInfoArrangeMustSuccessMsg> ArrangeMustSuccessList => arrangeMustSuccessList_;

		[DebuggerNonUserCode]
		public ZoneGmCmdCultivteInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdCultivteInfoMsg(ZoneGmCmdCultivteInfoMsg other)
			: this()
		{
			arrangeReplaceLogicList_ = ((RepeatedField<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(other.arrangeReplaceLogicList_)).Clone();
			arrangeMustSuccessList_ = ((RepeatedField<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(other.arrangeMustSuccessList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdCultivteInfoMsg Clone()
		{
			return new ZoneGmCmdCultivteInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGmCmdCultivteInfoMsg)(this)).Equals((ZoneGmCmdCultivteInfoMsg)(other as ZoneGmCmdCultivteInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGmCmdCultivteInfoMsg other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((!((RepeatedField<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(arrangeReplaceLogicList_)).Equals((RepeatedField<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(other.arrangeReplaceLogicList_))) ? 6 : 0);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 7);
					break;
				case 0:
					num = (((RepeatedField<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(arrangeMustSuccessList_)).Equals((RepeatedField<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(other.arrangeMustSuccessList_)) ? 4 : 3);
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= arrangeReplaceLogicList_.GetHashCode();
					num2 ^= arrangeMustSuccessList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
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
					((RepeatedField<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(arrangeReplaceLogicList_)).WriteTo(ref output, (FieldCodec<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(_repeated_arrangeReplaceLogicList_codec));
					((RepeatedField<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(arrangeMustSuccessList_)).WriteTo(ref output, (FieldCodec<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(_repeated_arrangeMustSuccessList_codec));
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
					num2 += ((RepeatedField<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(arrangeReplaceLogicList_)).CalculateSize((FieldCodec<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(_repeated_arrangeReplaceLogicList_codec));
					num2 += ((RepeatedField<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(arrangeMustSuccessList_)).CalculateSize((FieldCodec<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(_repeated_arrangeMustSuccessList_codec));
					if (_unknownFields != null)
					{
						goto IL_0071;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0071:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGmCmdCultivteInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(arrangeReplaceLogicList_)).Add((IEnumerable<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(other.arrangeReplaceLogicList_));
				((RepeatedField<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(arrangeMustSuccessList_)).Add((IEnumerable<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(other.arrangeMustSuccessList_));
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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 1:
						((RepeatedField<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(arrangeMustSuccessList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGmCmdGetInfoArrangeMustSuccessMsg>)(_repeated_arrangeMustSuccessList_codec));
						break;
					case 2:
						((RepeatedField<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(arrangeReplaceLogicList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>)(_repeated_arrangeReplaceLogicList_codec));
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 3);
						continue;
					case 3:
						num = ((num2 != (uint)18) ? 4 : 1);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
