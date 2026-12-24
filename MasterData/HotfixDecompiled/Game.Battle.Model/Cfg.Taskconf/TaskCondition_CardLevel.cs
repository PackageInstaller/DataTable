namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CardLevel : IMessage<TaskCondition_CardLevel>, IMessage, IEquatable<TaskCondition_CardLevel>, IDeepCloneable<TaskCondition_CardLevel>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CardLevel> _parser = new MessageParser<TaskCondition_CardLevel>(() => new TaskCondition_CardLevel());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		public const int LevelFieldNumber = 2;

		private int level_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CardLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((310342353), (1257113086))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_CardLevel.Descriptor;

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
		public TaskCondition_CardLevel()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CardLevel(TaskCondition_CardLevel other)
			: this()
		{
			num_ = other.num_;
			level_ = other.level_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CardLevel Clone()
		{
			return new TaskCondition_CardLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_CardLevel)(this)).Equals((TaskCondition_CardLevel)(other as TaskCondition_CardLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CardLevel other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 3 : 0);
					break;
				case 0:
					num = ((((TaskCondition_CardLevel)(this)).Num == ((TaskCondition_CardLevel)(other)).Num) ? 5 : 6);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = ((((TaskCondition_CardLevel)(this)).Level != ((TaskCondition_CardLevel)(other)).Level) ? 7 : 4);
					break;
				case 4:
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
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_CardLevel)(this)).Level.GetHashCode()));
					goto IL_0039;
				case 5:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_CardLevel)(this)).Num.GetHashCode()));
					goto IL_00af;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					if (((TaskCondition_CardLevel)(this)).Level != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				default:
					{
						num2 = 1;
						if (((TaskCondition_CardLevel)(this)).Num != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00af;
					}
					IL_0039:
					num = 3;
					continue;
					IL_00af:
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
						goto __obf_state_214_default;
			__obf_state_214_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_214_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CardLevel)(this)).Num));
				goto IL_0098;
			__obf_state_214_default:
				if (((TaskCondition_CardLevel)(this)).Num != 0)
				{
					goto __obf_state_214_0;
				}
				goto IL_0098;
			__obf_state_214_1:
				if (_unknownFields != null)
				{
					goto __obf_state_214_5;
				}
				return;
			__obf_state_214_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_CardLevel)(this)).Level));
				goto IL_002e;
			__obf_state_214_2:
				{
					if (((TaskCondition_CardLevel)(this)).Level != 0)
					{
						goto __obf_state_214_4;
					}
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_214_1;
			IL_0098:
				goto __obf_state_214_2;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_CardLevel)(this)).Level))));
					goto IL_0051;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_CardLevel)(this)).Num))))));
					goto IL_0049;
				default:
					num2 = 0;
					if (((TaskCondition_CardLevel)(this)).Num != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0049;
				case 2:
					{
						if (((TaskCondition_CardLevel)(this)).Level != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0051;
					}
					IL_0049:
					num = 2;
					continue;
					IL_0051:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CardLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_215_default;
			__obf_state_215_0:
				if (((TaskCondition_CardLevel)(other)).Level != 0)
				{
					goto __obf_state_215_2;
				}
				goto IL_006b;
			__obf_state_215_1:
				((TaskCondition_CardLevel)(this)).Num = (((TaskCondition_CardLevel)(other)).Num);
				goto IL_0053;
			__obf_state_215_default:
				if (((TaskCondition_CardLevel)(other)).Num != 0)
				{
					goto __obf_state_215_1;
				}
				goto IL_0053;
			__obf_state_215_2:
				((TaskCondition_CardLevel)(this)).Level = (((TaskCondition_CardLevel)(other)).Level);
				goto IL_006b;
			__obf_state_215_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006b:
				goto __obf_state_215_3;
			IL_0053:
				goto __obf_state_215_0;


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
					case 2:
						((TaskCondition_CardLevel)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 0 : 4);
						continue;
					case 4:
						((TaskCondition_CardLevel)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 2 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
