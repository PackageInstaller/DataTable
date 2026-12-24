namespace Vcm.Protocol
{
	public sealed class ZoneTaskClientTriggerReq : IMessage<ZoneTaskClientTriggerReq>, IMessage, IEquatable<ZoneTaskClientTriggerReq>, IDeepCloneable<ZoneTaskClientTriggerReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneTaskClientTriggerReq> _parser = new MessageParser<ZoneTaskClientTriggerReq>(() => new ZoneTaskClientTriggerReq());

		private UnknownFieldSet _unknownFields;

		public const int TaskConditionListFieldNumber = 1;

		private static readonly FieldCodec<TaskConditionBase> _repeated_taskConditionList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<TaskConditionBase>)(TaskConditionBase.Parser));

		private readonly RepeatedField<TaskConditionBase> taskConditionList_ = new RepeatedField<TaskConditionBase>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneTaskClientTriggerReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleTaskReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneTaskClientTriggerReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<TaskConditionBase> TaskConditionList => taskConditionList_;

		[DebuggerNonUserCode]
		public ZoneTaskClientTriggerReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneTaskClientTriggerReq(ZoneTaskClientTriggerReq other)
			: this()
		{
			taskConditionList_ = ((RepeatedField<TaskConditionBase>)(other.taskConditionList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneTaskClientTriggerReq Clone()
		{
			return new ZoneTaskClientTriggerReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneTaskClientTriggerReq)(this)).Equals((ZoneTaskClientTriggerReq)(other as ZoneTaskClientTriggerReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneTaskClientTriggerReq other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = (((RepeatedField<TaskConditionBase>)(taskConditionList_)).Equals((RepeatedField<TaskConditionBase>)(other.taskConditionList_)) ? 4 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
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
					num2 ^= taskConditionList_.GetHashCode();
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
				((RepeatedField<TaskConditionBase>)(taskConditionList_)).WriteTo(ref output, (FieldCodec<TaskConditionBase>)(_repeated_taskConditionList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<TaskConditionBase>)(taskConditionList_)).CalculateSize((FieldCodec<TaskConditionBase>)(_repeated_taskConditionList_codec));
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
		public void MergeFrom(ZoneTaskClientTriggerReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<TaskConditionBase>)(taskConditionList_)).Add((IEnumerable<TaskConditionBase>)(other.taskConditionList_));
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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 1);
						continue;
					case 1:
						((RepeatedField<TaskConditionBase>)(taskConditionList_)).AddEntriesFrom(ref input, (FieldCodec<TaskConditionBase>)(_repeated_taskConditionList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
