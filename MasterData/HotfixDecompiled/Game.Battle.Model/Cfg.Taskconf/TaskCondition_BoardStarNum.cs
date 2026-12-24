namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BoardStarNum : IMessage<TaskCondition_BoardStarNum>, IMessage, IEquatable<TaskCondition_BoardStarNum>, IDeepCloneable<TaskCondition_BoardStarNum>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BoardStarNum> _parser = new MessageParser<TaskCondition_BoardStarNum>(() => new TaskCondition_BoardStarNum());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BoardStarNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[78];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_BoardStarNum.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BoardStarNum()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BoardStarNum(TaskCondition_BoardStarNum other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BoardStarNum Clone()
		{
			return new TaskCondition_BoardStarNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_BoardStarNum)(this)).Equals((TaskCondition_BoardStarNum)(other as TaskCondition_BoardStarNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BoardStarNum other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((TaskCondition_BoardStarNum)(this)).Num == ((TaskCondition_BoardStarNum)(other)).Num) ? 5 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other == this) ? 2 : 1);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 5:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 ^= ((TaskCondition_BoardStarNum)(this)).Num.GetHashCode();
					goto IL_0040;
				default:
					num2 = 1;
					if (((TaskCondition_BoardStarNum)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0040;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0040:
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
						goto __obf_state_182_default;
			__obf_state_182_0:
				if (_unknownFields != null)
				{
					goto __obf_state_182_1;
				}
				return;
			__obf_state_182_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BoardStarNum)(this)).Num));
				goto IL_0077;
			__obf_state_182_default:
				if (((TaskCondition_BoardStarNum)(this)).Num != 0)
				{
					goto __obf_state_182_2;
				}
				goto IL_0077;
			__obf_state_182_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0077:
				goto __obf_state_182_0;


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
				default:
					num2 = 0;
					if (((TaskCondition_BoardStarNum)(this)).Num != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0053;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_BoardStarNum)(this)).Num))));
						goto IL_0053;
					}
					IL_0053:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BoardStarNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_183_default;
			__obf_state_183_default:
				if (((TaskCondition_BoardStarNum)(other)).Num != 0)
				{
					goto __obf_state_183_1;
				}
				goto IL_0034;
			__obf_state_183_1:
				((TaskCondition_BoardStarNum)(this)).Num = (((TaskCondition_BoardStarNum)(other)).Num);
				goto IL_0034;
			__obf_state_183_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_183_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((TaskCondition_BoardStarNum)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
