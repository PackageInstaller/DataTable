namespace Cfg.Task
{
	public sealed class TaskCondition_GetStoryInquiryClue : IMessage<TaskCondition_GetStoryInquiryClue>, IMessage, IEquatable<TaskCondition_GetStoryInquiryClue>, IDeepCloneable<TaskCondition_GetStoryInquiryClue>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GetStoryInquiryClue> _parser = new MessageParser<TaskCondition_GetStoryInquiryClue>(() => new TaskCondition_GetStoryInquiryClue());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int ScriptIdFieldNumber = 2;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GetStoryInquiryClue> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[ExprUtility.Xor((1470916642), (1470916667))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GetStoryInquiryClue.Descriptor;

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
		public TaskCondition_GetStoryInquiryClue()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetStoryInquiryClue(TaskCondition_GetStoryInquiryClue other)
			: this()
		{
			cnt_ = other.cnt_;
			scriptId_ = other.scriptId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GetStoryInquiryClue Clone()
		{
			return new TaskCondition_GetStoryInquiryClue(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).Equals((Cfg.Task.TaskCondition_GetStoryInquiryClue)(other as TaskCondition_GetStoryInquiryClue));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetStoryInquiryClue other)
		{
			int num = ((other != null) ? 6 : 7);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other != this) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).ScriptId != ((Cfg.Task.TaskCondition_GetStoryInquiryClue)(other)).ScriptId) ? 0 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).Cnt != ((Cfg.Task.TaskCondition_GetStoryInquiryClue)(other)).Cnt) ? 1 : 5);
					break;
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
				case 2:
					if (((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).ScriptId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00cf;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).ScriptId.GetHashCode();
					goto IL_00cf;
				case 4:
					{
						num2 ^= ((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).Cnt.GetHashCode();
						goto IL_0026;
					}
					IL_00cf:
					num = 5;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					if (((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).ScriptId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0060;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).ScriptId));
					goto IL_0060;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).Cnt));
					break;
				default:
					{
						if (((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).Cnt != 0)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0060:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a0;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).ScriptId))));
					goto IL_00a0;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).Cnt))));
					goto IL_0026;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00a0:
					num = 4;
					continue;
					IL_0026:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GetStoryInquiryClue other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_292_default;
			__obf_state_292_4:
				if (((Cfg.Task.TaskCondition_GetStoryInquiryClue)(other)).ScriptId != 0)
				{
					goto __obf_state_292_1;
				}
				goto IL_0048;
			__obf_state_292_default:
				if (((Cfg.Task.TaskCondition_GetStoryInquiryClue)(other)).Cnt != 0)
				{
					goto __obf_state_292_2;
				}
				goto IL_005f;
			__obf_state_292_1:
				((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).ScriptId = (((Cfg.Task.TaskCondition_GetStoryInquiryClue)(other)).ScriptId);
				goto IL_0048;
			__obf_state_292_2:
				((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).Cnt = (((Cfg.Task.TaskCondition_GetStoryInquiryClue)(other)).Cnt);
				goto IL_005f;
			__obf_state_292_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0048:
				goto __obf_state_292_3;
			IL_005f:
				goto __obf_state_292_4;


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
					case 2:
						((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						((Cfg.Task.TaskCondition_GetStoryInquiryClue)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 0 : 2);
						continue;
					default:
						num = ((num2 != (uint)8) ? 5 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
