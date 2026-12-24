namespace Cfg.Task
{
	public sealed class TaskCondition_BattleUseUltimateSkillCnt : IMessage<TaskCondition_BattleUseUltimateSkillCnt>, IMessage, IEquatable<TaskCondition_BattleUseUltimateSkillCnt>, IDeepCloneable<TaskCondition_BattleUseUltimateSkillCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleUseUltimateSkillCnt> _parser = new MessageParser<TaskCondition_BattleUseUltimateSkillCnt>(() => new TaskCondition_BattleUseUltimateSkillCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleUseUltimateSkillCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt.Descriptor;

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
		public TaskCondition_BattleUseUltimateSkillCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleUseUltimateSkillCnt(TaskCondition_BattleUseUltimateSkillCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleUseUltimateSkillCnt Clone()
		{
			return new TaskCondition_BattleUseUltimateSkillCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(this)).Equals((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(other as TaskCondition_BattleUseUltimateSkillCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleUseUltimateSkillCnt other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 3 : 5);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt != ((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(other)).Cnt) ? 2 : 1);
					break;
				case 1:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004c;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt.GetHashCode()));
					goto IL_004c;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_004c:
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
						goto __obf_state_308_default;
			__obf_state_308_2:
				if (_unknownFields != null)
				{
					goto __obf_state_308_1;
				}
				return;
			__obf_state_308_default:
				if (((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt != 0)
				{
					goto __obf_state_308_0;
				}
				goto IL_0030;
			__obf_state_308_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt));
				goto IL_0030;
			__obf_state_308_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0030:
				goto __obf_state_308_2;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003b;
				case 0:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt))));
						goto IL_003b;
					}
					IL_003b:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleUseUltimateSkillCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_309_default;
			__obf_state_309_default:
				if (((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(other)).Cnt != 0)
				{
					goto __obf_state_309_2;
				}
				goto IL_001c;
			__obf_state_309_2:
				((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(other)).Cnt);
				goto IL_001c;
			__obf_state_309_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_309_0;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((Cfg.Task.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
