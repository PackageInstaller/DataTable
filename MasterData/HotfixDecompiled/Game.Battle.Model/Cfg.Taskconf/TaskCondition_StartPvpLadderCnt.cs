namespace Cfg.Taskconf
{
	public sealed class TaskCondition_StartPvpLadderCnt : IMessage<TaskCondition_StartPvpLadderCnt>, IMessage, IEquatable<TaskCondition_StartPvpLadderCnt>, IDeepCloneable<TaskCondition_StartPvpLadderCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_StartPvpLadderCnt> _parser = new MessageParser<TaskCondition_StartPvpLadderCnt>(() => new TaskCondition_StartPvpLadderCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_StartPvpLadderCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[86];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_StartPvpLadderCnt.Descriptor;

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
		public TaskCondition_StartPvpLadderCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartPvpLadderCnt(TaskCondition_StartPvpLadderCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartPvpLadderCnt Clone()
		{
			return new TaskCondition_StartPvpLadderCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_StartPvpLadderCnt)(this)).Equals((TaskCondition_StartPvpLadderCnt)(other as TaskCondition_StartPvpLadderCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_StartPvpLadderCnt other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((((TaskCondition_StartPvpLadderCnt)(this)).Cnt != ((TaskCondition_StartPvpLadderCnt)(other)).Cnt) ? 4 : 0);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((TaskCondition_StartPvpLadderCnt)(this)).Cnt.GetHashCode();
					goto IL_008f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_StartPvpLadderCnt)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008f;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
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
						goto __obf_state_198_default;
			__obf_state_198_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_StartPvpLadderCnt)(this)).Cnt));
				goto IL_008a;
			__obf_state_198_default:
				if (((TaskCondition_StartPvpLadderCnt)(this)).Cnt != 0)
				{
					goto __obf_state_198_3;
				}
				goto IL_008a;
			__obf_state_198_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_198_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_198_2;
					}
					return;
				}
			IL_008a:
				goto __obf_state_198_1;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_StartPvpLadderCnt)(this)).Cnt));
					goto IL_001e;
				default:
					num2 = 0;
					if (((TaskCondition_StartPvpLadderCnt)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_001e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_StartPvpLadderCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_199_default;
			__obf_state_199_0:
				((TaskCondition_StartPvpLadderCnt)(this)).Cnt = (((TaskCondition_StartPvpLadderCnt)(other)).Cnt);
				goto IL_0029;
			__obf_state_199_default:
				if (((TaskCondition_StartPvpLadderCnt)(other)).Cnt != 0)
				{
					goto __obf_state_199_0;
				}
				goto IL_0029;
			__obf_state_199_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_199_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						((TaskCondition_StartPvpLadderCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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
