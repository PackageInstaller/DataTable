namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNotifyCompetitionInfo : IMessage<ZoneCultivateNotifyCompetitionInfo>, IMessage, IEquatable<ZoneCultivateNotifyCompetitionInfo>, IDeepCloneable<ZoneCultivateNotifyCompetitionInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNotifyCompetitionInfo> _parser = new MessageParser<ZoneCultivateNotifyCompetitionInfo>(() => new ZoneCultivateNotifyCompetitionInfo());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleCompetitionListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCultivateCompetitionInfo> _repeated_scheduleCompetitionList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCultivateCompetitionInfo>)(ZoneCultivateCompetitionInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCompetitionInfo> scheduleCompetitionList_ = new RepeatedField<ZoneCultivateCompetitionInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNotifyCompetitionInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[71];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNotifyCompetitionInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCompetitionInfo> ScheduleCompetitionList => scheduleCompetitionList_;

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCompetitionInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCompetitionInfo(ZoneCultivateNotifyCompetitionInfo other)
			: this()
		{
			scheduleCompetitionList_ = ((RepeatedField<ZoneCultivateCompetitionInfo>)(other.scheduleCompetitionList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCompetitionInfo Clone()
		{
			return new ZoneCultivateNotifyCompetitionInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNotifyCompetitionInfo)(this)).Equals((ZoneCultivateNotifyCompetitionInfo)(other as ZoneCultivateNotifyCompetitionInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNotifyCompetitionInfo other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 1 : 5);
					break;
				case 5:
					num = (((RepeatedField<ZoneCultivateCompetitionInfo>)(scheduleCompetitionList_)).Equals((RepeatedField<ZoneCultivateCompetitionInfo>)(other.scheduleCompetitionList_)) ? 2 : 0);
					break;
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= scheduleCompetitionList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0052;
					}
					break;
				}
				break;
				IL_0052:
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
				((RepeatedField<ZoneCultivateCompetitionInfo>)(scheduleCompetitionList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCompetitionInfo>)(_repeated_scheduleCompetitionList_codec));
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
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateCompetitionInfo>)(scheduleCompetitionList_)).CalculateSize((FieldCodec<ZoneCultivateCompetitionInfo>)(_repeated_scheduleCompetitionList_codec))));
					if (_unknownFields != null)
					{
						goto IL_007c;
					}
					break;
				}
				break;
				IL_007c:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNotifyCompetitionInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateCompetitionInfo>)(scheduleCompetitionList_)).Add((IEnumerable<ZoneCultivateCompetitionInfo>)(other.scheduleCompetitionList_));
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
					case 3:
						((RepeatedField<ZoneCultivateCompetitionInfo>)(scheduleCompetitionList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCompetitionInfo>)(_repeated_scheduleCompetitionList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)90) ? 1 : 3);
						continue;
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
