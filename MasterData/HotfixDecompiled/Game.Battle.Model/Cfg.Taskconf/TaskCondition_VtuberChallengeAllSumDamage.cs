namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberChallengeAllSumDamage : IMessage<TaskCondition_VtuberChallengeAllSumDamage>, IMessage, IEquatable<TaskCondition_VtuberChallengeAllSumDamage>, IDeepCloneable<TaskCondition_VtuberChallengeAllSumDamage>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberChallengeAllSumDamage> _parser = new MessageParser<TaskCondition_VtuberChallengeAllSumDamage>(() => new TaskCondition_VtuberChallengeAllSumDamage());

		private UnknownFieldSet _unknownFields;

		public const int SumDamageFieldNumber = 1;

		private int sumDamage_;

		public const int ActIDFieldNumber = 2;

		private int actID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberChallengeAllSumDamage> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[107];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberChallengeAllSumDamage.Descriptor;

		[DebuggerNonUserCode]
		public int SumDamage
		{
			get
			{
				return sumDamage_;
			}
			set
			{
				sumDamage_ = value;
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
		public TaskCondition_VtuberChallengeAllSumDamage()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeAllSumDamage(TaskCondition_VtuberChallengeAllSumDamage other)
			: this()
		{
			sumDamage_ = other.sumDamage_;
			actID_ = other.actID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengeAllSumDamage Clone()
		{
			return new TaskCondition_VtuberChallengeAllSumDamage(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberChallengeAllSumDamage)(this)).Equals((TaskCondition_VtuberChallengeAllSumDamage)(other as TaskCondition_VtuberChallengeAllSumDamage));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberChallengeAllSumDamage other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((TaskCondition_VtuberChallengeAllSumDamage)(this)).ActID != ((TaskCondition_VtuberChallengeAllSumDamage)(other)).ActID) ? 7 : 3);
					break;
				case 6:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 6 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((TaskCondition_VtuberChallengeAllSumDamage)(this)).SumDamage == ((TaskCondition_VtuberChallengeAllSumDamage)(other)).SumDamage) ? 4 : 2);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((TaskCondition_VtuberChallengeAllSumDamage)(this)).ActID.GetHashCode();
					goto IL_00bf;
				case 4:
					if (((TaskCondition_VtuberChallengeAllSumDamage)(this)).ActID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bf;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_VtuberChallengeAllSumDamage)(this)).SumDamage != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0081;
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						num2 ^= ((TaskCondition_VtuberChallengeAllSumDamage)(this)).SumDamage.GetHashCode();
						goto IL_0081;
					}
					IL_00bf:
					num = 3;
					continue;
					IL_0081:
					num = 4;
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
						goto __obf_state_238_default;
			__obf_state_238_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeAllSumDamage)(this)).SumDamage));
				goto IL_0081;
			__obf_state_238_2:
				if (_unknownFields != null)
				{
					goto __obf_state_238_1;
				}
				return;
			__obf_state_238_3:
				if (((TaskCondition_VtuberChallengeAllSumDamage)(this)).ActID != 0)
				{
					goto __obf_state_238_5;
				}
				goto IL_00a2;
			__obf_state_238_default:
				if (((TaskCondition_VtuberChallengeAllSumDamage)(this)).SumDamage != 0)
				{
					goto __obf_state_238_0;
				}
				goto IL_0081;
			__obf_state_238_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_238_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengeAllSumDamage)(this)).ActID));
					goto IL_00a2;
				}
			IL_0081:
				goto __obf_state_238_3;
			IL_00a2:
				goto __obf_state_238_2;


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
					if (((TaskCondition_VtuberChallengeAllSumDamage)(this)).ActID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0070;
				default:
					num2 = 0;
					if (((TaskCondition_VtuberChallengeAllSumDamage)(this)).SumDamage != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003d;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeAllSumDamage)(this)).SumDamage));
					goto IL_003d;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengeAllSumDamage)(this)).ActID));
					goto IL_0070;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0070:
					num = 2;
					continue;
					IL_003d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_VtuberChallengeAllSumDamage other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_239_default;
			__obf_state_239_1:
				if (((TaskCondition_VtuberChallengeAllSumDamage)(other)).ActID != 0)
				{
					goto __obf_state_239_0;
				}
				goto IL_0033;
			__obf_state_239_2:
				((TaskCondition_VtuberChallengeAllSumDamage)(this)).SumDamage = (((TaskCondition_VtuberChallengeAllSumDamage)(other)).SumDamage);
				goto IL_0067;
			__obf_state_239_default:
				if (((TaskCondition_VtuberChallengeAllSumDamage)(other)).SumDamage != 0)
				{
					goto __obf_state_239_2;
				}
				goto IL_0067;
			__obf_state_239_0:
				((TaskCondition_VtuberChallengeAllSumDamage)(this)).ActID = (((TaskCondition_VtuberChallengeAllSumDamage)(other)).ActID);
				goto IL_0033;
			__obf_state_239_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0033:
				goto __obf_state_239_4;
			IL_0067:
				goto __obf_state_239_1;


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
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						((TaskCondition_VtuberChallengeAllSumDamage)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 5 : 0);
						continue;
					case 1:
						((TaskCondition_VtuberChallengeAllSumDamage)(this)).SumDamage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
