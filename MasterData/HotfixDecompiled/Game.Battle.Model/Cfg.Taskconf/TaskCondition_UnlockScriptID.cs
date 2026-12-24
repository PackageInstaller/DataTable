namespace Cfg.Taskconf
{
	public sealed class TaskCondition_UnlockScriptID : IMessage<TaskCondition_UnlockScriptID>, IMessage, IEquatable<TaskCondition_UnlockScriptID>, IDeepCloneable<TaskCondition_UnlockScriptID>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UnlockScriptID> _parser = new MessageParser<TaskCondition_UnlockScriptID>(() => new TaskCondition_UnlockScriptID());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UnlockScriptID> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[2107430259 ^ 0x7D9CD543];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_UnlockScriptID.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockScriptID()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockScriptID(TaskCondition_UnlockScriptID other)
			: this()
		{
			scriptId_ = other.scriptId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockScriptID Clone()
		{
			return new TaskCondition_UnlockScriptID(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_UnlockScriptID)(this)).Equals((Cfg.Taskconf.TaskCondition_UnlockScriptID)(other as TaskCondition_UnlockScriptID));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockScriptID other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 1 : 2);
					break;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_UnlockScriptID)(this)).ScriptId == ((Cfg.Taskconf.TaskCondition_UnlockScriptID)(other)).ScriptId) ? 0 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_UnlockScriptID)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskCondition_UnlockScriptID)(this)).ScriptId.GetHashCode();
					goto IL_002e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_002e:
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
						goto __obf_state_132_default;
			__obf_state_132_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_UnlockScriptID)(this)).ScriptId));
				goto IL_0026;
			__obf_state_132_default:
				if (((Cfg.Taskconf.TaskCondition_UnlockScriptID)(this)).ScriptId != 0)
				{
					goto __obf_state_132_0;
				}
				goto IL_0026;
			__obf_state_132_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_132_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_132_1;
					}
					return;
				}
			IL_0026:
				goto __obf_state_132_3;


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
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_UnlockScriptID)(this)).ScriptId))));
					goto IL_001e;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Taskconf.TaskCondition_UnlockScriptID)(this)).ScriptId != 0)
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
		public void MergeFrom(TaskCondition_UnlockScriptID other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_133_default;
			__obf_state_133_0:
				((Cfg.Taskconf.TaskCondition_UnlockScriptID)(this)).ScriptId = (((Cfg.Taskconf.TaskCondition_UnlockScriptID)(other)).ScriptId);
				goto IL_0044;
			__obf_state_133_default:
				if (((Cfg.Taskconf.TaskCondition_UnlockScriptID)(other)).ScriptId != 0)
				{
					goto __obf_state_133_0;
				}
				goto IL_0044;
			__obf_state_133_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_133_1;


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
					case 1:
						((Cfg.Taskconf.TaskCondition_UnlockScriptID)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 1);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
