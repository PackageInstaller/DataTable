namespace Cfg.Taskconf
{
	public sealed class TaskCondition_FollowNum : IMessage<TaskCondition_FollowNum>, IMessage, IEquatable<TaskCondition_FollowNum>, IDeepCloneable<TaskCondition_FollowNum>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_FollowNum> _parser = new MessageParser<TaskCondition_FollowNum>(() => new TaskCondition_FollowNum());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_FollowNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[88];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_FollowNum.Descriptor;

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
		public TaskCondition_FollowNum()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_FollowNum(TaskCondition_FollowNum other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_FollowNum Clone()
		{
			return new TaskCondition_FollowNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_FollowNum)(this)).Equals((TaskCondition_FollowNum)(other as TaskCondition_FollowNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_FollowNum other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((TaskCondition_FollowNum)(this)).Num == ((TaskCondition_FollowNum)(other)).Num) ? 4 : 5);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((TaskCondition_FollowNum)(this)).Num.GetHashCode();
					goto IL_0071;
				default:
					num2 = 1;
					if (((TaskCondition_FollowNum)(this)).Num != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0071;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0071:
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
						goto __obf_state_202_default;
			__obf_state_202_0:
				if (_unknownFields != null)
				{
					goto __obf_state_202_3;
				}
				return;
			__obf_state_202_default:
				if (((TaskCondition_FollowNum)(this)).Num != 0)
				{
					goto __obf_state_202_1;
				}
				goto IL_0072;
			__obf_state_202_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_202_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_FollowNum)(this)).Num));
					goto IL_0072;
				}
			IL_0072:
				goto __obf_state_202_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_FollowNum)(this)).Num));
					goto IL_0044;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_FollowNum)(this)).Num != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0044;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0044:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_FollowNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_203_default;
			__obf_state_203_default:
				if (((TaskCondition_FollowNum)(other)).Num != 0)
				{
					goto __obf_state_203_2;
				}
				goto IL_001c;
			__obf_state_203_2:
				((TaskCondition_FollowNum)(this)).Num = (((TaskCondition_FollowNum)(other)).Num);
				goto IL_001c;
			__obf_state_203_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_203_0;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((TaskCondition_FollowNum)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
