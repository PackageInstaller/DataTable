namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberChallengeWinCount : IMessage<TaskCondition_VtuberChallengeWinCount>, IMessage, IEquatable<TaskCondition_VtuberChallengeWinCount>, IDeepCloneable<TaskCondition_VtuberChallengeWinCount>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberChallengeWinCount> _parser = new MessageParser<TaskCondition_VtuberChallengeWinCount>(() => new TaskCondition_VtuberChallengeWinCount());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int ActIDFieldNumber = 2;

		private int actID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberChallengeWinCount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[106];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberChallengeWinCount.Descriptor;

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
		public int ActID
		{
			get
			{
				return actID_;
			}
			set
			{
				actID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeWinCount()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeWinCount(TaskCondition_VtuberChallengeWinCount other)
			: this()
		{
			cnt_ = other.cnt_;
			actID_ = other.actID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeWinCount Clone()
		{
			return new TaskCondition_VtuberChallengeWinCount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberChallengeWinCount)(this)).Equals((TaskCondition_VtuberChallengeWinCount)(other as TaskCondition_VtuberChallengeWinCount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberChallengeWinCount other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 5 : 3);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((TaskCondition_VtuberChallengeWinCount)(this)).Cnt == ((TaskCondition_VtuberChallengeWinCount)(other)).Cnt) ? 6 : 4);
					break;
				case 6:
					num = ((((TaskCondition_VtuberChallengeWinCount)(this)).ActID != ((TaskCondition_VtuberChallengeWinCount)(other)).ActID) ? 7 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((TaskCondition_VtuberChallengeWinCount)(this)).Cnt.GetHashCode();
					goto IL_0041;
				case 5:
					num2 ^= ((TaskCondition_VtuberChallengeWinCount)(this)).ActID.GetHashCode();
					goto IL_0097;
				default:
					num2 = 1;
					if (((TaskCondition_VtuberChallengeWinCount)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0041;
				case 0:
					if (((TaskCondition_VtuberChallengeWinCount)(this)).ActID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0097;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0041:
					num = 0;
					continue;
					IL_0097:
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
						goto __obf_state_236_default;
			__obf_state_236_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeWinCount)(this)).ActID));
				goto IL_0029;
			__obf_state_236_0:
				if (((TaskCondition_VtuberChallengeWinCount)(this)).ActID != 0)
				{
					goto __obf_state_236_1;
				}
				goto IL_0029;
			__obf_state_236_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_236_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeWinCount)(this)).Cnt));
				goto IL_0078;
			__obf_state_236_4:
				if (_unknownFields != null)
				{
					goto __obf_state_236_5;
				}
				return;
			__obf_state_236_default:
				{
					if (((TaskCondition_VtuberChallengeWinCount)(this)).Cnt != 0)
					{
						goto __obf_state_236_2;
					}
					goto IL_0078;
				}
			IL_0029:
				goto __obf_state_236_4;
			IL_0078:
				goto __obf_state_236_0;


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
					if (((TaskCondition_VtuberChallengeWinCount)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0101;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeWinCount)(this)).Cnt))));
					goto IL_0101;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeWinCount)(this)).ActID));
					goto IL_0091;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						if (((TaskCondition_VtuberChallengeWinCount)(this)).ActID != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0091;
					}
					IL_0091:
					num = 2;
					continue;
					IL_0101:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_VtuberChallengeWinCount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_237_default;
			__obf_state_237_2:
				((TaskCondition_VtuberChallengeWinCount)(this)).Cnt = (((TaskCondition_VtuberChallengeWinCount)(other)).Cnt);
				goto IL_0089;
			__obf_state_237_default:
				if (((TaskCondition_VtuberChallengeWinCount)(other)).Cnt != 0)
				{
					goto __obf_state_237_2;
				}
				goto IL_0089;
			__obf_state_237_4:
				((TaskCondition_VtuberChallengeWinCount)(this)).ActID = (((TaskCondition_VtuberChallengeWinCount)(other)).ActID);
				goto IL_0024;
			__obf_state_237_1:
				if (((TaskCondition_VtuberChallengeWinCount)(other)).ActID != 0)
				{
					goto __obf_state_237_4;
				}
				goto IL_0024;
			__obf_state_237_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_237_0;
			IL_0089:
				goto __obf_state_237_1;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 1:
						((TaskCondition_VtuberChallengeWinCount)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 2 : 3);
						continue;
					case 3:
						((TaskCondition_VtuberChallengeWinCount)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
