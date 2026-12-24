namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CompleteCultivate : IMessage<TaskCondition_CompleteCultivate>, IMessage, IEquatable<TaskCondition_CompleteCultivate>, IDeepCloneable<TaskCondition_CompleteCultivate>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CompleteCultivate> _parser = new MessageParser<TaskCondition_CompleteCultivate>(() => new TaskCondition_CompleteCultivate());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ScheduleTypeFieldNumber = 2;

		private int scheduleType_;

		public const int ScheduleSubIDFieldNumber = 3;

		private int scheduleSubID_;

		public const int FinishTypeFieldNumber = 4;

		private int finishType_;

		public const int FinishNumFieldNumber = 5;

		private int finishNum_;

		public const int DifficultyFieldNumber = 6;

		private int difficulty_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CompleteCultivate> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[69];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CompleteCultivate.Descriptor;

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
		public int FinishType
		{
			get
			{
				return finishType_;
			}
			set
			{
				finishType_ = value;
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
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteCultivate()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteCultivate(TaskCondition_CompleteCultivate other)
			: this()
		{
			scriptID_ = other.scriptID_;
			scheduleType_ = other.scheduleType_;
			scheduleSubID_ = other.scheduleSubID_;
			finishType_ = other.finishType_;
			finishNum_ = other.finishNum_;
			difficulty_ = other.difficulty_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteCultivate Clone()
		{
			return new TaskCondition_CompleteCultivate(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CompleteCultivate)(this)).Equals((TaskCondition_CompleteCultivate)(other as TaskCondition_CompleteCultivate));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CompleteCultivate other)
		{
			int num = ((other == null) ? 10 : 2);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((((TaskCondition_CompleteCultivate)(this)).ScheduleSubID != ((TaskCondition_CompleteCultivate)(other)).ScheduleSubID) ? 4 : 6);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)(0) != 0;
				case 1:
					num = ((((TaskCondition_CompleteCultivate)(this)).Difficulty != ((TaskCondition_CompleteCultivate)(other)).Difficulty) ? 8 : 5);
					break;
				case 9:
					return (byte)(1) != 0;
				case 15:
					return (byte)(0) != 0;
				case 3:
					num = ((((TaskCondition_CompleteCultivate)(this)).ScriptID != ((TaskCondition_CompleteCultivate)(other)).ScriptID) ? 14 : 11);
					break;
				case 2:
					num = ((other == this) ? 9 : 3);
					break;
				case 8:
					return (byte)(0) != 0;
				case 12:
					num = ((((TaskCondition_CompleteCultivate)(this)).FinishNum != ((TaskCondition_CompleteCultivate)(other)).FinishNum) ? 15 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((TaskCondition_CompleteCultivate)(this)).ScheduleType == ((TaskCondition_CompleteCultivate)(other)).ScheduleType) ? 13 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((TaskCondition_CompleteCultivate)(this)).FinishType != ((TaskCondition_CompleteCultivate)(other)).FinishType) ? 7 : 12);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((TaskCondition_CompleteCultivate)(this)).ScheduleSubID.GetHashCode();
					goto IL_0148;
				case 8:
					if (((TaskCondition_CompleteCultivate)(this)).ScheduleType != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0153;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_CompleteCultivate)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_015e;
				case 10:
					num2 ^= ((TaskCondition_CompleteCultivate)(this)).ScheduleType.GetHashCode();
					goto IL_0153;
				case 3:
					if (((TaskCondition_CompleteCultivate)(this)).Difficulty != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00c0;
				case 5:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 6:
					num2 ^= ((TaskCondition_CompleteCultivate)(this)).Difficulty.GetHashCode();
					goto IL_00c0;
				case 13:
					if (((TaskCondition_CompleteCultivate)(this)).FinishNum != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01ae;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (((TaskCondition_CompleteCultivate)(this)).FinishType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_013d;
				case 4:
					num2 ^= ((TaskCondition_CompleteCultivate)(this)).ScriptID.GetHashCode();
					goto IL_015e;
				case 9:
					num2 ^= ((TaskCondition_CompleteCultivate)(this)).FinishNum.GetHashCode();
					goto IL_01ae;
				case 12:
					if (((TaskCondition_CompleteCultivate)(this)).ScheduleSubID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0148;
				case 2:
					{
						num2 ^= ((TaskCondition_CompleteCultivate)(this)).FinishType.GetHashCode();
						goto IL_013d;
					}
					IL_015e:
					num = 8;
					continue;
					IL_013d:
					num = 13;
					continue;
					IL_01ae:
					num = 3;
					continue;
					IL_0148:
					num = 0;
					continue;
					IL_0153:
					num = 12;
					continue;
					IL_00c0:
					num = 5;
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
						goto __obf_state_167_default;
			__obf_state_167_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteCultivate)(this)).FinishType));
				goto IL_01b5;
			__obf_state_167_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteCultivate)(this)).ScriptID));
				goto IL_020a;
			__obf_state_167_10:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_167_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteCultivate)(this)).ScheduleSubID));
				goto IL_01aa;
			__obf_state_167_5:
				if (((TaskCondition_CompleteCultivate)(this)).FinishNum != 0)
				{
					goto __obf_state_167_4;
				}
				goto IL_0190;
			__obf_state_167_2:
				if (((TaskCondition_CompleteCultivate)(this)).ScheduleSubID != 0)
				{
					goto __obf_state_167_6;
				}
				goto IL_01aa;
			__obf_state_167_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteCultivate)(this)).FinishNum));
				goto IL_0190;
			__obf_state_167_0:
				if (((TaskCondition_CompleteCultivate)(this)).FinishType != 0)
				{
					goto __obf_state_167_8;
				}
				goto IL_01b5;
			__obf_state_167_default:
				if (((TaskCondition_CompleteCultivate)(this)).ScriptID != 0)
				{
					goto __obf_state_167_9;
				}
				goto IL_020a;
			__obf_state_167_12:
				if (_unknownFields != null)
				{
					goto __obf_state_167_10;
				}
				return;
			__obf_state_167_1:
				if (((TaskCondition_CompleteCultivate)(this)).Difficulty != 0)
				{
					goto __obf_state_167_7;
				}
				goto IL_0262;
			__obf_state_167_13:
				if (((TaskCondition_CompleteCultivate)(this)).ScheduleType != 0)
				{
					goto __obf_state_167_3;
				}
				goto IL_00fa;
			__obf_state_167_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteCultivate)(this)).Difficulty));
				goto IL_0262;
			__obf_state_167_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CompleteCultivate)(this)).ScheduleType));
					goto IL_00fa;
				}
			IL_00fa:
				goto __obf_state_167_2;
			IL_01aa:
				goto __obf_state_167_0;
			IL_0262:
				goto __obf_state_167_12;
			IL_020a:
				goto __obf_state_167_13;
			IL_01b5:
				goto __obf_state_167_5;
			IL_0190:
				goto __obf_state_167_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((TaskCondition_CompleteCultivate)(this)).FinishNum != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0227;
				case 3:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 2:
					if (((TaskCondition_CompleteCultivate)(this)).FinishType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01a7;
				case 1:
					if (((TaskCondition_CompleteCultivate)(this)).ScheduleType != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0191;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteCultivate)(this)).FinishType))))));
					goto IL_01a7;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((TaskCondition_CompleteCultivate)(this)).ScriptID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_017b;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteCultivate)(this)).ScriptID));
					goto IL_017b;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteCultivate)(this)).ScheduleSubID));
					goto IL_019c;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteCultivate)(this)).FinishNum))));
					goto IL_0227;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteCultivate)(this)).Difficulty))));
					goto IL_0092;
				case 7:
					if (((TaskCondition_CompleteCultivate)(this)).ScheduleSubID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_019c;
				case 13:
					if (((TaskCondition_CompleteCultivate)(this)).Difficulty != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0092;
				case 12:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CompleteCultivate)(this)).ScheduleType));
						goto IL_0191;
					}
					IL_01a7:
					num = 0;
					continue;
					IL_0092:
					num = 3;
					continue;
					IL_019c:
					num = 2;
					continue;
					IL_017b:
					num = 1;
					continue;
					IL_0227:
					num = 13;
					continue;
					IL_0191:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CompleteCultivate other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_168_default;
			__obf_state_168_default:
				if (((TaskCondition_CompleteCultivate)(other)).ScriptID != 0)
				{
					goto __obf_state_168_10;
				}
				goto IL_010b;
			__obf_state_168_1:
				if (((TaskCondition_CompleteCultivate)(other)).Difficulty != 0)
				{
					goto __obf_state_168_12;
				}
				goto IL_0170;
			__obf_state_168_7:
				((TaskCondition_CompleteCultivate)(this)).ScheduleType = (((TaskCondition_CompleteCultivate)(other)).ScheduleType);
				goto IL_013b;
			__obf_state_168_11:
				if (((TaskCondition_CompleteCultivate)(other)).FinishNum != 0)
				{
					goto __obf_state_168_4;
				}
				goto IL_0116;
			__obf_state_168_0:
				((TaskCondition_CompleteCultivate)(this)).FinishType = (((TaskCondition_CompleteCultivate)(other)).FinishType);
				goto IL_01d6;
			__obf_state_168_12:
				((TaskCondition_CompleteCultivate)(this)).Difficulty = (((TaskCondition_CompleteCultivate)(other)).Difficulty);
				goto IL_0170;
			__obf_state_168_5:
				if (((TaskCondition_CompleteCultivate)(other)).ScheduleSubID != 0)
				{
					goto __obf_state_168_6;
				}
				goto IL_017b;
			__obf_state_168_3:
				if (((TaskCondition_CompleteCultivate)(other)).ScheduleType != 0)
				{
					goto __obf_state_168_7;
				}
				goto IL_013b;
			__obf_state_168_4:
				((TaskCondition_CompleteCultivate)(this)).FinishNum = (((TaskCondition_CompleteCultivate)(other)).FinishNum);
				goto IL_0116;
			__obf_state_168_10:
				((TaskCondition_CompleteCultivate)(this)).ScriptID = (((TaskCondition_CompleteCultivate)(other)).ScriptID);
				goto IL_010b;
			__obf_state_168_6:
				((TaskCondition_CompleteCultivate)(this)).ScheduleSubID = (((TaskCondition_CompleteCultivate)(other)).ScheduleSubID);
				goto IL_017b;
			__obf_state_168_2:
				if (((TaskCondition_CompleteCultivate)(other)).FinishType != 0)
				{
					goto __obf_state_168_0;
				}
				goto IL_01d6;
			__obf_state_168_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_010b:
				goto __obf_state_168_3;
			IL_0170:
				goto __obf_state_168_8;
			IL_017b:
				goto __obf_state_168_2;
			IL_01d6:
				goto __obf_state_168_11;
			IL_0116:
				goto __obf_state_168_1;
			IL_013b:
				goto __obf_state_168_5;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						num = ((num2 == (uint)8) ? 2 : 6);
						continue;
					case 0:
						num = ((num2 != (uint)32) ? 8 : 11);
						continue;
					case 6:
						num = ((num2 == (uint)16) ? 7 : 13);
						continue;
					case 8:
						num = ((num2 != (uint)(40)) ? 12 : 5);
						continue;
					case 13:
						if (num2 != (uint)(24))
						{
							goto IL_0095;
						}
						num = 9;
						continue;
					case 2:
						((TaskCondition_CompleteCultivate)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((TaskCondition_CompleteCultivate)(this)).ScheduleSubID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((TaskCondition_CompleteCultivate)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 0 : 10);
						continue;
					case 12:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 4;
							continue;
						}
						goto IL_0095;
					case 14:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 7:
						((TaskCondition_CompleteCultivate)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((TaskCondition_CompleteCultivate)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						{
							((TaskCondition_CompleteCultivate)(this)).FinishType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0095:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
