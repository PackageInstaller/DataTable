namespace Cfg.Taskconf
{
	public sealed class TaskCondition_GloryMemoryGrade : IMessage<TaskCondition_GloryMemoryGrade>, IMessage, IEquatable<TaskCondition_GloryMemoryGrade>, IDeepCloneable<TaskCondition_GloryMemoryGrade>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryGrade> _parser = new MessageParser<TaskCondition_GloryMemoryGrade>(() => new TaskCondition_GloryMemoryGrade());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		public const int GradeFieldNumber = 2;

		private int grade_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryGrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[87];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_GloryMemoryGrade.Descriptor;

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
		public int Grade
		{
			get
			{
				return grade_;
			}
			set
			{
				grade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryGrade()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryGrade(TaskCondition_GloryMemoryGrade other)
			: this()
		{
			num_ = other.num_;
			grade_ = other.grade_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryGrade Clone()
		{
			return new TaskCondition_GloryMemoryGrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_GloryMemoryGrade)(this)).Equals((TaskCondition_GloryMemoryGrade)(other as TaskCondition_GloryMemoryGrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryGrade other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((TaskCondition_GloryMemoryGrade)(this)).Num != ((TaskCondition_GloryMemoryGrade)(other)).Num) ? 6 : 2);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((((TaskCondition_GloryMemoryGrade)(this)).Grade != ((TaskCondition_GloryMemoryGrade)(other)).Grade) ? 7 : 0);
					break;
				case 0:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((TaskCondition_GloryMemoryGrade)(this)).Num != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0080;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (((TaskCondition_GloryMemoryGrade)(this)).Grade != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 ^= ((TaskCondition_GloryMemoryGrade)(this)).Grade.GetHashCode();
					goto IL_0026;
				case 3:
					{
						num2 ^= ((TaskCondition_GloryMemoryGrade)(this)).Num.GetHashCode();
						goto IL_0080;
					}
					IL_0080:
					num = 0;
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
						goto __obf_state_200_default;
			__obf_state_200_4:
				if (_unknownFields != null)
				{
					goto __obf_state_200_1;
				}
				return;
			__obf_state_200_5:
				if (((TaskCondition_GloryMemoryGrade)(this)).Grade != 0)
				{
					goto __obf_state_200_2;
				}
				goto IL_006c;
			__obf_state_200_default:
				if (((TaskCondition_GloryMemoryGrade)(this)).Num != 0)
				{
					goto __obf_state_200_3;
				}
				goto IL_0026;
			__obf_state_200_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_GloryMemoryGrade)(this)).Grade));
				goto IL_006c;
			__obf_state_200_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_200_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_GloryMemoryGrade)(this)).Num));
					goto IL_0026;
				}
			IL_006c:
				goto __obf_state_200_4;
			IL_0026:
				goto __obf_state_200_5;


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
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_GloryMemoryGrade)(this)).Grade))));
					goto IL_0120;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_GloryMemoryGrade)(this)).Num != 0)
					{
						num = 4;
						continue;
					}
					goto IL_007f;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (((TaskCondition_GloryMemoryGrade)(this)).Grade != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0120;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_GloryMemoryGrade)(this)).Num))));
						goto IL_007f;
					}
					IL_007f:
					num = 1;
					continue;
					IL_0120:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GloryMemoryGrade other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_201_default;
			__obf_state_201_0:
				if (((TaskCondition_GloryMemoryGrade)(other)).Grade != 0)
				{
					goto __obf_state_201_2;
				}
				goto IL_0080;
			__obf_state_201_2:
				((TaskCondition_GloryMemoryGrade)(this)).Grade = (((TaskCondition_GloryMemoryGrade)(other)).Grade);
				goto IL_0080;
			__obf_state_201_default:
				if (((TaskCondition_GloryMemoryGrade)(other)).Num != 0)
				{
					goto __obf_state_201_1;
				}
				goto IL_0050;
			__obf_state_201_1:
				((TaskCondition_GloryMemoryGrade)(this)).Num = (((TaskCondition_GloryMemoryGrade)(other)).Num);
				goto IL_0050;
			__obf_state_201_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_201_4;
			IL_0050:
				goto __obf_state_201_0;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)16) ? 0 : 1);
						continue;
					case 1:
						((TaskCondition_GloryMemoryGrade)(this)).Grade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 3:
						((TaskCondition_GloryMemoryGrade)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
