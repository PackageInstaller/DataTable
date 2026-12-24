namespace Cfg.Commoncondition
{
	public sealed class CompleteCultivate : IMessage<CompleteCultivate>, IMessage, IEquatable<CompleteCultivate>, IDeepCloneable<CompleteCultivate>, IBufferMessage
	{
		private static readonly MessageParser<CompleteCultivate> _parser = new MessageParser<CompleteCultivate>(() => new CompleteCultivate());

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
		public static MessageParser<CompleteCultivate> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CompleteCultivate.Descriptor;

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
		public CompleteCultivate()
		{
		}

		[DebuggerNonUserCode]
		public CompleteCultivate(CompleteCultivate other)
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
		public CompleteCultivate Clone()
		{
			return new CompleteCultivate(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CompleteCultivate)(this)).Equals((Cfg.Commoncondition.CompleteCultivate)(other as CompleteCultivate));
		}

		[DebuggerNonUserCode]
		public bool Equals(CompleteCultivate other)
		{
			int num = ((other != null) ? 0 : 9);
			while (true)
			{
				switch (num)
				{
				case 15:
					return (byte)(0) != 0;
				case 12:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleSubID == ((Cfg.Commoncondition.CompleteCultivate)(other)).ScheduleSubID) ? 11 : 15);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.CompleteCultivate)(this)).FinishNum != ((Cfg.Commoncondition.CompleteCultivate)(other)).FinishNum) ? 1 : 13);
					break;
				case 3:
					num = ((((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleType != ((Cfg.Commoncondition.CompleteCultivate)(other)).ScheduleType) ? 5 : 10);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((Cfg.Commoncondition.CompleteCultivate)(this)).Difficulty == ((Cfg.Commoncondition.CompleteCultivate)(other)).Difficulty) ? 6 : 8);
					break;
				case 11:
					num = ((((Cfg.Commoncondition.CompleteCultivate)(this)).FinishType != ((Cfg.Commoncondition.CompleteCultivate)(other)).FinishType) ? 2 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 12 : 14);
					break;
				case 8:
					return (byte)(0) != 0;
				case 14:
					num = ((((Cfg.Commoncondition.CompleteCultivate)(this)).ScriptID == ((Cfg.Commoncondition.CompleteCultivate)(other)).ScriptID) ? 3 : 7);
					break;
				case 6:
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
				case 9:
					num2 ^= ((Cfg.Commoncondition.CompleteCultivate)(this)).FinishType.GetHashCode();
					goto IL_0110;
				case 4:
					num2 ^= ((Cfg.Commoncondition.CompleteCultivate)(this)).ScriptID.GetHashCode();
					goto IL_00cd;
				case 10:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 13:
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).FinishNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0185;
				case 3:
					num2 ^= ((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleType.GetHashCode();
					goto IL_0190;
				case 1:
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).FinishType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0110;
				case 7:
					num2 ^= ((Cfg.Commoncondition.CompleteCultivate)(this)).Difficulty.GetHashCode();
					goto IL_0074;
				case 2:
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).Difficulty != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0074;
				case 0:
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0190;
				case 11:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).ScriptID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00cd;
				case 12:
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleSubID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_007c;
				case 6:
					num2 ^= ((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleSubID.GetHashCode();
					goto IL_007c;
				case 5:
					{
						num2 ^= ((Cfg.Commoncondition.CompleteCultivate)(this)).FinishNum.GetHashCode();
						goto IL_0185;
					}
					IL_0110:
					num = 13;
					continue;
					IL_007c:
					num = 1;
					continue;
					IL_0185:
					num = 2;
					continue;
					IL_00cd:
					num = 0;
					continue;
					IL_0074:
					num = 11;
					continue;
					IL_0190:
					num = 12;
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
						goto __obf_state_1206_default;
			__obf_state_1206_0:
				if (((Cfg.Commoncondition.CompleteCultivate)(this)).FinishType != 0)
				{
					goto __obf_state_1206_9;
				}
				goto IL_0172;
			__obf_state_1206_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleType));
				goto IL_0193;
			__obf_state_1206_default:
				if (((Cfg.Commoncondition.CompleteCultivate)(this)).ScriptID != 0)
				{
					goto __obf_state_1206_4;
				}
				goto IL_01fb;
			__obf_state_1206_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleSubID));
				goto IL_0211;
			__obf_state_1206_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1206_2;
				}
				return;
			__obf_state_1206_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteCultivate)(this)).ScriptID));
				goto IL_01fb;
			__obf_state_1206_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteCultivate)(this)).FinishNum));
				goto IL_0167;
			__obf_state_1206_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteCultivate)(this)).Difficulty));
				goto IL_0086;
			__obf_state_1206_11:
				if (((Cfg.Commoncondition.CompleteCultivate)(this)).FinishNum != 0)
				{
					goto __obf_state_1206_1;
				}
				goto IL_0167;
			__obf_state_1206_7:
				if (((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleSubID != 0)
				{
					goto __obf_state_1206_12;
				}
				goto IL_0211;
			__obf_state_1206_8:
				if (((Cfg.Commoncondition.CompleteCultivate)(this)).Difficulty != 0)
				{
					goto __obf_state_1206_5;
				}
				goto IL_0086;
			__obf_state_1206_10:
				if (((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleType != 0)
				{
					goto __obf_state_1206_3;
				}
				goto IL_0193;
			__obf_state_1206_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteCultivate)(this)).FinishType));
				goto IL_0172;
			__obf_state_1206_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0172:
				goto __obf_state_1206_11;
			IL_01fb:
				goto __obf_state_1206_10;
			IL_0193:
				goto __obf_state_1206_7;
			IL_0086:
				goto __obf_state_1206_6;
			IL_0167:
				goto __obf_state_1206_8;
			IL_0211:
				goto __obf_state_1206_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleSubID));
					goto IL_019b;
				case 1:
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleType != 0)
					{
						num = 10;
						continue;
					}
					goto IL_007b;
				case 13:
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleSubID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_019b;
				case 3:
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).Difficulty != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01cc;
				case 8:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteCultivate)(this)).ScriptID));
					goto IL_0190;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleType));
					goto IL_007b;
				case 0:
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).FinishType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01d7;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteCultivate)(this)).FinishType));
					goto IL_01d7;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).ScriptID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0190;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteCultivate)(this)).FinishNum))));
					goto IL_0142;
				case 7:
					if (((Cfg.Commoncondition.CompleteCultivate)(this)).FinishNum != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0142;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteCultivate)(this)).Difficulty));
					goto IL_01cc;
				case 11:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0142:
					num = 3;
					continue;
					IL_01d7:
					num = 7;
					continue;
					IL_0190:
					num = 1;
					continue;
					IL_019b:
					num = 0;
					continue;
					IL_007b:
					num = 13;
					continue;
					IL_01cc:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CompleteCultivate other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1207_default;
			__obf_state_1207_12:
				if (((Cfg.Commoncondition.CompleteCultivate)(other)).ScheduleSubID != 0)
				{
					goto __obf_state_1207_8;
				}
				goto IL_0130;
			__obf_state_1207_0:
				if (((Cfg.Commoncondition.CompleteCultivate)(other)).FinishType != 0)
				{
					goto __obf_state_1207_7;
				}
				goto IL_01d0;
			__obf_state_1207_1:
				((Cfg.Commoncondition.CompleteCultivate)(this)).ScriptID = (((Cfg.Commoncondition.CompleteCultivate)(other)).ScriptID);
				goto IL_0052;
			__obf_state_1207_8:
				((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleSubID = (((Cfg.Commoncondition.CompleteCultivate)(other)).ScheduleSubID);
				goto IL_0130;
			__obf_state_1207_default:
				if (((Cfg.Commoncondition.CompleteCultivate)(other)).ScriptID != 0)
				{
					goto __obf_state_1207_1;
				}
				goto IL_0052;
			__obf_state_1207_3:
				if (((Cfg.Commoncondition.CompleteCultivate)(other)).FinishNum != 0)
				{
					goto __obf_state_1207_5;
				}
				goto IL_004a;
			__obf_state_1207_5:
				((Cfg.Commoncondition.CompleteCultivate)(this)).FinishNum = (((Cfg.Commoncondition.CompleteCultivate)(other)).FinishNum);
				goto IL_004a;
			__obf_state_1207_9:
				if (((Cfg.Commoncondition.CompleteCultivate)(other)).ScheduleType != 0)
				{
					goto __obf_state_1207_10;
				}
				goto IL_009d;
			__obf_state_1207_7:
				((Cfg.Commoncondition.CompleteCultivate)(this)).FinishType = (((Cfg.Commoncondition.CompleteCultivate)(other)).FinishType);
				goto IL_01d0;
			__obf_state_1207_10:
				((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleType = (((Cfg.Commoncondition.CompleteCultivate)(other)).ScheduleType);
				goto IL_009d;
			__obf_state_1207_6:
				if (((Cfg.Commoncondition.CompleteCultivate)(other)).Difficulty != 0)
				{
					goto __obf_state_1207_2;
				}
				goto IL_0168;
			__obf_state_1207_2:
				((Cfg.Commoncondition.CompleteCultivate)(this)).Difficulty = (((Cfg.Commoncondition.CompleteCultivate)(other)).Difficulty);
				goto IL_0168;
			__obf_state_1207_11:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0168:
				goto __obf_state_1207_11;
			IL_0130:
				goto __obf_state_1207_0;
			IL_009d:
				goto __obf_state_1207_12;
			IL_01d0:
				goto __obf_state_1207_3;
			IL_004a:
				goto __obf_state_1207_6;
			IL_0052:
				goto __obf_state_1207_9;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 <= (uint)(24)) ? 2 : 8);
						continue;
					case 9:
						((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleSubID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Commoncondition.CompleteCultivate)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)8) ? 6 : 14);
						continue;
					case 5:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 13;
							continue;
						}
						goto IL_0082;
					case 12:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 5 : 7);
						continue;
					case 14:
						num = ((num2 != (uint)16) ? 0 : 10);
						continue;
					case 7:
						((Cfg.Commoncondition.CompleteCultivate)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)32) ? 11 : 12);
						continue;
					case 0:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_0082;
						}
						num = 9;
						continue;
					case 11:
						((Cfg.Commoncondition.CompleteCultivate)(this)).FinishType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 10:
						((Cfg.Commoncondition.CompleteCultivate)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						{
							((Cfg.Commoncondition.CompleteCultivate)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0082:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
