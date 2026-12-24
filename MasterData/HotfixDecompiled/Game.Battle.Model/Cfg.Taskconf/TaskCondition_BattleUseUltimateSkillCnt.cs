namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((-883016648), (883016679))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(other as TaskCondition_BattleUseUltimateSkillCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleUseUltimateSkillCnt other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(other)).Cnt) ? 0 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 4 : 3);
					break;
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
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt.GetHashCode();
					goto IL_001e;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_001e:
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
						goto __obf_state_100_default;
			__obf_state_100_0:
				if (_unknownFields != null)
				{
					goto __obf_state_100_1;
				}
				return;
			__obf_state_100_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt));
				goto IL_001e;
			__obf_state_100_default:
				if (((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt != 0)
				{
					goto __obf_state_100_2;
				}
				goto IL_001e;
			__obf_state_100_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_100_0;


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
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt))));
						goto IL_0039;
					}
					IL_0039:
					num = 0;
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
						goto __obf_state_101_default;
			__obf_state_101_1:
				((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(other)).Cnt);
				goto IL_0034;
			__obf_state_101_default:
				if (((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(other)).Cnt != 0)
				{
					goto __obf_state_101_1;
				}
				goto IL_0034;
			__obf_state_101_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_101_2;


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
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_BattleUseUltimateSkillCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
