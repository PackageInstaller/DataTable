namespace Cfg.Taskconf
{
	public sealed class TaskCondition_PlayerLevel : IMessage<TaskCondition_PlayerLevel>, IMessage, IEquatable<TaskCondition_PlayerLevel>, IDeepCloneable<TaskCondition_PlayerLevel>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_PlayerLevel> _parser = new MessageParser<TaskCondition_PlayerLevel>(() => new TaskCondition_PlayerLevel());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_PlayerLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[101];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_PlayerLevel.Descriptor;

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
		public TaskCondition_PlayerLevel()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_PlayerLevel(TaskCondition_PlayerLevel other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_PlayerLevel Clone()
		{
			return new TaskCondition_PlayerLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_PlayerLevel)(this)).Equals((TaskCondition_PlayerLevel)(other as TaskCondition_PlayerLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_PlayerLevel other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((TaskCondition_PlayerLevel)(this)).Cnt != ((TaskCondition_PlayerLevel)(other)).Cnt) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other != this) ? 2 : 4);
					break;
				case 0:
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
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 ^= ((TaskCondition_PlayerLevel)(this)).Cnt.GetHashCode();
					goto IL_0083;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((TaskCondition_PlayerLevel)(this)).Cnt != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0083;
					}
					IL_0083:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((TaskCondition_PlayerLevel)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_PlayerLevel)(this)).Cnt));
					break;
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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_PlayerLevel)(this)).Cnt));
					goto IL_001e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_PlayerLevel)(this)).Cnt != 0)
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
		public void MergeFrom(TaskCondition_PlayerLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_227_default;
			__obf_state_227_1:
				((TaskCondition_PlayerLevel)(this)).Cnt = (((TaskCondition_PlayerLevel)(other)).Cnt);
				goto IL_0042;
			__obf_state_227_default:
				if (((TaskCondition_PlayerLevel)(other)).Cnt != 0)
				{
					goto __obf_state_227_1;
				}
				goto IL_0042;
			__obf_state_227_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0042:
				goto __obf_state_227_2;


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
					case 1:
						((TaskCondition_PlayerLevel)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
