namespace Vcm.Protocol
{
	public sealed class ZoneCultivateHistoryInfo : IMessage<ZoneCultivateHistoryInfo>, IMessage, IEquatable<ZoneCultivateHistoryInfo>, IDeepCloneable<ZoneCultivateHistoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateHistoryInfo> _parser = new MessageParser<ZoneCultivateHistoryInfo>(() => new ZoneCultivateHistoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleHistoryListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateScheduleHistoryInfo> _repeated_scheduleHistoryList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivateScheduleHistoryInfo>)(ZoneCultivateScheduleHistoryInfo.Parser));

		private readonly RepeatedField<ZoneCultivateScheduleHistoryInfo> scheduleHistoryList_ = new RepeatedField<ZoneCultivateScheduleHistoryInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateHistoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[25];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateHistoryInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateScheduleHistoryInfo> ScheduleHistoryList => scheduleHistoryList_;

		[DebuggerNonUserCode]
		public ZoneCultivateHistoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateHistoryInfo(ZoneCultivateHistoryInfo other)
			: this()
		{
			scheduleHistoryList_ = ((RepeatedField<ZoneCultivateScheduleHistoryInfo>)(other.scheduleHistoryList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateHistoryInfo Clone()
		{
			return new ZoneCultivateHistoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateHistoryInfo)(this)).Equals((ZoneCultivateHistoryInfo)(other as ZoneCultivateHistoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateHistoryInfo other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((RepeatedField<ZoneCultivateScheduleHistoryInfo>)(scheduleHistoryList_)).Equals((RepeatedField<ZoneCultivateScheduleHistoryInfo>)(other.scheduleHistoryList_)) ? 2 : 4);
					break;
				case 3:
					num = ((other != this) ? 1 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (scheduleHistoryList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0064:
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
				((RepeatedField<ZoneCultivateScheduleHistoryInfo>)(scheduleHistoryList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateScheduleHistoryInfo>)(_repeated_scheduleHistoryList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateScheduleHistoryInfo>)(scheduleHistoryList_)).CalculateSize((FieldCodec<ZoneCultivateScheduleHistoryInfo>)(_repeated_scheduleHistoryList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateHistoryInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateScheduleHistoryInfo>)(scheduleHistoryList_)).Add((IEnumerable<ZoneCultivateScheduleHistoryInfo>)(other.scheduleHistoryList_));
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
						num = 0;
						continue;
					case 3:
						((RepeatedField<ZoneCultivateScheduleHistoryInfo>)(scheduleHistoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateScheduleHistoryInfo>)(_repeated_scheduleHistoryList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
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
