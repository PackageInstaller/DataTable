namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberChallengeBossCount : IMessage<TaskCondition_VtuberChallengeBossCount>, IMessage, IEquatable<TaskCondition_VtuberChallengeBossCount>, IDeepCloneable<TaskCondition_VtuberChallengeBossCount>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberChallengeBossCount> _parser = new MessageParser<TaskCondition_VtuberChallengeBossCount>(() => new TaskCondition_VtuberChallengeBossCount());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int ActIDFieldNumber = 2;

		private int actID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberChallengeBossCount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[112];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberChallengeBossCount.Descriptor;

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
		public TaskCondition_VtuberChallengeBossCount()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeBossCount(TaskCondition_VtuberChallengeBossCount other)
			: this()
		{
			cnt_ = other.cnt_;
			actID_ = other.actID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeBossCount Clone()
		{
			return new TaskCondition_VtuberChallengeBossCount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberChallengeBossCount)(this)).Equals((TaskCondition_VtuberChallengeBossCount)(other as TaskCondition_VtuberChallengeBossCount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberChallengeBossCount other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((TaskCondition_VtuberChallengeBossCount)(this)).Cnt != ((TaskCondition_VtuberChallengeBossCount)(other)).Cnt) ? 4 : 5);
					break;
				case 0:
					num = ((other != this) ? 2 : 7);
					break;
				case 5:
					num = ((((TaskCondition_VtuberChallengeBossCount)(this)).ActID == ((TaskCondition_VtuberChallengeBossCount)(other)).ActID) ? 6 : 3);
					break;
				case 7:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((TaskCondition_VtuberChallengeBossCount)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0051;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((TaskCondition_VtuberChallengeBossCount)(this)).ActID.GetHashCode();
					goto IL_00cc;
				case 3:
					num2 ^= ((TaskCondition_VtuberChallengeBossCount)(this)).Cnt.GetHashCode();
					goto IL_0051;
				case 4:
					{
						if (((TaskCondition_VtuberChallengeBossCount)(this)).ActID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00cc;
					}
					IL_0051:
					num = 4;
					continue;
					IL_00cc:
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
						goto __obf_state_248_default;
			__obf_state_248_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeBossCount)(this)).ActID));
				goto IL_0070;
			__obf_state_248_2:
				if (((TaskCondition_VtuberChallengeBossCount)(this)).ActID != 0)
				{
					goto __obf_state_248_1;
				}
				goto IL_0070;
			__obf_state_248_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_248_default:
				if (((TaskCondition_VtuberChallengeBossCount)(this)).Cnt != 0)
				{
					goto __obf_state_248_4;
				}
				goto IL_0078;
			__obf_state_248_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeBossCount)(this)).Cnt));
				goto IL_0078;
			__obf_state_248_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_248_0;
					}
					return;
				}
			IL_0070:
				goto __obf_state_248_3;
			IL_0078:
				goto __obf_state_248_2;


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
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_VtuberChallengeBossCount)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0036;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeBossCount)(this)).Cnt))));
					goto IL_0036;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeBossCount)(this)).ActID));
					goto IL_003e;
				case 5:
					{
						if (((TaskCondition_VtuberChallengeBossCount)(this)).ActID != 0)
						{
							num = 1;
							continue;
						}
						goto IL_003e;
					}
					IL_003e:
					num = 3;
					continue;
					IL_0036:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_VtuberChallengeBossCount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_249_default;
			__obf_state_249_0:
				((TaskCondition_VtuberChallengeBossCount)(this)).ActID = (((TaskCondition_VtuberChallengeBossCount)(other)).ActID);
				goto IL_002c;
			__obf_state_249_1:
				((TaskCondition_VtuberChallengeBossCount)(this)).Cnt = (((TaskCondition_VtuberChallengeBossCount)(other)).Cnt);
				goto IL_0079;
			__obf_state_249_default:
				if (((TaskCondition_VtuberChallengeBossCount)(other)).Cnt != 0)
				{
					goto __obf_state_249_1;
				}
				goto IL_0079;
			__obf_state_249_2:
				if (((TaskCondition_VtuberChallengeBossCount)(other)).ActID != 0)
				{
					goto __obf_state_249_0;
				}
				goto IL_002c;
			__obf_state_249_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_249_3;
			IL_0079:
				goto __obf_state_249_2;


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
					case 5:
						((TaskCondition_VtuberChallengeBossCount)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((TaskCondition_VtuberChallengeBossCount)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 2);
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 4 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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
