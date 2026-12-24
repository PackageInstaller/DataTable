namespace Cfg.Taskconf
{
	public sealed class TaskCondition_UnlockCoachPrivilegeNum : IMessage<TaskCondition_UnlockCoachPrivilegeNum>, IMessage, IEquatable<TaskCondition_UnlockCoachPrivilegeNum>, IDeepCloneable<TaskCondition_UnlockCoachPrivilegeNum>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UnlockCoachPrivilegeNum> _parser = new MessageParser<TaskCondition_UnlockCoachPrivilegeNum>(() => new TaskCondition_UnlockCoachPrivilegeNum());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UnlockCoachPrivilegeNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[0x7C58273A ^ 2086152043];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_UnlockCoachPrivilegeNum.Descriptor;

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
		public TaskCondition_UnlockCoachPrivilegeNum()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockCoachPrivilegeNum(TaskCondition_UnlockCoachPrivilegeNum other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockCoachPrivilegeNum Clone()
		{
			return new TaskCondition_UnlockCoachPrivilegeNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_UnlockCoachPrivilegeNum)(this)).Equals((TaskCondition_UnlockCoachPrivilegeNum)(other as TaskCondition_UnlockCoachPrivilegeNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockCoachPrivilegeNum other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 2 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((TaskCondition_UnlockCoachPrivilegeNum)(this)).Num != ((TaskCondition_UnlockCoachPrivilegeNum)(other)).Num) ? 3 : 1);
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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((TaskCondition_UnlockCoachPrivilegeNum)(this)).Num.GetHashCode();
					goto IL_0028;
				default:
					{
						num2 = 1;
						if (((TaskCondition_UnlockCoachPrivilegeNum)(this)).Num != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0028;
					}
					IL_0028:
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
						goto __obf_state_188_default;
			__obf_state_188_1:
				if (_unknownFields != null)
				{
					goto __obf_state_188_3;
				}
				return;
			__obf_state_188_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_188_default:
				if (((TaskCondition_UnlockCoachPrivilegeNum)(this)).Num != 0)
				{
					goto __obf_state_188_2;
				}
				goto IL_0026;
			__obf_state_188_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_UnlockCoachPrivilegeNum)(this)).Num));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_188_1;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((TaskCondition_UnlockCoachPrivilegeNum)(this)).Num != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0097;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_UnlockCoachPrivilegeNum)(this)).Num));
						goto IL_0097;
					}
					IL_0097:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_UnlockCoachPrivilegeNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_189_default;
			__obf_state_189_default:
				if (((TaskCondition_UnlockCoachPrivilegeNum)(other)).Num != 0)
				{
					goto __obf_state_189_1;
				}
				goto IL_002c;
			__obf_state_189_1:
				((TaskCondition_UnlockCoachPrivilegeNum)(this)).Num = (((TaskCondition_UnlockCoachPrivilegeNum)(other)).Num);
				goto IL_002c;
			__obf_state_189_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_189_0;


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
						num = 0;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((TaskCondition_UnlockCoachPrivilegeNum)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
