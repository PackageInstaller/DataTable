namespace Cfg.Task
{
	public sealed class TaskCondition_BattleTeamDamageTaken : IMessage<TaskCondition_BattleTeamDamageTaken>, IMessage, IEquatable<TaskCondition_BattleTeamDamageTaken>, IDeepCloneable<TaskCondition_BattleTeamDamageTaken>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleTeamDamageTaken> _parser = new MessageParser<TaskCondition_BattleTeamDamageTaken>(() => new TaskCondition_BattleTeamDamageTaken());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int DamageTakenFieldNumber = 2;

		private int damageTaken_;

		public const int IsWinFieldNumber = 3;

		private global::Cfg.Dungeonconf.EBattleResultType isWin_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleTeamDamageTaken> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[40];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleTeamDamageTaken.Descriptor;

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DamageTaken
		{
			get
			{
				return damageTaken_;
			}
			set
			{
				damageTaken_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Dungeonconf.EBattleResultType IsWin
		{
			get
			{
				return isWin_;
			}
			set
			{
				isWin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleTeamDamageTaken()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleTeamDamageTaken(TaskCondition_BattleTeamDamageTaken other)
			: this()
		{
			cnt_ = other.cnt_;
			damageTaken_ = other.damageTaken_;
			isWin_ = other.isWin_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleTeamDamageTaken Clone()
		{
			return new TaskCondition_BattleTeamDamageTaken(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).Equals((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(other as TaskCondition_BattleTeamDamageTaken));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleTeamDamageTaken other)
		{
			int num = ((other != null) ? 4 : 8);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 3 : 7);
					break;
				case 1:
					num = ((((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken != ((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(other)).DamageTaken) ? 0 : 2);
					break;
				case 2:
					num = ((((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).IsWin == ((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(other)).IsWin) ? 9 : 6);
					break;
				case 3:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).Cnt != ((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(other)).Cnt) ? 5 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 0;
						continue;
					}
					goto IL_00e0;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken.GetHashCode();
					goto IL_0106;
				case 1:
					num2 ^= ((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).Cnt.GetHashCode();
					goto IL_012b;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).IsWin.GetHashCode();
					goto IL_00e0;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_012b;
				case 5:
					{
						if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0106;
					}
					IL_012b:
					num = 5;
					continue;
					IL_0106:
					num = 2;
					continue;
					IL_00e0:
					num = 6;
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
						goto __obf_state_320_default;
			__obf_state_320_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).IsWin));
				goto IL_0138;
			__obf_state_320_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken));
				goto IL_00f6;
			__obf_state_320_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).Cnt));
				goto IL_0152;
			__obf_state_320_default:
				if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).Cnt != 0)
				{
					goto __obf_state_320_6;
				}
				goto IL_0152;
			__obf_state_320_5:
				if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_320_2;
				}
				goto IL_0138;
			__obf_state_320_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_320_4:
				if (_unknownFields != null)
				{
					goto __obf_state_320_7;
				}
				return;
			__obf_state_320_1:
				{
					if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken != 0)
					{
						goto __obf_state_320_3;
					}
					goto IL_00f6;
				}
			IL_00f6:
				goto __obf_state_320_5;
			IL_0138:
				goto __obf_state_320_4;
			IL_0152:
				goto __obf_state_320_1;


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
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).IsWin));
					goto IL_00f2;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken));
					goto IL_0163;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00fd;
				case 5:
					if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 1;
						continue;
					}
					goto IL_00f2;
				case 2:
					if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0163;
				case 6:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).Cnt))));
						goto IL_00fd;
					}
					IL_00f2:
					num = 4;
					continue;
					IL_00fd:
					num = 2;
					continue;
					IL_0163:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleTeamDamageTaken other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_321_default;
			__obf_state_321_4:
				((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(other)).Cnt);
				goto IL_00dc;
			__obf_state_321_6:
				if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(other)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_321_2;
				}
				goto IL_005c;
			__obf_state_321_3:
				((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken = (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(other)).DamageTaken);
				goto IL_0084;
			__obf_state_321_2:
				((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)((int)((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(other)).IsWin);
				goto IL_005c;
			__obf_state_321_5:
				if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(other)).DamageTaken != 0)
				{
					goto __obf_state_321_3;
				}
				goto IL_0084;
			__obf_state_321_default:
				if (((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(other)).Cnt != 0)
				{
					goto __obf_state_321_4;
				}
				goto IL_00dc;
			__obf_state_321_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005c:
				goto __obf_state_321_0;
			IL_0084:
				goto __obf_state_321_6;
			IL_00dc:
				goto __obf_state_321_5;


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
					case 7:
						((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 6:
						num = ((num2 == (uint)(24)) ? 1 : 3);
						continue;
					default:
						num = ((num2 == (uint)8) ? 5 : 0);
						continue;
					case 0:
						num = ((num2 != (uint)16) ? 6 : 7);
						continue;
					case 5:
						((Cfg.Task.TaskCondition_BattleTeamDamageTaken)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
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
