namespace Cfg.Task
{
	public sealed class TaskCondition_UpgradeAssistCardLevel : IMessage<TaskCondition_UpgradeAssistCardLevel>, IMessage, IEquatable<TaskCondition_UpgradeAssistCardLevel>, IDeepCloneable<TaskCondition_UpgradeAssistCardLevel>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UpgradeAssistCardLevel> _parser = new MessageParser<TaskCondition_UpgradeAssistCardLevel>(() => new TaskCondition_UpgradeAssistCardLevel());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int AssistCardIdFieldNumber = 2;

		private int assistCardId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UpgradeAssistCardLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_UpgradeAssistCardLevel.Descriptor;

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
		public int AssistCardId
		{
			get
			{
				return assistCardId_;
			}
			set
			{
				assistCardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UpgradeAssistCardLevel()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UpgradeAssistCardLevel(TaskCondition_UpgradeAssistCardLevel other)
			: this()
		{
			level_ = other.level_;
			assistCardId_ = other.assistCardId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UpgradeAssistCardLevel Clone()
		{
			return new TaskCondition_UpgradeAssistCardLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).Equals((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(other as TaskCondition_UpgradeAssistCardLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UpgradeAssistCardLevel other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).Level != ((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(other)).Level) ? 6 : 2);
					break;
				case 2:
					num = ((((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId == ((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(other)).AssistCardId) ? 7 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).Level != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ab;
				case 1:
					num2 ^= ((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId.GetHashCode();
					goto IL_0026;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).Level.GetHashCode();
					goto IL_00ab;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					{
						if (((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0026;
					}
					IL_00ab:
					num = 5;
					continue;
					IL_0026:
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
						goto __obf_state_297_default;
			__obf_state_297_default:
				if (((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).Level != 0)
				{
					goto __obf_state_297_4;
				}
				goto IL_0026;
			__obf_state_297_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_297_1:
				if (((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId != 0)
				{
					goto __obf_state_297_2;
				}
				goto IL_00af;
			__obf_state_297_3:
				if (_unknownFields != null)
				{
					goto __obf_state_297_0;
				}
				return;
			__obf_state_297_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).Level));
				goto IL_0026;
			__obf_state_297_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId));
					goto IL_00af;
				}
			IL_0026:
				goto __obf_state_297_1;
			IL_00af:
				goto __obf_state_297_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e5;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).Level))));
					goto IL_0105;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).Level != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0105;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId));
					goto IL_00e5;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00e5:
					num = 1;
					continue;
					IL_0105:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_UpgradeAssistCardLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_298_default;
			__obf_state_298_default:
				if (((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(other)).Level != 0)
				{
					goto __obf_state_298_2;
				}
				goto IL_0025;
			__obf_state_298_0:
				if (((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(other)).AssistCardId != 0)
				{
					goto __obf_state_298_3;
				}
				goto IL_0098;
			__obf_state_298_2:
				((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).Level = (((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(other)).Level);
				goto IL_0025;
			__obf_state_298_3:
				((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId = (((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(other)).AssistCardId);
				goto IL_0098;
			__obf_state_298_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_298_0;
			IL_0098:
				goto __obf_state_298_4;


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
					case 5:
						num = ((num2 != (uint)16) ? 1 : 4);
						continue;
					case 4:
						((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 3);
						continue;
					case 3:
						((Cfg.Task.TaskCondition_UpgradeAssistCardLevel)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
