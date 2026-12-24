namespace Vcm.Protocol
{
	public sealed class RoleLoginTaskDataInfoMsg : IMessage<RoleLoginTaskDataInfoMsg>, IMessage, IEquatable<RoleLoginTaskDataInfoMsg>, IDeepCloneable<RoleLoginTaskDataInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginTaskDataInfoMsg> _parser = new MessageParser<RoleLoginTaskDataInfoMsg>(() => new RoleLoginTaskDataInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int TaskDataListFieldNumber = 1;

		private static readonly FieldCodec<ZoneTaskDataItemMsg> _repeated_taskDataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<ZoneTaskDataItemMsg>)(ZoneTaskDataItemMsg.Parser));

		private readonly RepeatedField<ZoneTaskDataItemMsg> taskDataList_ = new RepeatedField<ZoneTaskDataItemMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginTaskDataInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[124];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginTaskDataInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneTaskDataItemMsg> TaskDataList => taskDataList_;

		[DebuggerNonUserCode]
		public RoleLoginTaskDataInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public RoleLoginTaskDataInfoMsg(RoleLoginTaskDataInfoMsg other)
			: this()
		{
			taskDataList_ = ((RepeatedField<ZoneTaskDataItemMsg>)(other.taskDataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RoleLoginTaskDataInfoMsg Clone()
		{
			return new RoleLoginTaskDataInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginTaskDataInfoMsg)(this)).Equals((RoleLoginTaskDataInfoMsg)(other as RoleLoginTaskDataInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginTaskDataInfoMsg other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).Equals((RepeatedField<ZoneTaskDataItemMsg>)(other.taskDataList_)) ? 4 : 0);
					break;
				case 3:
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
					num2 ^= taskDataList_.GetHashCode();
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
					((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).WriteTo(ref output, (FieldCodec<ZoneTaskDataItemMsg>)(_repeated_taskDataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).CalculateSize((FieldCodec<ZoneTaskDataItemMsg>)(_repeated_taskDataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginTaskDataInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).Add((IEnumerable<ZoneTaskDataItemMsg>)(other.taskDataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 0);
						continue;
					case 0:
						((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneTaskDataItemMsg>)(_repeated_taskDataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
