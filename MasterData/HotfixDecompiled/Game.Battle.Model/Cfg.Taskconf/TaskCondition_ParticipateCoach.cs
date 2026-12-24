namespace Cfg.Taskconf
{
	public sealed class TaskCondition_ParticipateCoach : IMessage<TaskCondition_ParticipateCoach>, IMessage, IEquatable<TaskCondition_ParticipateCoach>, IDeepCloneable<TaskCondition_ParticipateCoach>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ParticipateCoach> _parser = new MessageParser<TaskCondition_ParticipateCoach>(() => new TaskCondition_ParticipateCoach());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ParticipateCoach> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[102];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_ParticipateCoach.Descriptor;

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
		public TaskCondition_ParticipateCoach()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ParticipateCoach(TaskCondition_ParticipateCoach other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ParticipateCoach Clone()
		{
			return new TaskCondition_ParticipateCoach(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_ParticipateCoach)(this)).Equals((TaskCondition_ParticipateCoach)(other as TaskCondition_ParticipateCoach));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ParticipateCoach other)
		{
			int num = ((other == null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 1 : 2);
					break;
				case 1:
					num = ((((TaskCondition_ParticipateCoach)(this)).Cnt != ((TaskCondition_ParticipateCoach)(other)).Cnt) ? 5 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((TaskCondition_ParticipateCoach)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 0:
					num2 ^= ((TaskCondition_ParticipateCoach)(this)).Cnt.GetHashCode();
					goto IL_0079;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0079:
					num = 3;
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
						goto __obf_state_228_default;
			__obf_state_228_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ParticipateCoach)(this)).Cnt));
				goto IL_004e;
			__obf_state_228_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_228_default:
				if (((TaskCondition_ParticipateCoach)(this)).Cnt != 0)
				{
					goto __obf_state_228_0;
				}
				goto IL_004e;
			__obf_state_228_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_228_1;
					}
					return;
				}
			IL_004e:
				goto __obf_state_228_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_ParticipateCoach)(this)).Cnt))));
					goto IL_001e;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((TaskCondition_ParticipateCoach)(this)).Cnt != 0)
						{
							num = 0;
							continue;
						}
						goto IL_001e;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ParticipateCoach other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_229_default;
			__obf_state_229_default:
				if (((TaskCondition_ParticipateCoach)(other)).Cnt != 0)
				{
					goto __obf_state_229_0;
				}
				goto IL_0059;
			__obf_state_229_0:
				((TaskCondition_ParticipateCoach)(this)).Cnt = (((TaskCondition_ParticipateCoach)(other)).Cnt);
				goto IL_0059;
			__obf_state_229_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_229_1;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((TaskCondition_ParticipateCoach)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
