namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePlotStoryInfoMsg : IMessage<ZoneCultivatePlotStoryInfoMsg>, IMessage, IEquatable<ZoneCultivatePlotStoryInfoMsg>, IDeepCloneable<ZoneCultivatePlotStoryInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePlotStoryInfoMsg> _parser = new MessageParser<ZoneCultivatePlotStoryInfoMsg>(() => new ZoneCultivatePlotStoryInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int LogicIdFieldNumber = 1;

		private int logicId_;

		public const int CompletedFieldNumber = 2;

		private bool completed_;

		public const int ExpandFieldNumber = 3;

		private bool expand_;

		public const int InstanceIdFieldNumber = 4;

		private int instanceId_;

		public const int ScheduleTypeFieldNumber = 5;

		private int scheduleType_;

		public const int BubbleRowIdFieldNumber = 6;

		private int bubbleRowId_;

		public const int BubblePoolIdFieldNumber = 7;

		private int bubblePoolId_;

		public const int HealthInviteSpecialFieldNumber = 8;

		private int healthInviteSpecial_;

		public const int IpIdListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_ipIdList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> ipIdList_ = new RepeatedField<int>();

		public const int StoryInfoListFieldNumber = 12;

		private static readonly FieldCodec<ZoneCultivateOneStoryInfoMsg> _repeated_storyInfoList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<ZoneCultivateOneStoryInfoMsg>)(ZoneCultivateOneStoryInfoMsg.Parser));

		private readonly RepeatedField<ZoneCultivateOneStoryInfoMsg> storyInfoList_ = new RepeatedField<ZoneCultivateOneStoryInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePlotStoryInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[537900291 ^ 0x200FB563];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePlotStoryInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int LogicId
		{
			get
			{
				return logicId_;
			}
			set
			{
				logicId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool Completed
		{
			get
			{
				return completed_;
			}
			set
			{
				completed_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool Expand
		{
			get
			{
				return expand_;
			}
			set
			{
				expand_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InstanceId
		{
			get
			{
				return instanceId_;
			}
			set
			{
				instanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BubbleRowId
		{
			get
			{
				return bubbleRowId_;
			}
			set
			{
				bubbleRowId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BubblePoolId
		{
			get
			{
				return bubblePoolId_;
			}
			set
			{
				bubblePoolId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int HealthInviteSpecial
		{
			get
			{
				return healthInviteSpecial_;
			}
			set
			{
				healthInviteSpecial_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> IpIdList => ipIdList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateOneStoryInfoMsg> StoryInfoList => storyInfoList_;

		[DebuggerNonUserCode]
		public ZoneCultivatePlotStoryInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotStoryInfoMsg(ZoneCultivatePlotStoryInfoMsg other)
			: this()
		{
			logicId_ = other.logicId_;
			completed_ = other.completed_;
			expand_ = other.expand_;
			instanceId_ = other.instanceId_;
			scheduleType_ = other.scheduleType_;
			bubbleRowId_ = other.bubbleRowId_;
			bubblePoolId_ = other.bubblePoolId_;
			healthInviteSpecial_ = other.healthInviteSpecial_;
			ipIdList_ = ((RepeatedField<int>)(other.ipIdList_)).Clone();
			storyInfoList_ = ((RepeatedField<ZoneCultivateOneStoryInfoMsg>)(other.storyInfoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotStoryInfoMsg Clone()
		{
			return new ZoneCultivatePlotStoryInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePlotStoryInfoMsg)(this)).Equals((ZoneCultivatePlotStoryInfoMsg)(other as ZoneCultivatePlotStoryInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePlotStoryInfoMsg other)
		{
			int num = ((other != null) ? 5 : 15);
			while (true)
			{
				switch (num)
				{
				case 13:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((ZoneCultivatePlotStoryInfoMsg)(this)).ScheduleType != ((ZoneCultivatePlotStoryInfoMsg)(other)).ScheduleType) ? 19 : 21);
					break;
				case 5:
					num = ((other == this) ? 23 : 6);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((ZoneCultivatePlotStoryInfoMsg)(this)).InstanceId == ((ZoneCultivatePlotStoryInfoMsg)(other)).InstanceId) ? 8 : 4);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = ((((ZoneCultivatePlotStoryInfoMsg)(this)).Completed != ((ZoneCultivatePlotStoryInfoMsg)(other)).Completed) ? 7 : 12);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneCultivatePlotStoryInfoMsg)(this)).LogicId == ((ZoneCultivatePlotStoryInfoMsg)(other)).LogicId) ? 18 : 14);
					break;
				case 20:
					num = (((RepeatedField<int>)(ipIdList_)).Equals((RepeatedField<int>)(other.ipIdList_)) ? 0 : 2);
					break;
				case 0:
					num = (((RepeatedField<ZoneCultivateOneStoryInfoMsg>)(storyInfoList_)).Equals((RepeatedField<ZoneCultivateOneStoryInfoMsg>)(other.storyInfoList_)) ? 11 : 16);
					break;
				case 22:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivatePlotStoryInfoMsg)(this)).HealthInviteSpecial != ((ZoneCultivatePlotStoryInfoMsg)(other)).HealthInviteSpecial) ? 17 : 20);
					break;
				case 12:
					num = ((((ZoneCultivatePlotStoryInfoMsg)(this)).Expand != ((ZoneCultivatePlotStoryInfoMsg)(other)).Expand) ? 10 : 9);
					break;
				case 23:
					return (byte)(1) != 0;
				case 17:
					return (byte)(0) != 0;
				case 21:
					num = ((((ZoneCultivatePlotStoryInfoMsg)(this)).BubbleRowId != ((ZoneCultivatePlotStoryInfoMsg)(other)).BubbleRowId) ? 13 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneCultivatePlotStoryInfoMsg)(this)).BubblePoolId != ((ZoneCultivatePlotStoryInfoMsg)(other)).BubblePoolId) ? 22 : 1);
					break;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotStoryInfoMsg)(this)).InstanceId.GetHashCode()));
					goto IL_00e5;
				case 6:
					num2 ^= ((ZoneCultivatePlotStoryInfoMsg)(this)).BubblePoolId.GetHashCode();
					goto IL_0061;
				case 0:
					num2 ^= ((ZoneCultivatePlotStoryInfoMsg)(this)).LogicId.GetHashCode();
					goto IL_02bb;
				case 12:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).ScheduleType != 0)
					{
						num = 16;
						continue;
					}
					goto IL_00fb;
				case 7:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).HealthInviteSpecial != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01d6;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).LogicId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02bb;
				case 11:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).BubblePoolId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0061;
				case 15:
					num2 ^= ((ZoneCultivatePlotStoryInfoMsg)(this)).Completed.GetHashCode();
					goto IL_00bd;
				case 14:
					num2 ^= ((ZoneCultivatePlotStoryInfoMsg)(this)).Expand.GetHashCode();
					goto IL_01e1;
				case 10:
					num2 ^= ((ZoneCultivatePlotStoryInfoMsg)(this)).BubbleRowId.GetHashCode();
					goto IL_0106;
				case 1:
					num2 ^= ipIdList_.GetHashCode();
					num2 ^= storyInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotStoryInfoMsg)(this)).HealthInviteSpecial.GetHashCode()));
					goto IL_01d6;
				case 4:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).InstanceId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00e5;
				case 17:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).Expand)
					{
						num = 14;
						continue;
					}
					goto IL_01e1;
				case 2:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).BubbleRowId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0106;
				case 9:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).Completed)
					{
						num = 15;
						continue;
					}
					goto IL_00bd;
				case 16:
					{
						num2 ^= ((ZoneCultivatePlotStoryInfoMsg)(this)).ScheduleType.GetHashCode();
						goto IL_00fb;
					}
					IL_00e5:
					num = 12;
					continue;
					IL_00fb:
					num = 2;
					continue;
					IL_02bb:
					num = 5;
					continue;
					IL_0106:
					num = 11;
					continue;
					IL_01e1:
					num = 4;
					continue;
					IL_00bd:
					num = 17;
					continue;
					IL_0061:
					num = 7;
					continue;
					IL_01d6:
					num = 1;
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
						goto __obf_state_750_default;
			__obf_state_750_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivatePlotStoryInfoMsg)(this)).Completed ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0213;
			__obf_state_750_16:
				if (((ZoneCultivatePlotStoryInfoMsg)(this)).Expand)
				{
					goto __obf_state_750_13;
				}
				goto IL_026c;
			__obf_state_750_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotStoryInfoMsg)(this)).BubbleRowId));
				goto IL_01fd;
			__obf_state_750_9:
				if (((ZoneCultivatePlotStoryInfoMsg)(this)).InstanceId != 0)
				{
					goto __obf_state_750_2;
				}
				goto IL_01c6;
			__obf_state_750_10:
				if (((ZoneCultivatePlotStoryInfoMsg)(this)).HealthInviteSpecial != 0)
				{
					goto __obf_state_750_14;
				}
				goto IL_0084;
			__obf_state_750_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_750_5:
				if (((ZoneCultivatePlotStoryInfoMsg)(this)).BubblePoolId != 0)
				{
					goto __obf_state_750_7;
				}
				goto IL_0167;
			__obf_state_750_11:
				if (((ZoneCultivatePlotStoryInfoMsg)(this)).ScheduleType != 0)
				{
					goto __obf_state_750_3;
				}
				goto IL_01dc;
			__obf_state_750_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotStoryInfoMsg)(this)).InstanceId));
				goto IL_01c6;
			__obf_state_750_12:
				if (((ZoneCultivatePlotStoryInfoMsg)(this)).Completed)
				{
					goto __obf_state_750_15;
				}
				goto IL_0213;
			__obf_state_750_8:
				if (((ZoneCultivatePlotStoryInfoMsg)(this)).BubbleRowId != 0)
				{
					goto __obf_state_750_6;
				}
				goto IL_01fd;
			__obf_state_750_default:
				if (((ZoneCultivatePlotStoryInfoMsg)(this)).LogicId != 0)
				{
					goto __obf_state_750_4;
				}
				goto IL_01f2;
			__obf_state_750_0:
				((RepeatedField<int>)(ipIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_ipIdList_codec));
				((RepeatedField<ZoneCultivateOneStoryInfoMsg>)(storyInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateOneStoryInfoMsg>)(_repeated_storyInfoList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_750_1;
				}
				return;
			__obf_state_750_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotStoryInfoMsg)(this)).HealthInviteSpecial));
				goto IL_0084;
			__obf_state_750_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotStoryInfoMsg)(this)).ScheduleType));
				goto IL_01dc;
			__obf_state_750_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotStoryInfoMsg)(this)).LogicId));
				goto IL_01f2;
			__obf_state_750_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivatePlotStoryInfoMsg)(this)).Expand ? ((byte)1) : ((byte)0))) != 0);
				goto IL_026c;
			__obf_state_750_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePlotStoryInfoMsg)(this)).BubblePoolId));
					goto IL_0167;
				}
			IL_01c6:
				goto __obf_state_750_11;
			IL_01f2:
				goto __obf_state_750_12;
			IL_01fd:
				goto __obf_state_750_5;
			IL_01dc:
				goto __obf_state_750_8;
			IL_0213:
				goto __obf_state_750_16;
			IL_0167:
				goto __obf_state_750_10;
			IL_026c:
				goto __obf_state_750_9;
			IL_0084:
				goto __obf_state_750_0;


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
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotStoryInfoMsg)(this)).ScheduleType))));
					goto IL_030d;
				case 0:
					num2 += ((RepeatedField<int>)(ipIdList_)).CalculateSize((FieldCodec<int>)(_repeated_ipIdList_codec));
					num2 += ((RepeatedField<ZoneCultivateOneStoryInfoMsg>)(storyInfoList_)).CalculateSize((FieldCodec<ZoneCultivateOneStoryInfoMsg>)(_repeated_storyInfoList_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotStoryInfoMsg)(this)).HealthInviteSpecial));
					goto IL_025a;
				case 7:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).HealthInviteSpecial != 0)
					{
						num = 15;
						continue;
					}
					goto IL_025a;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotStoryInfoMsg)(this)).LogicId));
					goto IL_0214;
				case 2:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_022a;
				case 3:
					num2 += 2;
					goto IL_00d6;
				default:
					num2 = 0;
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).LogicId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0214;
				case 9:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).InstanceId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0235;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 17:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).Completed)
					{
						num = 3;
						continue;
					}
					goto IL_00d6;
				case 11:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).ScheduleType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_030d;
				case 10:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).Expand)
					{
						num = 2;
						continue;
					}
					goto IL_022a;
				case 12:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).BubblePoolId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00cb;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotStoryInfoMsg)(this)).BubbleRowId))));
					goto IL_0265;
				case 8:
					if (((ZoneCultivatePlotStoryInfoMsg)(this)).BubbleRowId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0265;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotStoryInfoMsg)(this)).InstanceId));
					goto IL_0235;
				case 13:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivatePlotStoryInfoMsg)(this)).BubblePoolId))));
						goto IL_00cb;
					}
					IL_0214:
					num = 17;
					continue;
					IL_0265:
					num = 12;
					continue;
					IL_00cb:
					num = 7;
					continue;
					IL_025a:
					num = 0;
					continue;
					IL_0235:
					num = 11;
					continue;
					IL_030d:
					num = 8;
					continue;
					IL_00d6:
					num = 10;
					continue;
					IL_022a:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePlotStoryInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_751_default;
			__obf_state_751_14:
				((ZoneCultivatePlotStoryInfoMsg)(this)).HealthInviteSpecial = (((ZoneCultivatePlotStoryInfoMsg)(other)).HealthInviteSpecial);
				goto IL_01e8;
			__obf_state_751_0:
				if (((ZoneCultivatePlotStoryInfoMsg)(other)).HealthInviteSpecial != 0)
				{
					goto __obf_state_751_14;
				}
				goto IL_01e8;
			__obf_state_751_12:
				if (((ZoneCultivatePlotStoryInfoMsg)(other)).InstanceId != 0)
				{
					goto __obf_state_751_7;
				}
				goto IL_024f;
			__obf_state_751_4:
				((ZoneCultivatePlotStoryInfoMsg)(this)).BubblePoolId = (((ZoneCultivatePlotStoryInfoMsg)(other)).BubblePoolId);
				goto IL_025a;
			__obf_state_751_13:
				if (((ZoneCultivatePlotStoryInfoMsg)(other)).BubbleRowId != 0)
				{
					goto __obf_state_751_3;
				}
				goto IL_00ee;
			__obf_state_751_3:
				((ZoneCultivatePlotStoryInfoMsg)(this)).BubbleRowId = (((ZoneCultivatePlotStoryInfoMsg)(other)).BubbleRowId);
				goto IL_00ee;
			__obf_state_751_5:
				if (((ZoneCultivatePlotStoryInfoMsg)(other)).Completed)
				{
					goto __obf_state_751_9;
				}
				goto IL_0104;
			__obf_state_751_6:
				((ZoneCultivatePlotStoryInfoMsg)(this)).ScheduleType = (((ZoneCultivatePlotStoryInfoMsg)(other)).ScheduleType);
				goto IL_0194;
			__obf_state_751_7:
				((ZoneCultivatePlotStoryInfoMsg)(this)).InstanceId = (((ZoneCultivatePlotStoryInfoMsg)(other)).InstanceId);
				goto IL_024f;
			__obf_state_751_10:
				if (((ZoneCultivatePlotStoryInfoMsg)(other)).ScheduleType != 0)
				{
					goto __obf_state_751_6;
				}
				goto IL_0194;
			__obf_state_751_11:
				if (((ZoneCultivatePlotStoryInfoMsg)(other)).Expand)
				{
					goto __obf_state_751_2;
				}
				goto IL_00c8;
			__obf_state_751_default:
				if (((ZoneCultivatePlotStoryInfoMsg)(other)).LogicId != 0)
				{
					goto __obf_state_751_15;
				}
				goto IL_01dd;
			__obf_state_751_9:
				((ZoneCultivatePlotStoryInfoMsg)(this)).Completed = ((((ZoneCultivatePlotStoryInfoMsg)(other)).Completed ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0104;
			__obf_state_751_8:
				if (((ZoneCultivatePlotStoryInfoMsg)(other)).BubblePoolId != 0)
				{
					goto __obf_state_751_4;
				}
				goto IL_025a;
			__obf_state_751_15:
				((ZoneCultivatePlotStoryInfoMsg)(this)).LogicId = (((ZoneCultivatePlotStoryInfoMsg)(other)).LogicId);
				goto IL_01dd;
			__obf_state_751_2:
				((ZoneCultivatePlotStoryInfoMsg)(this)).Expand = ((((ZoneCultivatePlotStoryInfoMsg)(other)).Expand ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00c8;
			__obf_state_751_1:
				{
					((RepeatedField<int>)(ipIdList_)).Add((IEnumerable<int>)(other.ipIdList_));
					((RepeatedField<ZoneCultivateOneStoryInfoMsg>)(storyInfoList_)).Add((IEnumerable<ZoneCultivateOneStoryInfoMsg>)(other.storyInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_025a:
				goto __obf_state_751_0;
			IL_01dd:
				goto __obf_state_751_5;
			IL_00c8:
				goto __obf_state_751_12;
			IL_024f:
				goto __obf_state_751_10;
			IL_0194:
				goto __obf_state_751_13;
			IL_0104:
				goto __obf_state_751_11;
			IL_01e8:
				goto __obf_state_751_1;
			IL_00ee:
				goto __obf_state_751_8;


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
				int num = 14;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 <= (uint)64) ? 23 : 7);
						continue;
					case 18:
						((ZoneCultivatePlotStoryInfoMsg)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_0165;
						}
						num = 18;
						continue;
					case 13:
						if (num2 != (uint)90)
						{
							num = 8;
							continue;
						}
						goto IL_03ca;
					case 15:
						((ZoneCultivatePlotStoryInfoMsg)(this)).Expand = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 11:
						num = ((num2 != (uint)56) ? 9 : 24);
						continue;
					case 25:
						num = ((num2 != (uint)(24)) ? 3 : 15);
						continue;
					case 17:
						((ZoneCultivatePlotStoryInfoMsg)(this)).Completed = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 8:
						if (num2 != (uint)98)
						{
							goto IL_0165;
						}
						num = 5;
						continue;
					case 24:
						((ZoneCultivatePlotStoryInfoMsg)(this)).BubblePoolId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)64)
						{
							goto IL_0165;
						}
						num = 4;
						continue;
					case 0:
						((RepeatedField<int>)(ipIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_ipIdList_codec));
						break;
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_0165;
						}
						num = 17;
						continue;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 4:
						((ZoneCultivatePlotStoryInfoMsg)(this)).HealthInviteSpecial = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)ExprUtility.Add((878968331), (-878968291))) ? 1 : 19);
						continue;
					case 5:
						((RepeatedField<ZoneCultivateOneStoryInfoMsg>)(storyInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateOneStoryInfoMsg>)(_repeated_storyInfoList_codec));
						break;
					case 16:
						((ZoneCultivatePlotStoryInfoMsg)(this)).LogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						((ZoneCultivatePlotStoryInfoMsg)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 == (uint)8) ? 16 : 6);
						continue;
					case 3:
						num = ((num2 == (uint)32) ? 22 : 21);
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 19:
						num = ((num2 > (uint)16) ? 25 : 20);
						continue;
					case 2:
						((ZoneCultivatePlotStoryInfoMsg)(this)).BubbleRowId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 2 : 11);
						continue;
					case 7:
						{
							if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
							{
								num = 13;
								continue;
							}
							goto IL_03ca;
						}
						IL_03ca:
						num = 0;
						continue;
						IL_0165:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
