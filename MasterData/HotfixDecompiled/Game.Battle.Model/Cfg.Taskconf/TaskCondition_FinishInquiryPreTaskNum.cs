namespace Cfg.Taskconf
{
	public sealed class TaskCondition_FinishInquiryPreTaskNum : IMessage<TaskCondition_FinishInquiryPreTaskNum>, IMessage, IEquatable<TaskCondition_FinishInquiryPreTaskNum>, IDeepCloneable<TaskCondition_FinishInquiryPreTaskNum>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_FinishInquiryPreTaskNum> _parser = new MessageParser<TaskCondition_FinishInquiryPreTaskNum>(() => new TaskCondition_FinishInquiryPreTaskNum());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int InquiryTaskFinishNumFieldNumber = 2;

		private int inquiryTaskFinishNum_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_FinishInquiryPreTaskNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[61];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_FinishInquiryPreTaskNum.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InquiryTaskFinishNum
		{
			get
			{
				return inquiryTaskFinishNum_;
			}
			set
			{
				inquiryTaskFinishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_FinishInquiryPreTaskNum()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_FinishInquiryPreTaskNum(TaskCondition_FinishInquiryPreTaskNum other)
			: this()
		{
			scriptID_ = other.scriptID_;
			inquiryTaskFinishNum_ = other.inquiryTaskFinishNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_FinishInquiryPreTaskNum Clone()
		{
			return new TaskCondition_FinishInquiryPreTaskNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_FinishInquiryPreTaskNum)(this)).Equals((TaskCondition_FinishInquiryPreTaskNum)(other as TaskCondition_FinishInquiryPreTaskNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_FinishInquiryPreTaskNum other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((TaskCondition_FinishInquiryPreTaskNum)(this)).InquiryTaskFinishNum != ((TaskCondition_FinishInquiryPreTaskNum)(other)).InquiryTaskFinishNum) ? 6 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 5 : 7);
					break;
				case 7:
					num = ((((TaskCondition_FinishInquiryPreTaskNum)(this)).ScriptID != ((TaskCondition_FinishInquiryPreTaskNum)(other)).ScriptID) ? 0 : 1);
					break;
				case 3:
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
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_FinishInquiryPreTaskNum)(this)).InquiryTaskFinishNum.GetHashCode()));
					goto IL_007e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_FinishInquiryPreTaskNum)(this)).ScriptID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00d9;
				case 0:
					num2 ^= ((TaskCondition_FinishInquiryPreTaskNum)(this)).ScriptID.GetHashCode();
					goto IL_00d9;
				case 1:
					if (((TaskCondition_FinishInquiryPreTaskNum)(this)).InquiryTaskFinishNum != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007e;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_007e:
					num = 4;
					continue;
					IL_00d9:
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
						goto __obf_state_152_default;
			__obf_state_152_2:
				if (_unknownFields != null)
				{
					goto __obf_state_152_1;
				}
				return;
			__obf_state_152_default:
				if (((TaskCondition_FinishInquiryPreTaskNum)(this)).ScriptID != 0)
				{
					goto __obf_state_152_4;
				}
				goto IL_0068;
			__obf_state_152_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_152_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_FinishInquiryPreTaskNum)(this)).ScriptID));
				goto IL_0068;
			__obf_state_152_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_FinishInquiryPreTaskNum)(this)).InquiryTaskFinishNum));
				goto IL_00a3;
			__obf_state_152_0:
				{
					if (((TaskCondition_FinishInquiryPreTaskNum)(this)).InquiryTaskFinishNum != 0)
					{
						goto __obf_state_152_5;
					}
					goto IL_00a3;
				}
			IL_0068:
				goto __obf_state_152_0;
			IL_00a3:
				goto __obf_state_152_2;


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
				case 2:
					if (((TaskCondition_FinishInquiryPreTaskNum)(this)).InquiryTaskFinishNum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0040;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_FinishInquiryPreTaskNum)(this)).InquiryTaskFinishNum))));
					goto IL_0040;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_FinishInquiryPreTaskNum)(this)).ScriptID));
					goto IL_00a4;
				default:
					{
						num2 = 0;
						if (((TaskCondition_FinishInquiryPreTaskNum)(this)).ScriptID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00a4;
					}
					IL_00a4:
					num = 2;
					continue;
					IL_0040:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_FinishInquiryPreTaskNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_153_default;
			__obf_state_153_default:
				if (((TaskCondition_FinishInquiryPreTaskNum)(other)).ScriptID != 0)
				{
					goto __obf_state_153_0;
				}
				goto IL_006f;
			__obf_state_153_1:
				if (((TaskCondition_FinishInquiryPreTaskNum)(other)).InquiryTaskFinishNum != 0)
				{
					goto __obf_state_153_3;
				}
				goto IL_0047;
			__obf_state_153_0:
				((TaskCondition_FinishInquiryPreTaskNum)(this)).ScriptID = (((TaskCondition_FinishInquiryPreTaskNum)(other)).ScriptID);
				goto IL_006f;
			__obf_state_153_3:
				((TaskCondition_FinishInquiryPreTaskNum)(this)).InquiryTaskFinishNum = (((TaskCondition_FinishInquiryPreTaskNum)(other)).InquiryTaskFinishNum);
				goto IL_0047;
			__obf_state_153_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006f:
				goto __obf_state_153_1;
			IL_0047:
				goto __obf_state_153_2;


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
					case 4:
						((TaskCondition_FinishInquiryPreTaskNum)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						num = ((num2 != (uint)16) ? 5 : 1);
						continue;
					case 1:
						((TaskCondition_FinishInquiryPreTaskNum)(this)).InquiryTaskFinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
