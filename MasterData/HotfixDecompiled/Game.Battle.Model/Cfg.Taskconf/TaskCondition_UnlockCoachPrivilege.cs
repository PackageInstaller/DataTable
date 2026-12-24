namespace Cfg.Taskconf
{
	public sealed class TaskCondition_UnlockCoachPrivilege : IMessage<TaskCondition_UnlockCoachPrivilege>, IMessage, IEquatable<TaskCondition_UnlockCoachPrivilege>, IDeepCloneable<TaskCondition_UnlockCoachPrivilege>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UnlockCoachPrivilege> _parser = new MessageParser<TaskCondition_UnlockCoachPrivilege>(() => new TaskCondition_UnlockCoachPrivilege());

		private UnknownFieldSet _unknownFields;

		public const int PrivilegeIDFieldNumber = 1;

		private int privilegeID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UnlockCoachPrivilege> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[82];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_UnlockCoachPrivilege.Descriptor;

		[DebuggerNonUserCode]
		public int PrivilegeID
		{
			get
			{
				return privilegeID_;
			}
			set
			{
				privilegeID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockCoachPrivilege()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockCoachPrivilege(TaskCondition_UnlockCoachPrivilege other)
			: this()
		{
			privilegeID_ = other.privilegeID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockCoachPrivilege Clone()
		{
			return new TaskCondition_UnlockCoachPrivilege(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_UnlockCoachPrivilege)(this)).Equals((TaskCondition_UnlockCoachPrivilege)(other as TaskCondition_UnlockCoachPrivilege));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockCoachPrivilege other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 5 : 3);
					break;
				case 5:
					num = ((((TaskCondition_UnlockCoachPrivilege)(this)).PrivilegeID != ((TaskCondition_UnlockCoachPrivilege)(other)).PrivilegeID) ? 0 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((TaskCondition_UnlockCoachPrivilege)(this)).PrivilegeID.GetHashCode();
					goto IL_0038;
				default:
					{
						num2 = 1;
						if (((TaskCondition_UnlockCoachPrivilege)(this)).PrivilegeID != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0038;
					}
					IL_0038:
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
						goto __obf_state_190_default;
			__obf_state_190_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_190_default:
				if (((TaskCondition_UnlockCoachPrivilege)(this)).PrivilegeID != 0)
				{
					goto __obf_state_190_1;
				}
				goto IL_0040;
			__obf_state_190_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_UnlockCoachPrivilege)(this)).PrivilegeID));
				goto IL_0040;
			__obf_state_190_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_190_3;
					}
					return;
				}
			IL_0040:
				goto __obf_state_190_0;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((TaskCondition_UnlockCoachPrivilege)(this)).PrivilegeID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0086;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_UnlockCoachPrivilege)(this)).PrivilegeID));
					goto IL_0086;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0086:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_UnlockCoachPrivilege other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_191_default;
			__obf_state_191_1:
				((TaskCondition_UnlockCoachPrivilege)(this)).PrivilegeID = (((TaskCondition_UnlockCoachPrivilege)(other)).PrivilegeID);
				goto IL_0022;
			__obf_state_191_default:
				if (((TaskCondition_UnlockCoachPrivilege)(other)).PrivilegeID != 0)
				{
					goto __obf_state_191_1;
				}
				goto IL_0022;
			__obf_state_191_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0022:
				goto __obf_state_191_0;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((TaskCondition_UnlockCoachPrivilege)(this)).PrivilegeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
