namespace Cfg.Task
{
	public sealed class TaskCondition_GloryMemoryCircleStoryPass : IMessage<TaskCondition_GloryMemoryCircleStoryPass>, IMessage, IEquatable<TaskCondition_GloryMemoryCircleStoryPass>, IDeepCloneable<TaskCondition_GloryMemoryCircleStoryPass>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryCircleStoryPass> _parser = new MessageParser<TaskCondition_GloryMemoryCircleStoryPass>(() => new TaskCondition_GloryMemoryCircleStoryPass());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryCircleStoryPass> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1449687789), (-2044524574))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryCircleStoryPass()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryCircleStoryPass(TaskCondition_GloryMemoryCircleStoryPass other)
			: this()
		{
			scriptId_ = other.scriptId_;
			teamId_ = other.teamId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryCircleStoryPass Clone()
		{
			return new TaskCondition_GloryMemoryCircleStoryPass(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).Equals((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(other as TaskCondition_GloryMemoryCircleStoryPass));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryCircleStoryPass other)
		{
			int num = ((other != null) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 5 : 7);
					break;
				case 7:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId != ((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(other)).ScriptId) ? 0 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId != ((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(other)).TeamId) ? 1 : 3);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId.GetHashCode();
					goto IL_00bf;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bf;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId.GetHashCode()));
					goto IL_0041;
				case 2:
					{
						if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0041;
					}
					IL_0041:
					num = 3;
					continue;
					IL_00bf:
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
						goto __obf_state_354_default;
			__obf_state_354_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_354_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId));
				goto IL_00b9;
			__obf_state_354_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId));
				goto IL_00d9;
			__obf_state_354_default:
				if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId != 0)
				{
					goto __obf_state_354_5;
				}
				goto IL_00b9;
			__obf_state_354_2:
				if (_unknownFields != null)
				{
					goto __obf_state_354_0;
				}
				return;
			__obf_state_354_1:
				{
					if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId != 0)
					{
						goto __obf_state_354_4;
					}
					goto IL_00d9;
				}
			IL_00b9:
				goto __obf_state_354_1;
			IL_00d9:
				goto __obf_state_354_2;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0099;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId));
					goto IL_0099;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId));
					goto IL_0036;
				default:
					{
						num2 = 0;
						if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0036;
					}
					IL_0099:
					num = 3;
					continue;
					IL_0036:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GloryMemoryCircleStoryPass other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_355_default;
			__obf_state_355_1:
				if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(other)).TeamId != 0)
				{
					goto __obf_state_355_3;
				}
				goto IL_0033;
			__obf_state_355_3:
				((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId = (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(other)).TeamId);
				goto IL_0033;
			__obf_state_355_4:
				((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId = (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(other)).ScriptId);
				goto IL_0043;
			__obf_state_355_default:
				if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(other)).ScriptId != 0)
				{
					goto __obf_state_355_4;
				}
				goto IL_0043;
			__obf_state_355_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_355_0;
			IL_0043:
				goto __obf_state_355_1;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 2:
						((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 4:
						num = ((num2 != (uint)16) ? 1 : 0);
						continue;
					case 0:
						((Cfg.Task.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
