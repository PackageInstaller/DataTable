namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CultivateResultLevel : IMessage<TaskCondition_CultivateResultLevel>, IMessage, IEquatable<TaskCondition_CultivateResultLevel>, IDeepCloneable<TaskCondition_CultivateResultLevel>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateResultLevel> _parser = new MessageParser<TaskCondition_CultivateResultLevel>(() => new TaskCondition_CultivateResultLevel());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int LevelFieldNumber = 2;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateResultLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_CultivateResultLevel.Descriptor;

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
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateResultLevel()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateResultLevel(TaskCondition_CultivateResultLevel other)
			: this()
		{
			cnt_ = other.cnt_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateResultLevel Clone()
		{
			return new TaskCondition_CultivateResultLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Equals((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(other as TaskCondition_CultivateResultLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateResultLevel other)
		{
			int num = ((other != null) ? 4 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Level == ((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(other)).Level) ? 1 : 0);
					break;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(other)).Cnt) ? 7 : 3);
					break;
				case 4:
					num = ((other != this) ? 2 : 5);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Level.GetHashCode()));
					goto IL_0085;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Level != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0085;
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Cnt.GetHashCode();
					goto IL_009b;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Cnt != 0)
						{
							num = 0;
							continue;
						}
						goto IL_009b;
					}
					IL_0085:
					num = 1;
					continue;
					IL_009b:
					num = 4;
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
						goto __obf_state_61_default;
			__obf_state_61_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_61_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Cnt != 0)
				{
					goto __obf_state_61_4;
				}
				goto IL_0099;
			__obf_state_61_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Level));
				goto IL_0026;
			__obf_state_61_2:
				if (_unknownFields != null)
				{
					goto __obf_state_61_1;
				}
				return;
			__obf_state_61_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Cnt));
				goto IL_0099;
			__obf_state_61_0:
				{
					if (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Level != 0)
					{
						goto __obf_state_61_5;
					}
					goto IL_0026;
				}
			IL_0099:
				goto __obf_state_61_0;
			IL_0026:
				goto __obf_state_61_2;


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
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Cnt))));
					goto IL_0070;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Level));
					goto IL_0029;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0029;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Cnt != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0070;
					}
					IL_0029:
					num = 4;
					continue;
					IL_0070:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateResultLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_62_default;
			__obf_state_62_0:
				if (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(other)).Level != 0)
				{
					goto __obf_state_62_2;
				}
				goto IL_0046;
			__obf_state_62_4:
				((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(other)).Cnt);
				goto IL_0027;
			__obf_state_62_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(other)).Cnt != 0)
				{
					goto __obf_state_62_4;
				}
				goto IL_0027;
			__obf_state_62_2:
				((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Level = (((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(other)).Level);
				goto IL_0046;
			__obf_state_62_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_62_3;
			IL_0027:
				goto __obf_state_62_0;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 4 : 0);
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Taskconf.TaskCondition_CultivateResultLevel)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 1 : 5);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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
