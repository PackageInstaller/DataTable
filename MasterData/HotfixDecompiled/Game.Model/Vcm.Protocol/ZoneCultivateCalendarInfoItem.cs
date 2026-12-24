namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCalendarInfoItem : IMessage<ZoneCultivateCalendarInfoItem>, IMessage, IEquatable<ZoneCultivateCalendarInfoItem>, IDeepCloneable<ZoneCultivateCalendarInfoItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCalendarInfoItem> _parser = new MessageParser<ZoneCultivateCalendarInfoItem>(() => new ZoneCultivateCalendarInfoItem());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleIdFieldNumber = 1;

		private int scheduleId_;

		public const int TypeFieldNumber = 2;

		private int type_;

		public const int WeatherFieldNumber = 3;

		private int weather_;

		public const int FestivalFieldNumber = 4;

		private int festival_;

		public const int DiaryIdFieldNumber = 5;

		private int diaryId_;

		public const int TaskListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCultivateCompetitionTaskInfo> _repeated_taskList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCultivateCompetitionTaskInfo>)(ZoneCultivateCompetitionTaskInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCompetitionTaskInfo> taskList_ = new RepeatedField<ZoneCultivateCompetitionTaskInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCalendarInfoItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[145];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCalendarInfoItem.Descriptor;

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
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Weather
		{
			get
			{
				return weather_;
			}
			set
			{
				weather_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Festival
		{
			get
			{
				return festival_;
			}
			set
			{
				festival_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DiaryId
		{
			get
			{
				return diaryId_;
			}
			set
			{
				diaryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCompetitionTaskInfo> TaskList => taskList_;

		[DebuggerNonUserCode]
		public ZoneCultivateCalendarInfoItem()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCalendarInfoItem(ZoneCultivateCalendarInfoItem other)
			: this()
		{
			scheduleId_ = other.scheduleId_;
			type_ = other.type_;
			weather_ = other.weather_;
			festival_ = other.festival_;
			diaryId_ = other.diaryId_;
			taskList_ = ((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(other.taskList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCalendarInfoItem Clone()
		{
			return new ZoneCultivateCalendarInfoItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCalendarInfoItem)(this)).Equals((ZoneCultivateCalendarInfoItem)(other as ZoneCultivateCalendarInfoItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCalendarInfoItem other)
		{
			int num = ((other == null) ? 5 : 9);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((((ZoneCultivateCalendarInfoItem)(this)).Type != ((ZoneCultivateCalendarInfoItem)(other)).Type) ? 4 : 1);
					break;
				case 15:
					num = (((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(taskList_)).Equals((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(other.taskList_)) ? 6 : 3);
					break;
				case 11:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 9:
					num = ((other != this) ? 2 : 13);
					break;
				case 13:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((((ZoneCultivateCalendarInfoItem)(this)).DiaryId == ((ZoneCultivateCalendarInfoItem)(other)).DiaryId) ? 15 : 14);
					break;
				case 2:
					num = ((((ZoneCultivateCalendarInfoItem)(this)).ScheduleId == ((ZoneCultivateCalendarInfoItem)(other)).ScheduleId) ? 10 : 12);
					break;
				case 1:
					num = ((((ZoneCultivateCalendarInfoItem)(this)).Weather == ((ZoneCultivateCalendarInfoItem)(other)).Weather) ? 7 : 11);
					break;
				case 14:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((ZoneCultivateCalendarInfoItem)(this)).Festival != ((ZoneCultivateCalendarInfoItem)(other)).Festival) ? 8 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCalendarInfoItem)(this)).Type.GetHashCode()));
					goto IL_011a;
				case 7:
					num2 ^= taskList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneCultivateCalendarInfoItem)(this)).ScheduleId.GetHashCode();
					goto IL_00c3;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					if (((ZoneCultivateCalendarInfoItem)(this)).DiaryId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0041;
				case 8:
					if (((ZoneCultivateCalendarInfoItem)(this)).Festival != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0166;
				case 2:
					if (((ZoneCultivateCalendarInfoItem)(this)).Weather != 0)
					{
						num = 4;
						continue;
					}
					goto IL_018e;
				default:
					num2 = 1;
					if (((ZoneCultivateCalendarInfoItem)(this)).ScheduleId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c3;
				case 4:
					num2 ^= ((ZoneCultivateCalendarInfoItem)(this)).Weather.GetHashCode();
					goto IL_018e;
				case 5:
					if (((ZoneCultivateCalendarInfoItem)(this)).Type != 0)
					{
						num = 0;
						continue;
					}
					goto IL_011a;
				case 9:
					num2 ^= ((ZoneCultivateCalendarInfoItem)(this)).DiaryId.GetHashCode();
					goto IL_0041;
				case 11:
					{
						num2 ^= ((ZoneCultivateCalendarInfoItem)(this)).Festival.GetHashCode();
						goto IL_0166;
					}
					IL_00c3:
					num = 5;
					continue;
					IL_018e:
					num = 8;
					continue;
					IL_011a:
					num = 2;
					continue;
					IL_0166:
					num = 10;
					continue;
					IL_0041:
					num = 7;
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
						goto __obf_state_823_default;
			__obf_state_823_7:
				if (((ZoneCultivateCalendarInfoItem)(this)).Festival != 0)
				{
					goto __obf_state_823_10;
				}
				goto IL_005b;
			__obf_state_823_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCalendarInfoItem)(this)).DiaryId));
				goto IL_0091;
			__obf_state_823_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCalendarInfoItem)(this)).ScheduleId));
				goto IL_0183;
			__obf_state_823_9:
				((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(taskList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCompetitionTaskInfo>)(_repeated_taskList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_823_11;
				}
				return;
			__obf_state_823_2:
				if (((ZoneCultivateCalendarInfoItem)(this)).DiaryId != 0)
				{
					goto __obf_state_823_3;
				}
				goto IL_0091;
			__obf_state_823_8:
				if (((ZoneCultivateCalendarInfoItem)(this)).Type != 0)
				{
					goto __obf_state_823_0;
				}
				goto IL_0145;
			__obf_state_823_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCalendarInfoItem)(this)).Type));
				goto IL_0145;
			__obf_state_823_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCalendarInfoItem)(this)).Weather));
				goto IL_013a;
			__obf_state_823_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_823_5:
				if (((ZoneCultivateCalendarInfoItem)(this)).Weather != 0)
				{
					goto __obf_state_823_1;
				}
				goto IL_013a;
			__obf_state_823_default:
				if (((ZoneCultivateCalendarInfoItem)(this)).ScheduleId != 0)
				{
					goto __obf_state_823_6;
				}
				goto IL_0183;
			__obf_state_823_10:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCalendarInfoItem)(this)).Festival));
					goto IL_005b;
				}
			IL_0183:
				goto __obf_state_823_8;
			IL_013a:
				goto __obf_state_823_7;
			IL_0091:
				goto __obf_state_823_9;
			IL_0145:
				goto __obf_state_823_5;
			IL_005b:
				goto __obf_state_823_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCalendarInfoItem)(this)).Weather));
					goto IL_013e;
				case 2:
					num2 += ((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(taskList_)).CalculateSize((FieldCodec<ZoneCultivateCompetitionTaskInfo>)(_repeated_taskList_codec));
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCalendarInfoItem)(this)).Type))));
					goto IL_00fc;
				case 10:
					if (((ZoneCultivateCalendarInfoItem)(this)).DiaryId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0191;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCalendarInfoItem)(this)).ScheduleId));
					goto IL_0149;
				case 1:
					if (((ZoneCultivateCalendarInfoItem)(this)).Weather != 0)
					{
						num = 4;
						continue;
					}
					goto IL_013e;
				case 7:
					if (((ZoneCultivateCalendarInfoItem)(this)).Type != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00fc;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((ZoneCultivateCalendarInfoItem)(this)).Festival != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0154;
				default:
					num2 = 0;
					if (((ZoneCultivateCalendarInfoItem)(this)).ScheduleId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0149;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateCalendarInfoItem)(this)).Festival))));
					goto IL_0154;
				case 9:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCalendarInfoItem)(this)).DiaryId));
						goto IL_0191;
					}
					IL_00fc:
					num = 1;
					continue;
					IL_0154:
					num = 10;
					continue;
					IL_013e:
					num = 0;
					continue;
					IL_0149:
					num = 7;
					continue;
					IL_0191:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCalendarInfoItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_824_default;
			__obf_state_824_default:
				if (((ZoneCultivateCalendarInfoItem)(other)).ScheduleId != 0)
				{
					goto __obf_state_824_3;
				}
				goto IL_0158;
			__obf_state_824_9:
				if (((ZoneCultivateCalendarInfoItem)(other)).Festival != 0)
				{
					goto __obf_state_824_4;
				}
				goto IL_014d;
			__obf_state_824_6:
				((ZoneCultivateCalendarInfoItem)(this)).DiaryId = (((ZoneCultivateCalendarInfoItem)(other)).DiaryId);
				goto IL_00ea;
			__obf_state_824_10:
				if (((ZoneCultivateCalendarInfoItem)(other)).Type != 0)
				{
					goto __obf_state_824_5;
				}
				goto IL_0164;
			__obf_state_824_1:
				if (((ZoneCultivateCalendarInfoItem)(other)).Weather != 0)
				{
					goto __obf_state_824_8;
				}
				goto IL_003f;
			__obf_state_824_5:
				((ZoneCultivateCalendarInfoItem)(this)).Type = (((ZoneCultivateCalendarInfoItem)(other)).Type);
				goto IL_0164;
			__obf_state_824_3:
				((ZoneCultivateCalendarInfoItem)(this)).ScheduleId = (((ZoneCultivateCalendarInfoItem)(other)).ScheduleId);
				goto IL_0158;
			__obf_state_824_0:
				if (((ZoneCultivateCalendarInfoItem)(other)).DiaryId != 0)
				{
					goto __obf_state_824_6;
				}
				goto IL_00ea;
			__obf_state_824_8:
				((ZoneCultivateCalendarInfoItem)(this)).Weather = (((ZoneCultivateCalendarInfoItem)(other)).Weather);
				goto IL_003f;
			__obf_state_824_4:
				((ZoneCultivateCalendarInfoItem)(this)).Festival = (((ZoneCultivateCalendarInfoItem)(other)).Festival);
				goto IL_014d;
			__obf_state_824_2:
				{
					((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(taskList_)).Add((IEnumerable<ZoneCultivateCompetitionTaskInfo>)(other.taskList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0158:
				goto __obf_state_824_10;
			IL_014d:
				goto __obf_state_824_0;
			IL_003f:
				goto __obf_state_824_9;
			IL_0164:
				goto __obf_state_824_1;
			IL_00ea:
				goto __obf_state_824_2;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 9:
						num = ((num2 == (uint)8) ? 5 : 12);
						continue;
					case 5:
						((ZoneCultivateCalendarInfoItem)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((RepeatedField<ZoneCultivateCompetitionTaskInfo>)(taskList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCompetitionTaskInfo>)(_repeated_taskList_codec));
						break;
					case 7:
						((ZoneCultivateCalendarInfoItem)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 != (uint)16) ? 14 : 7);
						continue;
					case 14:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_0189;
						}
						num = 10;
						continue;
					case 0:
						if (num2 == (uint)90)
						{
							num = 4;
							continue;
						}
						goto IL_0189;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 10:
						((ZoneCultivateCalendarInfoItem)(this)).Weather = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)(40)) ? 8 : 0);
						continue;
					case 6:
						((ZoneCultivateCalendarInfoItem)(this)).Festival = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((ZoneCultivateCalendarInfoItem)(this)).DiaryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)32) ? 6 : 1);
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 9);
						continue;
					case 13:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0189:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
