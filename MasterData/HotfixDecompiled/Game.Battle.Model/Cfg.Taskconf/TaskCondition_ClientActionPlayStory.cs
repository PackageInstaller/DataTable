namespace Cfg.Taskconf
{
	public sealed class TaskCondition_ClientActionPlayStory : IMessage<TaskCondition_ClientActionPlayStory>, IMessage, IEquatable<TaskCondition_ClientActionPlayStory>, IDeepCloneable<TaskCondition_ClientActionPlayStory>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ClientActionPlayStory> _parser = new MessageParser<TaskCondition_ClientActionPlayStory>(() => new TaskCondition_ClientActionPlayStory());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int TriggerTypeFieldNumber = 2;

		private ClientActionTriggerType triggerType_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ClientActionPlayStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[50];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_ClientActionPlayStory.Descriptor;

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientActionTriggerType TriggerType
		{
			get
			{
				return triggerType_;
			}
			set
			{
				triggerType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionPlayStory()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionPlayStory(TaskCondition_ClientActionPlayStory other)
			: this()
		{
			storyID_ = other.storyID_;
			triggerType_ = other.triggerType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionPlayStory Clone()
		{
			return new TaskCondition_ClientActionPlayStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).Equals((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(other as TaskCondition_ClientActionPlayStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ClientActionPlayStory other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 6 : 2);
					break;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).TriggerType != ((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(other)).TriggerType) ? 7 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).StoryID == ((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(other)).StoryID) ? 5 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				case 3:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).StoryID.GetHashCode()));
					goto IL_00ad;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).StoryID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ad;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).TriggerType != ClientActionTriggerType.Immediately)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).TriggerType.GetHashCode();
						goto IL_0026;
					}
					IL_00ad:
					num = 3;
					continue;
					IL_0026:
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
						goto __obf_state_134_default;
			__obf_state_134_default:
				if (((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).StoryID != 0)
				{
					goto __obf_state_134_5;
				}
				goto IL_0036;
			__obf_state_134_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).StoryID));
				goto IL_0036;
			__obf_state_134_3:
				if (((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).TriggerType != ClientActionTriggerType.Immediately)
				{
					goto __obf_state_134_2;
				}
				goto IL_002e;
			__obf_state_134_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).TriggerType));
				goto IL_002e;
			__obf_state_134_4:
				if (_unknownFields != null)
				{
					goto __obf_state_134_0;
				}
				return;
			__obf_state_134_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0036:
				goto __obf_state_134_3;
			IL_002e:
				goto __obf_state_134_4;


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
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).TriggerType))));
					goto IL_0098;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).TriggerType != ClientActionTriggerType.Immediately)
					{
						num = 5;
						continue;
					}
					goto IL_0098;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).StoryID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a3;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).StoryID));
					goto IL_00a3;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0098:
					num = 1;
					continue;
					IL_00a3:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ClientActionPlayStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_135_default;
			__obf_state_135_default:
				if (((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(other)).StoryID != 0)
				{
					goto __obf_state_135_4;
				}
				goto IL_0060;
			__obf_state_135_4:
				((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).StoryID = (((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(other)).StoryID);
				goto IL_0060;
			__obf_state_135_2:
				((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).TriggerType = (Cfg.Taskconf.ClientActionTriggerType)((int)((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(other)).TriggerType);
				goto IL_0029;
			__obf_state_135_0:
				if (((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(other)).TriggerType != ClientActionTriggerType.Immediately)
				{
					goto __obf_state_135_2;
				}
				goto IL_0029;
			__obf_state_135_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0060:
				goto __obf_state_135_0;
			IL_0029:
				goto __obf_state_135_1;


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
					case 0:
						num = ((num2 != (uint)16) ? 3 : 2);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).TriggerType = (Cfg.Taskconf.ClientActionTriggerType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_ClientActionPlayStory)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
