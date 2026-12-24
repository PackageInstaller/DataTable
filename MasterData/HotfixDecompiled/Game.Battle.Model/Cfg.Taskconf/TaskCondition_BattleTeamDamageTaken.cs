namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[36];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(other as TaskCondition_BattleTeamDamageTaken));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleTeamDamageTaken other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 4 : 6);
					break;
				case 6:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(other)).Cnt) ? 7 : 0);
					break;
				case 8:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken != ((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(other)).DamageTaken) ? 8 : 9);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).IsWin != ((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(other)).IsWin) ? 5 : 2);
					break;
				case 2:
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
				case 3:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken.GetHashCode();
					goto IL_0106;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0064;
				case 6:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).IsWin.GetHashCode();
					goto IL_011c;
				case 1:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 6;
						continue;
					}
					goto IL_011c;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).Cnt.GetHashCode();
					goto IL_0064;
				case 5:
					{
						if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0106;
					}
					IL_0064:
					num = 5;
					continue;
					IL_011c:
					num = 1;
					continue;
					IL_0106:
					num = 2;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken));
					goto IL_002e;
				case 0:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					return;
				default:
					if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0036;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken != 0)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).IsWin));
					break;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).Cnt));
					goto IL_0036;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					{
						((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
						return;
					}
					IL_002e:
					num = 1;
					continue;
					IL_0036:
					num = 4;
					continue;
				}
				num = 0;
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
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken));
					goto IL_00fd;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).Cnt))));
					goto IL_0031;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0031;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).IsWin))))));
					goto IL_00e7;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 4;
						continue;
					}
					goto IL_00e7;
				case 6:
					if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00fd;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0031:
					num = 6;
					continue;
					IL_00e7:
					num = 5;
					continue;
					IL_00fd:
					num = 1;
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
						goto __obf_state_110_default;
			__obf_state_110_5:
				if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(other)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_110_2;
				}
				goto IL_0085;
			__obf_state_110_default:
				if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(other)).Cnt != 0)
				{
					goto __obf_state_110_3;
				}
				goto IL_00ec;
			__obf_state_110_1:
				if (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(other)).DamageTaken != 0)
				{
					goto __obf_state_110_0;
				}
				goto IL_009b;
			__obf_state_110_2:
				((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)((int)((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(other)).IsWin);
				goto IL_0085;
			__obf_state_110_3:
				((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(other)).Cnt);
				goto IL_00ec;
			__obf_state_110_0:
				((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken = (((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(other)).DamageTaken);
				goto IL_009b;
			__obf_state_110_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_110_5;
			IL_0085:
				goto __obf_state_110_6;
			IL_00ec:
				goto __obf_state_110_1;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						num = ((num2 != (uint)(24)) ? 4 : 1);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 7:
						((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).DamageTaken = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Taskconf.TaskCondition_BattleTeamDamageTaken)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 0);
						continue;
					case 0:
						num = ((num2 != (uint)16) ? 2 : 7);
						continue;
					}
					break;
				}
			}
		}
	}
}
