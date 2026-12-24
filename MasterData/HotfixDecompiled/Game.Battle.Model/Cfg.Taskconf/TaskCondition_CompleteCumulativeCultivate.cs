namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CompleteCumulativeCultivate : IMessage<TaskCondition_CompleteCumulativeCultivate>, IMessage, IEquatable<TaskCondition_CompleteCumulativeCultivate>, IDeepCloneable<TaskCondition_CompleteCumulativeCultivate>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CompleteCumulativeCultivate> _parser = new MessageParser<TaskCondition_CompleteCumulativeCultivate>(() => new TaskCondition_CompleteCumulativeCultivate());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ScheduleTypeFieldNumber = 2;

		private int scheduleType_;

		public const int ScheduleSubIDFieldNumber = 3;

		private int scheduleSubID_;

		public const int FinishNumFieldNumber = 4;

		private int finishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CompleteCumulativeCultivate> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((-253563510), (253563575))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CompleteCumulativeCultivate.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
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
		public int ScheduleSubID
		{
			get
			{
				return scheduleSubID_;
			}
			set
			{
				scheduleSubID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinishNum
		{
			get
			{
				return finishNum_;
			}
			set
			{
				finishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteCumulativeCultivate()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteCumulativeCultivate(TaskCondition_CompleteCumulativeCultivate other)
			: this()
		{
			scriptID_ = other.scriptID_;
			scheduleType_ = other.scheduleType_;
			scheduleSubID_ = other.scheduleSubID_;
			finishNum_ = other.finishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteCumulativeCultivate Clone()
		{
			return new TaskCondition_CompleteCumulativeCultivate(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CompleteCumulativeCultivate)(this)).Equals((TaskCondition_CompleteCumulativeCultivate)(other as TaskCondition_CompleteCumulativeCultivate));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CompleteCumulativeCultivate other)
		{
			int num = ((other != null) ? 10 : 1);
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleType != ((TaskCondition_CompleteCumulativeCultivate)(other)).ScheduleType) ? 2 : 9);
					break;
				case 9:
					num = ((((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleSubID != ((TaskCondition_CompleteCumulativeCultivate)(other)).ScheduleSubID) ? 5 : 3);
					break;
				case 3:
					num = ((((TaskCondition_CompleteCumulativeCultivate)(this)).FinishNum == ((TaskCondition_CompleteCumulativeCultivate)(other)).FinishNum) ? 6 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((TaskCondition_CompleteCumulativeCultivate)(this)).ScriptID != ((TaskCondition_CompleteCumulativeCultivate)(other)).ScriptID) ? 7 : 11);
					break;
				case 8:
					return (byte)(1) != 0;
				case 10:
					num = ((other != this) ? 4 : 8);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 0:
					if (((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleSubID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_016b;
				case 4:
					num2 ^= ((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleType.GetHashCode();
					goto IL_0176;
				case 1:
					num2 ^= ((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleSubID.GetHashCode();
					goto IL_016b;
				case 8:
					if (((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0176;
				default:
					num2 = 1;
					if (((TaskCondition_CompleteCumulativeCultivate)(this)).ScriptID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0046;
				case 2:
					num2 ^= ((TaskCondition_CompleteCumulativeCultivate)(this)).FinishNum.GetHashCode();
					goto IL_00f5;
				case 7:
					num2 ^= ((TaskCondition_CompleteCumulativeCultivate)(this)).ScriptID.GetHashCode();
					goto IL_0046;
				case 3:
					if (((TaskCondition_CompleteCumulativeCultivate)(this)).FinishNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f5;
				case 9:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00f5:
					num = 5;
					continue;
					IL_0046:
					num = 8;
					continue;
					IL_016b:
					num = 3;
					continue;
					IL_0176:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					return;
				case 4:
					if (((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a2;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleSubID));
					goto IL_0039;
				case 9:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteCumulativeCultivate)(this)).ScriptID));
					break;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleType));
					goto IL_00a2;
				case 6:
					if (((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleSubID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 8:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteCumulativeCultivate)(this)).FinishNum));
					goto IL_0166;
				case 5:
					if (((TaskCondition_CompleteCumulativeCultivate)(this)).FinishNum != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0166;
				default:
					{
						if (((TaskCondition_CompleteCumulativeCultivate)(this)).ScriptID != 0)
						{
							num = 7;
							continue;
						}
						break;
					}
					IL_0166:
					num = 2;
					continue;
					IL_00a2:
					num = 6;
					continue;
					IL_0039:
					num = 5;
					continue;
				}
				num = 4;
			}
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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 6:
					if (((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0138;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteCumulativeCultivate)(this)).FinishNum));
					goto IL_00a1;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleType))));
					goto IL_0138;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleSubID));
					goto IL_01b7;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteCumulativeCultivate)(this)).ScriptID));
					goto IL_0039;
				case 8:
					if (((TaskCondition_CompleteCumulativeCultivate)(this)).FinishNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a1;
				case 1:
					if (((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleSubID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01b7;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((TaskCondition_CompleteCumulativeCultivate)(this)).ScriptID != 0)
						{
							num = 9;
							continue;
						}
						goto IL_0039;
					}
					IL_0138:
					num = 1;
					continue;
					IL_0039:
					num = 6;
					continue;
					IL_01b7:
					num = 8;
					continue;
					IL_00a1:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CompleteCumulativeCultivate other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_160_default;
			__obf_state_160_3:
				if (((TaskCondition_CompleteCumulativeCultivate)(other)).FinishNum != 0)
				{
					goto __obf_state_160_4;
				}
				goto IL_003a;
			__obf_state_160_7:
				((TaskCondition_CompleteCumulativeCultivate)(this)).ScriptID = (((TaskCondition_CompleteCumulativeCultivate)(other)).ScriptID);
				goto IL_0082;
			__obf_state_160_2:
				if (((TaskCondition_CompleteCumulativeCultivate)(other)).ScheduleType != 0)
				{
					goto __obf_state_160_1;
				}
				goto IL_008a;
			__obf_state_160_0:
				if (((TaskCondition_CompleteCumulativeCultivate)(other)).ScheduleSubID != 0)
				{
					goto __obf_state_160_5;
				}
				goto IL_0052;
			__obf_state_160_4:
				((TaskCondition_CompleteCumulativeCultivate)(this)).FinishNum = (((TaskCondition_CompleteCumulativeCultivate)(other)).FinishNum);
				goto IL_003a;
			__obf_state_160_default:
				if (((TaskCondition_CompleteCumulativeCultivate)(other)).ScriptID != 0)
				{
					goto __obf_state_160_7;
				}
				goto IL_0082;
			__obf_state_160_1:
				((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleType = (((TaskCondition_CompleteCumulativeCultivate)(other)).ScheduleType);
				goto IL_008a;
			__obf_state_160_5:
				((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleSubID = (((TaskCondition_CompleteCumulativeCultivate)(other)).ScheduleSubID);
				goto IL_0052;
			__obf_state_160_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0082:
				goto __obf_state_160_2;
			IL_0052:
				goto __obf_state_160_3;
			IL_003a:
				goto __obf_state_160_8;
			IL_008a:
				goto __obf_state_160_0;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 5:
						((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleSubID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_0112;
						}
						num = 0;
						continue;
					case 6:
						((TaskCondition_CompleteCumulativeCultivate)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((TaskCondition_CompleteCumulativeCultivate)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 10);
						continue;
					case 10:
						if (num2 == (uint)32)
						{
							num = 6;
							continue;
						}
						goto IL_0112;
					case 8:
						num = ((num2 == (uint)8) ? 4 : 9);
						continue;
					case 4:
						((TaskCondition_CompleteCumulativeCultivate)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						{
							num = ((num2 > (uint)16) ? 3 : 8);
							continue;
						}
						IL_0112:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
