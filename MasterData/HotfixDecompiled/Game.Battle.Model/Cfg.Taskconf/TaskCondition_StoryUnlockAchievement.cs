namespace Cfg.Taskconf
{
	public sealed class TaskCondition_StoryUnlockAchievement : IMessage<TaskCondition_StoryUnlockAchievement>, IMessage, IEquatable<TaskCondition_StoryUnlockAchievement>, IDeepCloneable<TaskCondition_StoryUnlockAchievement>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_StoryUnlockAchievement> _parser = new MessageParser<TaskCondition_StoryUnlockAchievement>(() => new TaskCondition_StoryUnlockAchievement());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_StoryUnlockAchievement> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_StoryUnlockAchievement.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_StoryUnlockAchievement()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_StoryUnlockAchievement(TaskCondition_StoryUnlockAchievement other)
			: this()
		{
			iD_ = other.iD_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_StoryUnlockAchievement Clone()
		{
			return new TaskCondition_StoryUnlockAchievement(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(this)).Equals((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(other as TaskCondition_StoryUnlockAchievement));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_StoryUnlockAchievement other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(this)).ID == ((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(other)).ID) ? 1 : 5);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
					num = ((other == this) ? 0 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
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
					if (((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0074;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(this)).ID.GetHashCode();
						goto IL_0074;
					}
					IL_0074:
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
						goto __obf_state_85_default;
			__obf_state_85_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_85_default:
				if (((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(this)).ID != 0)
				{
					goto __obf_state_85_2;
				}
				goto IL_0039;
			__obf_state_85_0:
				if (_unknownFields != null)
				{
					goto __obf_state_85_1;
				}
				return;
			__obf_state_85_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(this)).ID));
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_85_0;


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
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(this)).ID));
					goto IL_001e;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_StoryUnlockAchievement other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_86_default;
			__obf_state_86_default:
				if (((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(other)).ID != 0)
				{
					goto __obf_state_86_0;
				}
				goto IL_0041;
			__obf_state_86_0:
				((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(this)).ID = (((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(other)).ID);
				goto IL_0041;
			__obf_state_86_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_86_2;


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
					case 2:
						((Cfg.Taskconf.TaskCondition_StoryUnlockAchievement)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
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
