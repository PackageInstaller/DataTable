namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BattleUsePauseCnt : IMessage<TaskCondition_BattleUsePauseCnt>, IMessage, IEquatable<TaskCondition_BattleUsePauseCnt>, IDeepCloneable<TaskCondition_BattleUsePauseCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleUsePauseCnt> _parser = new MessageParser<TaskCondition_BattleUsePauseCnt>(() => new TaskCondition_BattleUsePauseCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleUsePauseCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleUsePauseCnt.Descriptor;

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
		public TaskCondition_BattleUsePauseCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleUsePauseCnt(TaskCondition_BattleUsePauseCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleUsePauseCnt Clone()
		{
			return new TaskCondition_BattleUsePauseCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(other as TaskCondition_BattleUsePauseCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleUsePauseCnt other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(other)).Cnt) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(this)).Cnt.GetHashCode();
					goto IL_004e;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(this)).Cnt != 0)
						{
							num = 2;
							continue;
						}
						goto IL_004e;
					}
					IL_004e:
					num = 3;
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
						goto __obf_state_102_default;
			__obf_state_102_3:
				if (_unknownFields != null)
				{
					goto __obf_state_102_0;
				}
				return;
			__obf_state_102_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(this)).Cnt));
				goto IL_0040;
			__obf_state_102_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_102_default:
				{
					if (((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(this)).Cnt != 0)
					{
						goto __obf_state_102_2;
					}
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_102_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(this)).Cnt));
					goto IL_0069;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0069;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0069:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleUsePauseCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_103_default;
			__obf_state_103_1:
				((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(other)).Cnt);
				goto IL_0059;
			__obf_state_103_default:
				if (((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(other)).Cnt != 0)
				{
					goto __obf_state_103_1;
				}
				goto IL_0059;
			__obf_state_103_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_103_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_BattleUsePauseCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
