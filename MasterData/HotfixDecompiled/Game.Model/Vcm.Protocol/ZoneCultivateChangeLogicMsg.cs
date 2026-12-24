namespace Vcm.Protocol
{
	public sealed class ZoneCultivateChangeLogicMsg : IMessage<ZoneCultivateChangeLogicMsg>, IMessage, IEquatable<ZoneCultivateChangeLogicMsg>, IDeepCloneable<ZoneCultivateChangeLogicMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateChangeLogicMsg> _parser = new MessageParser<ZoneCultivateChangeLogicMsg>(() => new ZoneCultivateChangeLogicMsg());

		private UnknownFieldSet _unknownFields;

		public const int ChangeStageLogicListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivatePlotStoryInfoMsg> _repeated_changeStageLogicList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivatePlotStoryInfoMsg>)(ZoneCultivatePlotStoryInfoMsg.Parser));

		private readonly RepeatedField<ZoneCultivatePlotStoryInfoMsg> changeStageLogicList_ = new RepeatedField<ZoneCultivatePlotStoryInfoMsg>();

		public const int AutoSkipTwoStoryListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivateAutoSkipTwoStoryMsg> _repeated_autoSkipTwoStoryList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivateAutoSkipTwoStoryMsg>)(ZoneCultivateAutoSkipTwoStoryMsg.Parser));

		private readonly RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg> autoSkipTwoStoryList_ = new RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateChangeLogicMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[102];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateChangeLogicMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivatePlotStoryInfoMsg> ChangeStageLogicList => changeStageLogicList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg> AutoSkipTwoStoryList => autoSkipTwoStoryList_;

		[DebuggerNonUserCode]
		public ZoneCultivateChangeLogicMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeLogicMsg(ZoneCultivateChangeLogicMsg other)
			: this()
		{
			changeStageLogicList_ = ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.changeStageLogicList_)).Clone();
			autoSkipTwoStoryList_ = ((RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)(other.autoSkipTwoStoryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeLogicMsg Clone()
		{
			return new ZoneCultivateChangeLogicMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateChangeLogicMsg)(this)).Equals((ZoneCultivateChangeLogicMsg)(other as ZoneCultivateChangeLogicMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateChangeLogicMsg other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (((RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)(autoSkipTwoStoryList_)).Equals((RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)(other.autoSkipTwoStoryList_)) ? 3 : 4);
					break;
				case 5:
					num = ((other == this) ? 0 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(changeStageLogicList_)).Equals((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(other.changeStageLogicList_)) ? 6 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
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
					num2 ^= changeStageLogicList_.GetHashCode();
					num2 ^= autoSkipTwoStoryList_.GetHashCode();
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
				((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(changeStageLogicList_)).WriteTo(ref output, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_changeStageLogicList_codec));
				((RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)(autoSkipTwoStoryList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateAutoSkipTwoStoryMsg>)(_repeated_autoSkipTwoStoryList_codec));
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
					num2 += ((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(changeStageLogicList_)).CalculateSize((FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_changeStageLogicList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)(autoSkipTwoStoryList_)).CalculateSize((FieldCodec<ZoneCultivateAutoSkipTwoStoryMsg>)(_repeated_autoSkipTwoStoryList_codec))));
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
		public void MergeFrom(ZoneCultivateChangeLogicMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(changeStageLogicList_)).Add((IEnumerable<ZoneCultivatePlotStoryInfoMsg>)(other.changeStageLogicList_));
				((RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)(autoSkipTwoStoryList_)).Add((IEnumerable<ZoneCultivateAutoSkipTwoStoryMsg>)(other.autoSkipTwoStoryList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 0:
						num = ((num2 == (uint)18) ? 1 : 4);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<ZoneCultivateAutoSkipTwoStoryMsg>)(autoSkipTwoStoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateAutoSkipTwoStoryMsg>)(_repeated_autoSkipTwoStoryList_codec));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 0);
						continue;
					case 2:
						((RepeatedField<ZoneCultivatePlotStoryInfoMsg>)(changeStageLogicList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivatePlotStoryInfoMsg>)(_repeated_changeStageLogicList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
