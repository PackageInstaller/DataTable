namespace Cfg.Taskconf
{
	public sealed class TaskCondition_ActBlessLike : IMessage<TaskCondition_ActBlessLike>, IMessage, IEquatable<TaskCondition_ActBlessLike>, IDeepCloneable<TaskCondition_ActBlessLike>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ActBlessLike> _parser = new MessageParser<TaskCondition_ActBlessLike>(() => new TaskCondition_ActBlessLike());

		private UnknownFieldSet _unknownFields;

		public const int ActIDFieldNumber = 1;

		private int actID_;

		public const int CntFieldNumber = 2;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ActBlessLike> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[103];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_ActBlessLike.Descriptor;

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
		public TaskCondition_ActBlessLike()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ActBlessLike(TaskCondition_ActBlessLike other)
			: this()
		{
			actID_ = other.actID_;
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ActBlessLike Clone()
		{
			return new TaskCondition_ActBlessLike(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_ActBlessLike)(this)).Equals((TaskCondition_ActBlessLike)(other as TaskCondition_ActBlessLike));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ActBlessLike other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((TaskCondition_ActBlessLike)(this)).ActID == ((TaskCondition_ActBlessLike)(other)).ActID) ? 0 : 6);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((TaskCondition_ActBlessLike)(this)).Cnt != ((TaskCondition_ActBlessLike)(other)).Cnt) ? 2 : 3);
					break;
				case 5:
					num = ((other == this) ? 4 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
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
				case 1:
					if (((TaskCondition_ActBlessLike)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0093;
				case 5:
					num2 ^= ((TaskCondition_ActBlessLike)(this)).Cnt.GetHashCode();
					goto IL_0093;
				default:
					num2 = 1;
					if (((TaskCondition_ActBlessLike)(this)).ActID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_ActBlessLike)(this)).ActID.GetHashCode()));
					goto IL_0026;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0093:
					num = 4;
					continue;
					IL_0026:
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
						goto __obf_state_230_default;
			__obf_state_230_2:
				if (_unknownFields != null)
				{
					goto __obf_state_230_5;
				}
				return;
			__obf_state_230_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ActBlessLike)(this)).Cnt));
				goto IL_0031;
			__obf_state_230_0:
				if (((TaskCondition_ActBlessLike)(this)).Cnt != 0)
				{
					goto __obf_state_230_1;
				}
				goto IL_0031;
			__obf_state_230_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ActBlessLike)(this)).ActID));
				goto IL_0029;
			__obf_state_230_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_230_default:
				{
					if (((TaskCondition_ActBlessLike)(this)).ActID != 0)
					{
						goto __obf_state_230_4;
					}
					goto IL_0029;
				}
			IL_0031:
				goto __obf_state_230_2;
			IL_0029:
				goto __obf_state_230_0;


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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_ActBlessLike)(this)).ActID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c0;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_ActBlessLike)(this)).Cnt))));
					goto IL_0026;
				case 0:
					if (((TaskCondition_ActBlessLike)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_ActBlessLike)(this)).ActID))));
					goto IL_00c0;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00c0:
					num = 0;
					continue;
					IL_0026:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ActBlessLike other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_231_default;
			__obf_state_231_2:
				((TaskCondition_ActBlessLike)(this)).Cnt = (((TaskCondition_ActBlessLike)(other)).Cnt);
				goto IL_0088;
			__obf_state_231_1:
				((TaskCondition_ActBlessLike)(this)).ActID = (((TaskCondition_ActBlessLike)(other)).ActID);
				goto IL_009e;
			__obf_state_231_3:
				if (((TaskCondition_ActBlessLike)(other)).Cnt != 0)
				{
					goto __obf_state_231_2;
				}
				goto IL_0088;
			__obf_state_231_default:
				if (((TaskCondition_ActBlessLike)(other)).ActID != 0)
				{
					goto __obf_state_231_1;
				}
				goto IL_009e;
			__obf_state_231_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0088:
				goto __obf_state_231_0;
			IL_009e:
				goto __obf_state_231_3;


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
					case 4:
						((TaskCondition_ActBlessLike)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((TaskCondition_ActBlessLike)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 4 : 2);
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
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
