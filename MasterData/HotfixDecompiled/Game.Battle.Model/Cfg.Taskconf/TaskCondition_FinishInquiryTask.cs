namespace Cfg.Taskconf
{
	public sealed class TaskCondition_FinishInquiryTask : IMessage<TaskCondition_FinishInquiryTask>, IMessage, IEquatable<TaskCondition_FinishInquiryTask>, IDeepCloneable<TaskCondition_FinishInquiryTask>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_FinishInquiryTask> _parser = new MessageParser<TaskCondition_FinishInquiryTask>(() => new TaskCondition_FinishInquiryTask());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_FinishInquiryTask> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[83];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_FinishInquiryTask.Descriptor;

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
		public TaskCondition_FinishInquiryTask()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_FinishInquiryTask(TaskCondition_FinishInquiryTask other)
			: this()
		{
			iD_ = other.iD_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_FinishInquiryTask Clone()
		{
			return new TaskCondition_FinishInquiryTask(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_FinishInquiryTask)(this)).Equals((TaskCondition_FinishInquiryTask)(other as TaskCondition_FinishInquiryTask));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_FinishInquiryTask other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((TaskCondition_FinishInquiryTask)(this)).ID != ((TaskCondition_FinishInquiryTask)(other)).ID) ? 4 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 1 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
					num2 ^= ((TaskCondition_FinishInquiryTask)(this)).ID.GetHashCode();
					goto IL_008f;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_FinishInquiryTask)(this)).ID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008f;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_008f:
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
						goto __obf_state_192_default;
			__obf_state_192_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_FinishInquiryTask)(this)).ID));
				goto IL_008a;
			__obf_state_192_default:
				if (((TaskCondition_FinishInquiryTask)(this)).ID != 0)
				{
					goto __obf_state_192_3;
				}
				goto IL_008a;
			__obf_state_192_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_192_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_192_1;
					}
					return;
				}
			IL_008a:
				goto __obf_state_192_2;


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
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_FinishInquiryTask)(this)).ID))));
					goto IL_001e;
				default:
					num2 = 0;
					if (((TaskCondition_FinishInquiryTask)(this)).ID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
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
		public void MergeFrom(TaskCondition_FinishInquiryTask other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_193_default;
			__obf_state_193_2:
				((TaskCondition_FinishInquiryTask)(this)).ID = (((TaskCondition_FinishInquiryTask)(other)).ID);
				goto IL_001c;
			__obf_state_193_default:
				if (((TaskCondition_FinishInquiryTask)(other)).ID != 0)
				{
					goto __obf_state_193_2;
				}
				goto IL_001c;
			__obf_state_193_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_193_1;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((TaskCondition_FinishInquiryTask)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
