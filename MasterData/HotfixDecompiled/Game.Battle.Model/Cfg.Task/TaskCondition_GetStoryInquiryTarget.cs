namespace Cfg.Task
{
	public sealed class TaskCondition_GetStoryInquiryTarget : IMessage<TaskCondition_GetStoryInquiryTarget>, IMessage, IEquatable<TaskCondition_GetStoryInquiryTarget>, IDeepCloneable<TaskCondition_GetStoryInquiryTarget>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GetStoryInquiryTarget> _parser = new MessageParser<TaskCondition_GetStoryInquiryTarget>(() => new TaskCondition_GetStoryInquiryTarget());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int ScriptIdFieldNumber = 2;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GetStoryInquiryTarget> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[26];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GetStoryInquiryTarget.Descriptor;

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
		public TaskCondition_GetStoryInquiryTarget()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetStoryInquiryTarget(TaskCondition_GetStoryInquiryTarget other)
			: this()
		{
			cnt_ = other.cnt_;
			scriptId_ = other.scriptId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetStoryInquiryTarget Clone()
		{
			return new TaskCondition_GetStoryInquiryTarget(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).Equals((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(other as TaskCondition_GetStoryInquiryTarget));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetStoryInquiryTarget other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).Cnt == ((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(other)).Cnt) ? 6 : 0);
					break;
				case 7:
					num = ((other != this) ? 1 : 2);
					break;
				case 6:
					num = ((((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId == ((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(other)).ScriptId) ? 3 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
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
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).Cnt.GetHashCode()));
					goto IL_004f;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0057;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_004f;
				case 1:
					num2 ^= ((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId.GetHashCode();
					goto IL_0057;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_004f:
					num = 0;
					continue;
					IL_0057:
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
						goto __obf_state_293_default;
			__obf_state_293_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).Cnt));
				goto IL_004e;
			__obf_state_293_5:
				if (_unknownFields != null)
				{
					goto __obf_state_293_2;
				}
				return;
			__obf_state_293_default:
				if (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).Cnt != 0)
				{
					goto __obf_state_293_3;
				}
				goto IL_004e;
			__obf_state_293_4:
				if (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId != 0)
				{
					goto __obf_state_293_1;
				}
				goto IL_00b9;
			__obf_state_293_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId));
				goto IL_00b9;
			__obf_state_293_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_004e:
				goto __obf_state_293_4;
			IL_00b9:
				goto __obf_state_293_5;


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
				case 4:
					if (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0040;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).Cnt))));
					goto IL_0026;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId));
						goto IL_0040;
					}
					IL_0026:
					num = 4;
					continue;
					IL_0040:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GetStoryInquiryTarget other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_294_default;
			__obf_state_294_default:
				if (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(other)).Cnt != 0)
				{
					goto __obf_state_294_3;
				}
				goto IL_003c;
			__obf_state_294_3:
				((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).Cnt = (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(other)).Cnt);
				goto IL_003c;
			__obf_state_294_1:
				if (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(other)).ScriptId != 0)
				{
					goto __obf_state_294_0;
				}
				goto IL_0049;
			__obf_state_294_0:
				((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId = (((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(other)).ScriptId);
				goto IL_0049;
			__obf_state_294_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_294_1;
			IL_0049:
				goto __obf_state_294_2;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Task.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 5:
						num = ((num2 != (uint)16) ? 0 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
