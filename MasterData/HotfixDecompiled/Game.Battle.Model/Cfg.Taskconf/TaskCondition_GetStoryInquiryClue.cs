namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GetStoryInquiryClue.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).Equals((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(other as TaskCondition_GetStoryInquiryClue));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetStoryInquiryClue other)
		{
			int num = ((other != null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 0 : 7);
					break;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).ScriptId != ((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(other)).ScriptId) ? 1 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(other)).Cnt) ? 3 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0060;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).Cnt.GetHashCode()));
					goto IL_0026;
				case 2:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).ScriptId.GetHashCode();
						goto IL_0060;
					}
					IL_0026:
					num = 1;
					continue;
					IL_0060:
					num = 0;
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
						goto __obf_state_87_default;
			__obf_state_87_3:
				if (_unknownFields != null)
				{
					goto __obf_state_87_2;
				}
				return;
			__obf_state_87_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).Cnt));
				goto IL_00cc;
			__obf_state_87_default:
				if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).Cnt != 0)
				{
					goto __obf_state_87_4;
				}
				goto IL_00cc;
			__obf_state_87_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_87_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).ScriptId));
				goto IL_00d7;
			__obf_state_87_5:
				{
					if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).ScriptId != 0)
					{
						goto __obf_state_87_1;
					}
					goto IL_00d7;
				}
			IL_00cc:
				goto __obf_state_87_5;
			IL_00d7:
				goto __obf_state_87_3;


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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).ScriptId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b8;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_003e;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).ScriptId));
					goto IL_00b8;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).Cnt));
					goto IL_003e;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00b8:
					num = 5;
					continue;
					IL_003e:
					num = 2;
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
						goto __obf_state_88_default;
			__obf_state_88_2:
				((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(other)).Cnt);
				goto IL_0070;
			__obf_state_88_default:
				if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(other)).Cnt != 0)
				{
					goto __obf_state_88_2;
				}
				goto IL_0070;
			__obf_state_88_4:
				if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(other)).ScriptId != 0)
				{
					goto __obf_state_88_0;
				}
				goto IL_0029;
			__obf_state_88_0:
				((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).ScriptId = (((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(other)).ScriptId);
				goto IL_0029;
			__obf_state_88_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_88_1;
			IL_0070:
				goto __obf_state_88_4;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 4 : 3);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 1 : 2);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Taskconf.TaskCondition_GetStoryInquiryClue)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
