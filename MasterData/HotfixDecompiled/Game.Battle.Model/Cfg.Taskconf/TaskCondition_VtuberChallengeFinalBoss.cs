namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberChallengeFinalBoss : IMessage<TaskCondition_VtuberChallengeFinalBoss>, IMessage, IEquatable<TaskCondition_VtuberChallengeFinalBoss>, IDeepCloneable<TaskCondition_VtuberChallengeFinalBoss>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberChallengeFinalBoss> _parser = new MessageParser<TaskCondition_VtuberChallengeFinalBoss>(() => new TaskCondition_VtuberChallengeFinalBoss());

		private UnknownFieldSet _unknownFields;

		public const int ActIDFieldNumber = 1;

		private int actID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberChallengeFinalBoss> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[77];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberChallengeFinalBoss.Descriptor;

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
		public TaskCondition_VtuberChallengeFinalBoss()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeFinalBoss(TaskCondition_VtuberChallengeFinalBoss other)
			: this()
		{
			actID_ = other.actID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeFinalBoss Clone()
		{
			return new TaskCondition_VtuberChallengeFinalBoss(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberChallengeFinalBoss)(this)).Equals((TaskCondition_VtuberChallengeFinalBoss)(other as TaskCondition_VtuberChallengeFinalBoss));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberChallengeFinalBoss other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 1 : 2);
					break;
				case 1:
					num = ((((TaskCondition_VtuberChallengeFinalBoss)(this)).ActID != ((TaskCondition_VtuberChallengeFinalBoss)(other)).ActID) ? 3 : 0);
					break;
				case 2:
					return (byte)(1) != 0;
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_VtuberChallengeFinalBoss)(this)).ActID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0049;
				case 2:
					{
						num2 ^= ((TaskCondition_VtuberChallengeFinalBoss)(this)).ActID.GetHashCode();
						goto IL_0049;
					}
					IL_0049:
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
						goto __obf_state_180_default;
			__obf_state_180_default:
				if (((TaskCondition_VtuberChallengeFinalBoss)(this)).ActID != 0)
				{
					goto __obf_state_180_2;
				}
				goto IL_0040;
			__obf_state_180_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_180_0:
				if (_unknownFields != null)
				{
					goto __obf_state_180_1;
				}
				return;
			__obf_state_180_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeFinalBoss)(this)).ActID));
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_180_0;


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
					if (((TaskCondition_VtuberChallengeFinalBoss)(this)).ActID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeFinalBoss)(this)).ActID));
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
		public void MergeFrom(TaskCondition_VtuberChallengeFinalBoss other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_181_default;
			__obf_state_181_default:
				if (((TaskCondition_VtuberChallengeFinalBoss)(other)).ActID != 0)
				{
					goto __obf_state_181_1;
				}
				goto IL_004c;
			__obf_state_181_1:
				((TaskCondition_VtuberChallengeFinalBoss)(this)).ActID = (((TaskCondition_VtuberChallengeFinalBoss)(other)).ActID);
				goto IL_004c;
			__obf_state_181_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004c:
				goto __obf_state_181_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((TaskCondition_VtuberChallengeFinalBoss)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
