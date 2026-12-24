namespace Cfg.Task
{
	public sealed class TaskCondition_ClientActionPlayStory : IMessage<TaskCondition_ClientActionPlayStory>, IMessage, IEquatable<TaskCondition_ClientActionPlayStory>, IDeepCloneable<TaskCondition_ClientActionPlayStory>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ClientActionPlayStory> _parser = new MessageParser<TaskCondition_ClientActionPlayStory>(() => new TaskCondition_ClientActionPlayStory());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int TriggerTypeFieldNumber = 2;

		private global::Cfg.Taskconf.ClientActionTriggerType triggerType_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ClientActionPlayStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[52];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_ClientActionPlayStory.Descriptor;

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
		public global::Cfg.Taskconf.ClientActionTriggerType TriggerType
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
			return ((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).Equals((Cfg.Task.TaskCondition_ClientActionPlayStory)(other as TaskCondition_ClientActionPlayStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ClientActionPlayStory other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
					num = ((((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).StoryID != ((Cfg.Task.TaskCondition_ClientActionPlayStory)(other)).StoryID) ? 7 : 6);
					break;
				case 6:
					num = ((((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).TriggerType != ((Cfg.Task.TaskCondition_ClientActionPlayStory)(other)).TriggerType) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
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
				case 5:
					num2 ^= ((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).TriggerType.GetHashCode();
					goto IL_0044;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).TriggerType != global::Cfg.Taskconf.ClientActionTriggerType.Immediately)
					{
						num = 5;
						continue;
					}
					goto IL_0044;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).StoryID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b0;
				case 0:
					{
						num2 ^= ((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).StoryID.GetHashCode();
						goto IL_00b0;
					}
					IL_0044:
					num = 4;
					continue;
					IL_00b0:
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
						goto __obf_state_344_default;
			__obf_state_344_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).TriggerType));
				goto IL_0084;
			__obf_state_344_3:
				if (((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).TriggerType != global::Cfg.Taskconf.ClientActionTriggerType.Immediately)
				{
					goto __obf_state_344_5;
				}
				goto IL_0084;
			__obf_state_344_default:
				if (((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).StoryID != 0)
				{
					goto __obf_state_344_2;
				}
				goto IL_00cc;
			__obf_state_344_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).StoryID));
				goto IL_00cc;
			__obf_state_344_1:
				if (_unknownFields != null)
				{
					goto __obf_state_344_0;
				}
				return;
			__obf_state_344_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0084:
				goto __obf_state_344_1;
			IL_00cc:
				goto __obf_state_344_3;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).StoryID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00be;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).StoryID))));
					goto IL_00be;
				case 4:
					if (((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).TriggerType != global::Cfg.Taskconf.ClientActionTriggerType.Immediately)
					{
						num = 5;
						continue;
					}
					goto IL_00d4;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).TriggerType))));
						goto IL_00d4;
					}
					IL_00be:
					num = 4;
					continue;
					IL_00d4:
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
						goto __obf_state_345_default;
			__obf_state_345_1:
				((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).StoryID = (((Cfg.Task.TaskCondition_ClientActionPlayStory)(other)).StoryID);
				goto IL_0027;
			__obf_state_345_3:
				if (((Cfg.Task.TaskCondition_ClientActionPlayStory)(other)).TriggerType != global::Cfg.Taskconf.ClientActionTriggerType.Immediately)
				{
					goto __obf_state_345_2;
				}
				goto IL_004f;
			__obf_state_345_2:
				((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).TriggerType = (Cfg.Taskconf.ClientActionTriggerType)((int)((Cfg.Task.TaskCondition_ClientActionPlayStory)(other)).TriggerType);
				goto IL_004f;
			__obf_state_345_default:
				if (((Cfg.Task.TaskCondition_ClientActionPlayStory)(other)).StoryID != 0)
				{
					goto __obf_state_345_1;
				}
				goto IL_0027;
			__obf_state_345_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_345_3;
			IL_004f:
				goto __obf_state_345_4;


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
						((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).TriggerType = (Cfg.Taskconf.ClientActionTriggerType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Task.TaskCondition_ClientActionPlayStory)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 5 : 0);
						continue;
					case 3:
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
