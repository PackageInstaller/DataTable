namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_CultivateResultLevel.Descriptor;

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
			return ((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Equals((Cfg.Task.TaskCondition_CultivateResultLevel)(other as TaskCondition_CultivateResultLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateResultLevel other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Level == ((Cfg.Task.TaskCondition_CultivateResultLevel)(other)).Level) ? 3 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other == this) ? 6 : 7);
					break;
				case 6:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Cnt != ((Cfg.Task.TaskCondition_CultivateResultLevel)(other)).Cnt) ? 0 : 2);
					break;
				case 3:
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
				case 5:
					num2 ^= ((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Cnt.GetHashCode();
					goto IL_008e;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Level.GetHashCode()));
					goto IL_0099;
				case 2:
					if (((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0099;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_008e;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0099:
					num = 0;
					continue;
					IL_008e:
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
						goto __obf_state_270_default;
			__obf_state_270_default:
				if (((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Cnt != 0)
				{
					goto __obf_state_270_5;
				}
				goto IL_0078;
			__obf_state_270_0:
				if (_unknownFields != null)
				{
					goto __obf_state_270_4;
				}
				return;
			__obf_state_270_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_270_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Cnt));
				goto IL_0078;
			__obf_state_270_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Level));
				goto IL_0080;
			__obf_state_270_2:
				{
					if (((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Level != 0)
					{
						goto __obf_state_270_1;
					}
					goto IL_0080;
				}
			IL_0080:
				goto __obf_state_270_0;
			IL_0078:
				goto __obf_state_270_2;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Cnt));
					goto IL_0074;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Level));
					goto IL_0029;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0074;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						if (((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Level != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0029;
					}
					IL_0074:
					num = 0;
					continue;
					IL_0029:
					num = 1;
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
						goto __obf_state_271_default;
			__obf_state_271_4:
				if (((Cfg.Task.TaskCondition_CultivateResultLevel)(other)).Level != 0)
				{
					goto __obf_state_271_3;
				}
				goto IL_0068;
			__obf_state_271_0:
				((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Cnt = (((Cfg.Task.TaskCondition_CultivateResultLevel)(other)).Cnt);
				goto IL_003b;
			__obf_state_271_3:
				((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Level = (((Cfg.Task.TaskCondition_CultivateResultLevel)(other)).Level);
				goto IL_0068;
			__obf_state_271_default:
				if (((Cfg.Task.TaskCondition_CultivateResultLevel)(other)).Cnt != 0)
				{
					goto __obf_state_271_0;
				}
				goto IL_003b;
			__obf_state_271_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_271_2;
			IL_003b:
				goto __obf_state_271_4;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 5:
						((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Task.TaskCondition_CultivateResultLevel)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 1 : 5);
						continue;
					default:
						num = ((num2 != (uint)8) ? 4 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
