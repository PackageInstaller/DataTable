namespace Cfg.Taskconf
{
	public sealed class TaskCondition_ClientActionScriptUnlockPresent : IMessage<TaskCondition_ClientActionScriptUnlockPresent>, IMessage, IEquatable<TaskCondition_ClientActionScriptUnlockPresent>, IDeepCloneable<TaskCondition_ClientActionScriptUnlockPresent>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ClientActionScriptUnlockPresent> _parser = new MessageParser<TaskCondition_ClientActionScriptUnlockPresent>(() => new TaskCondition_ClientActionScriptUnlockPresent());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ClientActionScriptUnlockPresent> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[53];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_ClientActionScriptUnlockPresent.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionScriptUnlockPresent()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionScriptUnlockPresent(TaskCondition_ClientActionScriptUnlockPresent other)
			: this()
		{
			scriptID_ = other.scriptID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ClientActionScriptUnlockPresent Clone()
		{
			return new TaskCondition_ClientActionScriptUnlockPresent(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_ClientActionScriptUnlockPresent)(this)).Equals((TaskCondition_ClientActionScriptUnlockPresent)(other as TaskCondition_ClientActionScriptUnlockPresent));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ClientActionScriptUnlockPresent other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((((TaskCondition_ClientActionScriptUnlockPresent)(this)).ScriptID == ((TaskCondition_ClientActionScriptUnlockPresent)(other)).ScriptID) ? 4 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 5 : 3);
					break;
				case 4:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_ClientActionScriptUnlockPresent)(this)).ScriptID.GetHashCode()));
					goto IL_007c;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((TaskCondition_ClientActionScriptUnlockPresent)(this)).ScriptID != 0)
						{
							num = 3;
							continue;
						}
						goto IL_007c;
					}
					IL_007c:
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
						goto __obf_state_140_default;
			__obf_state_140_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ClientActionScriptUnlockPresent)(this)).ScriptID));
				goto IL_0026;
			__obf_state_140_default:
				if (((TaskCondition_ClientActionScriptUnlockPresent)(this)).ScriptID != 0)
				{
					goto __obf_state_140_3;
				}
				goto IL_0026;
			__obf_state_140_2:
				if (_unknownFields != null)
				{
					goto __obf_state_140_1;
				}
				return;
			__obf_state_140_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0026:
				goto __obf_state_140_2;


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
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_ClientActionScriptUnlockPresent)(this)).ScriptID));
					goto IL_00ae;
				default:
					num2 = 0;
					if (((TaskCondition_ClientActionScriptUnlockPresent)(this)).ScriptID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ae;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00ae:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ClientActionScriptUnlockPresent other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_141_default;
			__obf_state_141_2:
				((TaskCondition_ClientActionScriptUnlockPresent)(this)).ScriptID = (((TaskCondition_ClientActionScriptUnlockPresent)(other)).ScriptID);
				goto IL_0043;
			__obf_state_141_default:
				if (((TaskCondition_ClientActionScriptUnlockPresent)(other)).ScriptID != 0)
				{
					goto __obf_state_141_2;
				}
				goto IL_0043;
			__obf_state_141_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0043:
				goto __obf_state_141_1;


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
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((TaskCondition_ClientActionScriptUnlockPresent)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
