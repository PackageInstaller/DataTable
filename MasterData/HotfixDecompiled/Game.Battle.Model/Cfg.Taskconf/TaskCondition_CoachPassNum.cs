namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CoachPassNum : IMessage<TaskCondition_CoachPassNum>, IMessage, IEquatable<TaskCondition_CoachPassNum>, IDeepCloneable<TaskCondition_CoachPassNum>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CoachPassNum> _parser = new MessageParser<TaskCondition_CoachPassNum>(() => new TaskCondition_CoachPassNum());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CoachPassNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[90];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CoachPassNum.Descriptor;

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CoachPassNum()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CoachPassNum(TaskCondition_CoachPassNum other)
			: this()
		{
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CoachPassNum Clone()
		{
			return new TaskCondition_CoachPassNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CoachPassNum)(this)).Equals((TaskCondition_CoachPassNum)(other as TaskCondition_CoachPassNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CoachPassNum other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 3 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((((TaskCondition_CoachPassNum)(this)).Level != ((TaskCondition_CoachPassNum)(other)).Level) ? 1 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 ^= ((TaskCondition_CoachPassNum)(this)).Level.GetHashCode();
					goto IL_0038;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((TaskCondition_CoachPassNum)(this)).Level != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0038;
					}
					IL_0038:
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
						goto __obf_state_206_default;
			__obf_state_206_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_206_2:
				if (_unknownFields != null)
				{
					goto __obf_state_206_3;
				}
				return;
			__obf_state_206_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CoachPassNum)(this)).Level));
				goto IL_0082;
			__obf_state_206_default:
				{
					if (((TaskCondition_CoachPassNum)(this)).Level != 0)
					{
						goto __obf_state_206_1;
					}
					goto IL_0082;
				}
			IL_0082:
				goto __obf_state_206_2;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_CoachPassNum)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CoachPassNum)(this)).Level));
					goto IL_0026;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0026:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CoachPassNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_207_default;
			__obf_state_207_1:
				((TaskCondition_CoachPassNum)(this)).Level = (((TaskCondition_CoachPassNum)(other)).Level);
				goto IL_0059;
			__obf_state_207_default:
				if (((TaskCondition_CoachPassNum)(other)).Level != 0)
				{
					goto __obf_state_207_1;
				}
				goto IL_0059;
			__obf_state_207_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_207_2;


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
					case 3:
						((TaskCondition_CoachPassNum)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
