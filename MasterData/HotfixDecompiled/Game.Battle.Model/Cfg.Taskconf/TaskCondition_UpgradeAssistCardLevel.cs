namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[0x663CB294 ^ 1715253903];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).Equals((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(other as TaskCondition_UpgradeAssistCardLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UpgradeAssistCardLevel other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 4 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId != ((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(other)).AssistCardId) ? 0 : 3);
					break;
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).Level == ((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(other)).Level) ? 6 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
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
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId.GetHashCode();
					goto IL_00cc;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00cc;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).Level != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c1;
				case 3:
					num2 ^= ((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).Level.GetHashCode();
					goto IL_00c1;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00cc:
					num = 2;
					continue;
					IL_00c1:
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
						goto __obf_state_93_default;
			__obf_state_93_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_93_1:
				if (_unknownFields != null)
				{
					goto __obf_state_93_2;
				}
				return;
			__obf_state_93_default:
				if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).Level != 0)
				{
					goto __obf_state_93_3;
				}
				goto IL_003c;
			__obf_state_93_0:
				if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId != 0)
				{
					goto __obf_state_93_4;
				}
				goto IL_00e3;
			__obf_state_93_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId));
				goto IL_00e3;
			__obf_state_93_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).Level));
					goto IL_003c;
				}
			IL_00e3:
				goto __obf_state_93_1;
			IL_003c:
				goto __obf_state_93_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0086;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).Level != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d6;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).Level))));
					goto IL_00d6;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId));
						goto IL_0086;
					}
					IL_0086:
					num = 2;
					continue;
					IL_00d6:
					num = 5;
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
						goto __obf_state_94_default;
			__obf_state_94_default:
				if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(other)).Level != 0)
				{
					goto __obf_state_94_3;
				}
				goto IL_0078;
			__obf_state_94_0:
				((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId = (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(other)).AssistCardId);
				goto IL_0080;
			__obf_state_94_1:
				if (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(other)).AssistCardId != 0)
				{
					goto __obf_state_94_0;
				}
				goto IL_0080;
			__obf_state_94_3:
				((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).Level = (((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(other)).Level);
				goto IL_0078;
			__obf_state_94_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0078:
				goto __obf_state_94_1;
			IL_0080:
				goto __obf_state_94_4;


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
						num = ((num2 != (uint)16) ? 4 : 1);
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).AssistCardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((Cfg.Taskconf.TaskCondition_UpgradeAssistCardLevel)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
