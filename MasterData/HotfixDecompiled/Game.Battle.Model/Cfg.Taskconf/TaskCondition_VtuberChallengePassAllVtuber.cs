namespace Cfg.Taskconf
{
	public sealed class TaskCondition_VtuberChallengePassAllVtuber : IMessage<TaskCondition_VtuberChallengePassAllVtuber>, IMessage, IEquatable<TaskCondition_VtuberChallengePassAllVtuber>, IDeepCloneable<TaskCondition_VtuberChallengePassAllVtuber>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_VtuberChallengePassAllVtuber> _parser = new MessageParser<TaskCondition_VtuberChallengePassAllVtuber>(() => new TaskCondition_VtuberChallengePassAllVtuber());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		public const int ActIDFieldNumber = 2;

		private int actID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_VtuberChallengePassAllVtuber> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[76];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_VtuberChallengePassAllVtuber.Descriptor;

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
		public TaskCondition_VtuberChallengePassAllVtuber()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengePassAllVtuber(TaskCondition_VtuberChallengePassAllVtuber other)
			: this()
		{
			num_ = other.num_;
			actID_ = other.actID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_VtuberChallengePassAllVtuber Clone()
		{
			return new TaskCondition_VtuberChallengePassAllVtuber(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_VtuberChallengePassAllVtuber)(this)).Equals((TaskCondition_VtuberChallengePassAllVtuber)(other as TaskCondition_VtuberChallengePassAllVtuber));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_VtuberChallengePassAllVtuber other)
		{
			int num = ((other != null) ? 6 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((TaskCondition_VtuberChallengePassAllVtuber)(this)).Num == ((TaskCondition_VtuberChallengePassAllVtuber)(other)).Num) ? 5 : 7);
					break;
				case 5:
					num = ((((TaskCondition_VtuberChallengePassAllVtuber)(this)).ActID != ((TaskCondition_VtuberChallengePassAllVtuber)(other)).ActID) ? 0 : 1);
					break;
				case 2:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 2 : 4);
					break;
				case 1:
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
						num = 3;
						continue;
					}
					break;
				case 4:
					num2 ^= ((TaskCondition_VtuberChallengePassAllVtuber)(this)).ActID.GetHashCode();
					goto IL_00b9;
				case 1:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_VtuberChallengePassAllVtuber)(this)).Num.GetHashCode()));
					goto IL_006c;
				default:
					num2 = 1;
					if (((TaskCondition_VtuberChallengePassAllVtuber)(this)).Num != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006c;
				case 2:
					if (((TaskCondition_VtuberChallengePassAllVtuber)(this)).ActID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b9;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00b9:
					num = 5;
					continue;
					IL_006c:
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
			int num = 2;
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
					return;
				default:
					if (((TaskCondition_VtuberChallengePassAllVtuber)(this)).Num != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0082;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengePassAllVtuber)(this)).ActID));
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 0:
					if (((TaskCondition_VtuberChallengePassAllVtuber)(this)).ActID != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_VtuberChallengePassAllVtuber)(this)).Num));
						goto IL_0082;
					}
					IL_0082:
					num = 0;
					continue;
				}
				num = 5;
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
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengePassAllVtuber)(this)).ActID))))));
					goto IL_00df;
				case 2:
					if (((TaskCondition_VtuberChallengePassAllVtuber)(this)).ActID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00df;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_VtuberChallengePassAllVtuber)(this)).Num != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0119;
				case 4:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_VtuberChallengePassAllVtuber)(this)).Num))));
						goto IL_0119;
					}
					IL_0119:
					num = 2;
					continue;
					IL_00df:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_VtuberChallengePassAllVtuber other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_179_default;
			__obf_state_179_3:
				if (((TaskCondition_VtuberChallengePassAllVtuber)(other)).ActID != 0)
				{
					goto __obf_state_179_0;
				}
				goto IL_0036;
			__obf_state_179_default:
				if (((TaskCondition_VtuberChallengePassAllVtuber)(other)).Num != 0)
				{
					goto __obf_state_179_4;
				}
				goto IL_00a1;
			__obf_state_179_0:
				((TaskCondition_VtuberChallengePassAllVtuber)(this)).ActID = (((TaskCondition_VtuberChallengePassAllVtuber)(other)).ActID);
				goto IL_0036;
			__obf_state_179_4:
				((TaskCondition_VtuberChallengePassAllVtuber)(this)).Num = (((TaskCondition_VtuberChallengePassAllVtuber)(other)).Num);
				goto IL_00a1;
			__obf_state_179_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0036:
				goto __obf_state_179_1;
			IL_00a1:
				goto __obf_state_179_3;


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
					case 2:
						((TaskCondition_VtuberChallengePassAllVtuber)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)16) ? 2 : 4);
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 1);
						continue;
					case 1:
						((TaskCondition_VtuberChallengePassAllVtuber)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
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
