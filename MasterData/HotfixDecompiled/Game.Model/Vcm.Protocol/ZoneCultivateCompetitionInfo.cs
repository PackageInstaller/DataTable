namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCompetitionInfo : IMessage<ZoneCultivateCompetitionInfo>, IMessage, IEquatable<ZoneCultivateCompetitionInfo>, IDeepCloneable<ZoneCultivateCompetitionInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCompetitionInfo> _parser = new MessageParser<ZoneCultivateCompetitionInfo>(() => new ZoneCultivateCompetitionInfo());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleIdFieldNumber = 1;

		private int scheduleId_;

		public const int TaskListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCultivateCompetitionTaskInfo> _repeated_taskList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCultivateCompetitionTaskInfo>)(ZoneCultivateCompetitionTaskInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCompetitionTaskInfo> taskList_ = new RepeatedField<ZoneCultivateCompetitionTaskInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCompetitionInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCompetitionInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ScheduleId
		{
			get
			{
				return scheduleId_;
			}
			set
			{
				scheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCompetitionTaskInfo> TaskList => taskList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCompetitionInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCompetitionInfo(ZoneCultivateCompetitionInfo other)
			: this()
		{
			scheduleId_ = other.scheduleId_;
			taskList_ = ((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(other.taskList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCompetitionInfo Clone()
		{
			return new ZoneCultivateCompetitionInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCompetitionInfo)(this)).Equals((ZoneCultivateCompetitionInfo)(other as ZoneCultivateCompetitionInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCompetitionInfo other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((ZoneCultivateCompetitionInfo)(this)).ScheduleId != ((ZoneCultivateCompetitionInfo)(other)).ScheduleId) ? 0 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(taskList_)).Equals((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(other.taskList_))) ? 7 : 5);
					break;
				case 4:
					num = ((other == this) ? 3 : 6);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((ZoneCultivateCompetitionInfo)(this)).ScheduleId.GetHashCode();
					goto IL_008a;
				case 0:
					num2 = ExprUtility.Xor((num2), (taskList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateCompetitionInfo)(this)).ScheduleId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008a;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_008a:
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
						goto __obf_state_618_default;
			__obf_state_618_default:
				if (((ZoneCultivateCompetitionInfo)(this)).ScheduleId != 0)
				{
					goto __obf_state_618_0;
				}
				goto IL_001e;
			__obf_state_618_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCompetitionInfo)(this)).ScheduleId));
				goto IL_001e;
			__obf_state_618_2:
				((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(taskList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCompetitionTaskInfo>)(_repeated_taskList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_618_1;
				}
				return;
			__obf_state_618_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_618_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateCompetitionInfo)(this)).ScheduleId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0070;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(taskList_)).CalculateSize((FieldCodec<ZoneCultivateCompetitionTaskInfo>)(_repeated_taskList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCompetitionInfo)(this)).ScheduleId));
						goto IL_0070;
					}
					IL_0070:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCompetitionInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_619_default;
			__obf_state_619_default:
				if (((ZoneCultivateCompetitionInfo)(other)).ScheduleId != 0)
				{
					goto __obf_state_619_1;
				}
				goto IL_0030;
			__obf_state_619_1:
				((ZoneCultivateCompetitionInfo)(this)).ScheduleId = (((ZoneCultivateCompetitionInfo)(other)).ScheduleId);
				goto IL_0030;
			__obf_state_619_2:
				{
					((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(taskList_)).Add((IEnumerable<ZoneCultivateCompetitionTaskInfo>)(other.taskList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0030:
				goto __obf_state_619_2;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ZoneCultivateCompetitionInfo)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(taskList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCompetitionTaskInfo>)(_repeated_taskList_codec));
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)90) ? 5 : 3);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
