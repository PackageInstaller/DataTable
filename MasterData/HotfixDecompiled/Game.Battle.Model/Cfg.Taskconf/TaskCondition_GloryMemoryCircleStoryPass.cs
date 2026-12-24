namespace Cfg.Taskconf
{
	public sealed class TaskCondition_GloryMemoryCircleStoryPass : IMessage<TaskCondition_GloryMemoryCircleStoryPass>, IMessage, IEquatable<TaskCondition_GloryMemoryCircleStoryPass>, IDeepCloneable<TaskCondition_GloryMemoryCircleStoryPass>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryCircleStoryPass> _parser = new MessageParser<TaskCondition_GloryMemoryCircleStoryPass>(() => new TaskCondition_GloryMemoryCircleStoryPass());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		public const int CntFieldNumber = 3;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryCircleStoryPass> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[58];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass.Descriptor;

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
		public TaskCondition_GloryMemoryCircleStoryPass()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryCircleStoryPass(TaskCondition_GloryMemoryCircleStoryPass other)
			: this()
		{
			scriptId_ = other.scriptId_;
			teamId_ = other.teamId_;
			cnt_ = other.cnt_;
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
			return ((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).Equals((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(other as TaskCondition_GloryMemoryCircleStoryPass));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryCircleStoryPass other)
		{
			int num = ((other == null) ? 2 : 8);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(other)).Cnt) ? 1 : 3);
					break;
				case 9:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId == ((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(other)).ScriptId) ? 5 : 7);
					break;
				case 8:
					num = ((other != this) ? 6 : 9);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId != ((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(other)).TeamId) ? 0 : 4);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId.GetHashCode()));
					goto IL_0054;
				case 1:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_010a;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).Cnt.GetHashCode();
					goto IL_0064;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId.GetHashCode()));
					goto IL_010a;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0064;
				default:
					{
						num2 = 1;
						if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0054;
					}
					IL_010a:
					num = 0;
					continue;
					IL_0054:
					num = 1;
					continue;
					IL_0064:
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
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0047;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId));
					goto IL_0067;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0067;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId));
					break;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).Cnt));
					goto IL_0047;
				default:
					{
						if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId != 0)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0047:
					num = 1;
					continue;
					IL_0067:
					num = 0;
					continue;
				}
				num = 2;
			}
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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00d3;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).Cnt));
					goto IL_00d3;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId))));
					goto IL_00de;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0063;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId));
					goto IL_0063;
				case 2:
					{
						if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00de;
					}
					IL_00d3:
					num = 1;
					continue;
					IL_0063:
					num = 2;
					continue;
					IL_00de:
					num = 7;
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
						goto __obf_state_147_default;
			__obf_state_147_2:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(other)).Cnt != 0)
				{
					goto __obf_state_147_0;
				}
				goto IL_00a9;
			__obf_state_147_6:
				((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId = (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(other)).ScriptId);
				goto IL_0037;
			__obf_state_147_5:
				((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId = (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(other)).TeamId);
				goto IL_002f;
			__obf_state_147_3:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(other)).TeamId != 0)
				{
					goto __obf_state_147_5;
				}
				goto IL_002f;
			__obf_state_147_0:
				((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(other)).Cnt);
				goto IL_00a9;
			__obf_state_147_default:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(other)).ScriptId != 0)
				{
					goto __obf_state_147_6;
				}
				goto IL_0037;
			__obf_state_147_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a9:
				goto __obf_state_147_1;
			IL_002f:
				goto __obf_state_147_2;
			IL_0037:
				goto __obf_state_147_3;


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
					case 5:
						((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)(24)) ? 5 : 6);
						continue;
					case 4:
						((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryPass)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 4);
						continue;
					case 1:
						num = ((num2 != (uint)16) ? 3 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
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
