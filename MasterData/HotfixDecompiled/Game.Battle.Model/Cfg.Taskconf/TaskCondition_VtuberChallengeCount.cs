namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberChallengeCount : IMessage<TaskCondition_VtuberChallengeCount>, IMessage, IEquatable<TaskCondition_VtuberChallengeCount>, IDeepCloneable<TaskCondition_VtuberChallengeCount>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberChallengeCount> _parser = new MessageParser<TaskCondition_VtuberChallengeCount>(() => new TaskCondition_VtuberChallengeCount());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int ActIDFieldNumber = 2;

		private int actID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberChallengeCount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[105];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberChallengeCount.Descriptor;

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
		public TaskCondition_VtuberChallengeCount()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeCount(TaskCondition_VtuberChallengeCount other)
			: this()
		{
			cnt_ = other.cnt_;
			actID_ = other.actID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeCount Clone()
		{
			return new TaskCondition_VtuberChallengeCount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberChallengeCount)(this)).Equals((TaskCondition_VtuberChallengeCount)(other as TaskCondition_VtuberChallengeCount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberChallengeCount other)
		{
			int num = ((other != null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((TaskCondition_VtuberChallengeCount)(this)).Cnt == ((TaskCondition_VtuberChallengeCount)(other)).Cnt) ? 6 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((TaskCondition_VtuberChallengeCount)(this)).ActID != ((TaskCondition_VtuberChallengeCount)(other)).ActID) ? 4 : 3);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((other != this) ? 1 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_VtuberChallengeCount)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0062;
				case 0:
					num2 ^= ((TaskCondition_VtuberChallengeCount)(this)).Cnt.GetHashCode();
					goto IL_0062;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 ^= ((TaskCondition_VtuberChallengeCount)(this)).ActID.GetHashCode();
					goto IL_004a;
				case 2:
					{
						if (((TaskCondition_VtuberChallengeCount)(this)).ActID != 0)
						{
							num = 5;
							continue;
						}
						goto IL_004a;
					}
					IL_004a:
					num = 3;
					continue;
					IL_0062:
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
						goto __obf_state_234_default;
			__obf_state_234_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_234_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeCount)(this)).ActID));
				goto IL_0081;
			__obf_state_234_4:
				if (_unknownFields != null)
				{
					goto __obf_state_234_5;
				}
				return;
			__obf_state_234_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeCount)(this)).Cnt));
				goto IL_006f;
			__obf_state_234_default:
				if (((TaskCondition_VtuberChallengeCount)(this)).Cnt != 0)
				{
					goto __obf_state_234_0;
				}
				goto IL_006f;
			__obf_state_234_2:
				{
					if (((TaskCondition_VtuberChallengeCount)(this)).ActID != 0)
					{
						goto __obf_state_234_1;
					}
					goto IL_0081;
				}
			IL_0081:
				goto __obf_state_234_4;
			IL_006f:
				goto __obf_state_234_2;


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
				case 0:
					if (((TaskCondition_VtuberChallengeCount)(this)).ActID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_007e;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeCount)(this)).Cnt));
					goto IL_0086;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeCount)(this)).ActID));
					goto IL_007e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((TaskCondition_VtuberChallengeCount)(this)).Cnt != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0086;
					}
					IL_007e:
					num = 2;
					continue;
					IL_0086:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_VtuberChallengeCount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_235_default;
			__obf_state_235_0:
				((TaskCondition_VtuberChallengeCount)(this)).ActID = (((TaskCondition_VtuberChallengeCount)(other)).ActID);
				goto IL_0068;
			__obf_state_235_default:
				if (((TaskCondition_VtuberChallengeCount)(other)).Cnt != 0)
				{
					goto __obf_state_235_3;
				}
				goto IL_0058;
			__obf_state_235_1:
				if (((TaskCondition_VtuberChallengeCount)(other)).ActID != 0)
				{
					goto __obf_state_235_0;
				}
				goto IL_0068;
			__obf_state_235_3:
				((TaskCondition_VtuberChallengeCount)(this)).Cnt = (((TaskCondition_VtuberChallengeCount)(other)).Cnt);
				goto IL_0058;
			__obf_state_235_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_235_4;
			IL_0058:
				goto __obf_state_235_1;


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
						num = 3;
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 0:
						num = ((num2 == (uint)16) ? 5 : 4);
						continue;
					case 2:
						((TaskCondition_VtuberChallengeCount)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((TaskCondition_VtuberChallengeCount)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
