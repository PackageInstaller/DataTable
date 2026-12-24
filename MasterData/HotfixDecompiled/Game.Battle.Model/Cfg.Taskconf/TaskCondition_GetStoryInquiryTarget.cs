namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Xor((1470916642), (1470916667))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).Equals((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(other as TaskCondition_GetStoryInquiryTarget));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GetStoryInquiryTarget other)
		{
			int num = ((other == null) ? 6 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(other)).Cnt) ? 2 : 7);
					break;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId != ((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(other)).ScriptId) ? 3 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 1:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b8;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).Cnt.GetHashCode()));
					goto IL_00b8;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId.GetHashCode()));
					goto IL_00c3;
				case 1:
					{
						if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00c3;
					}
					IL_00c3:
					num = 5;
					continue;
					IL_00b8:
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
						goto __obf_state_89_default;
			__obf_state_89_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).Cnt));
				goto IL_00e0;
			__obf_state_89_5:
				if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId != 0)
				{
					goto __obf_state_89_1;
				}
				goto IL_0080;
			__obf_state_89_0:
				if (_unknownFields != null)
				{
					goto __obf_state_89_2;
				}
				return;
			__obf_state_89_default:
				if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).Cnt != 0)
				{
					goto __obf_state_89_3;
				}
				goto IL_00e0;
			__obf_state_89_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId));
				goto IL_0080;
			__obf_state_89_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0080:
				goto __obf_state_89_0;
			IL_00e0:
				goto __obf_state_89_5;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c1;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).Cnt));
					goto IL_00c1;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0081;
				case 2:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId));
						goto IL_0081;
					}
					IL_0081:
					num = 5;
					continue;
					IL_00c1:
					num = 4;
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
						goto __obf_state_90_default;
			__obf_state_90_1:
				((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(other)).Cnt);
				goto IL_0040;
			__obf_state_90_3:
				if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(other)).ScriptId != 0)
				{
					goto __obf_state_90_0;
				}
				goto IL_0027;
			__obf_state_90_0:
				((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId = (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(other)).ScriptId);
				goto IL_0027;
			__obf_state_90_default:
				if (((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(other)).Cnt != 0)
				{
					goto __obf_state_90_1;
				}
				goto IL_0040;
			__obf_state_90_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0040:
				goto __obf_state_90_3;
			IL_0027:
				goto __obf_state_90_4;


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
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Taskconf.TaskCondition_GetStoryInquiryTarget)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)16) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
