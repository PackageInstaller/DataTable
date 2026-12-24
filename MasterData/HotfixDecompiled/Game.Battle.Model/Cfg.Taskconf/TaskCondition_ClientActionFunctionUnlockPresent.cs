namespace Cfg.Taskconf
{
	public sealed class TaskCondition_ClientActionFunctionUnlockPresent : IMessage<TaskCondition_ClientActionFunctionUnlockPresent>, IMessage, IEquatable<TaskCondition_ClientActionFunctionUnlockPresent>, IDeepCloneable<TaskCondition_ClientActionFunctionUnlockPresent>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ClientActionFunctionUnlockPresent> _parser = new MessageParser<TaskCondition_ClientActionFunctionUnlockPresent>(() => new TaskCondition_ClientActionFunctionUnlockPresent());

		private UnknownFieldSet _unknownFields;

		public const int SystemTypeFieldNumber = 1;

		private global::Cfg.Syscommon.ESystemType systemType_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ClientActionFunctionUnlockPresent> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[52];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_ClientActionFunctionUnlockPresent.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Syscommon.ESystemType SystemType
		{
			get
			{
				return systemType_;
			}
			set
			{
				systemType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionFunctionUnlockPresent()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionFunctionUnlockPresent(TaskCondition_ClientActionFunctionUnlockPresent other)
			: this()
		{
			systemType_ = other.systemType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionFunctionUnlockPresent Clone()
		{
			return new TaskCondition_ClientActionFunctionUnlockPresent(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_ClientActionFunctionUnlockPresent)(this)).Equals((TaskCondition_ClientActionFunctionUnlockPresent)(other as TaskCondition_ClientActionFunctionUnlockPresent));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ClientActionFunctionUnlockPresent other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((TaskCondition_ClientActionFunctionUnlockPresent)(this)).SystemType == ((TaskCondition_ClientActionFunctionUnlockPresent)(other)).SystemType) ? 2 : 5);
					break;
				case 4:
					num = ((other != this) ? 3 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				case 2:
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
				default:
					num2 = 1;
					if (((TaskCondition_ClientActionFunctionUnlockPresent)(this)).SystemType != global::Cfg.Syscommon.ESystemType.Unknown)
					{
						num = 0;
						continue;
					}
					goto IL_0067;
				case 0:
					num2 ^= ((TaskCondition_ClientActionFunctionUnlockPresent)(this)).SystemType.GetHashCode();
					goto IL_0067;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0067:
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
						goto __obf_state_138_default;
			__obf_state_138_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((TaskCondition_ClientActionFunctionUnlockPresent)(this)).SystemType));
				goto IL_0026;
			__obf_state_138_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_138_default:
				if (((TaskCondition_ClientActionFunctionUnlockPresent)(this)).SystemType != global::Cfg.Syscommon.ESystemType.Unknown)
				{
					goto __obf_state_138_0;
				}
				goto IL_0026;
			__obf_state_138_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_138_2;
					}
					return;
				}
			IL_0026:
				goto __obf_state_138_3;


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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((TaskCondition_ClientActionFunctionUnlockPresent)(this)).SystemType))));
					goto IL_0062;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((TaskCondition_ClientActionFunctionUnlockPresent)(this)).SystemType != global::Cfg.Syscommon.ESystemType.Unknown)
						{
							num = 0;
							continue;
						}
						goto IL_0062;
					}
					IL_0062:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ClientActionFunctionUnlockPresent other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_139_default;
			__obf_state_139_default:
				if (((TaskCondition_ClientActionFunctionUnlockPresent)(other)).SystemType != global::Cfg.Syscommon.ESystemType.Unknown)
				{
					goto __obf_state_139_0;
				}
				goto IL_0038;
			__obf_state_139_0:
				((TaskCondition_ClientActionFunctionUnlockPresent)(this)).SystemType = (Cfg.Syscommon.ESystemType)((int)((TaskCondition_ClientActionFunctionUnlockPresent)(other)).SystemType);
				goto IL_0038;
			__obf_state_139_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_139_1;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((TaskCondition_ClientActionFunctionUnlockPresent)(this)).SystemType = (Cfg.Syscommon.ESystemType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
