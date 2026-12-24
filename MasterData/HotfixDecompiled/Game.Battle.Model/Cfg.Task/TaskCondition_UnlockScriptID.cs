namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[53];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_UnlockScriptID.Descriptor;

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
			return ((Cfg.Task.TaskCondition_UnlockScriptID)(this)).Equals((Cfg.Task.TaskCondition_UnlockScriptID)(other as TaskCondition_UnlockScriptID));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockScriptID other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.Task.TaskCondition_UnlockScriptID)(this)).ScriptId != ((Cfg.Task.TaskCondition_UnlockScriptID)(other)).ScriptId) ? 4 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Task.TaskCondition_UnlockScriptID)(this)).ScriptId.GetHashCode();
					goto IL_0056;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_UnlockScriptID)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0056;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0056:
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
						goto __obf_state_346_default;
			__obf_state_346_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_UnlockScriptID)(this)).ScriptId));
				goto IL_001e;
			__obf_state_346_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_346_default:
				if (((Cfg.Task.TaskCondition_UnlockScriptID)(this)).ScriptId != 0)
				{
					goto __obf_state_346_0;
				}
				goto IL_001e;
			__obf_state_346_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_346_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_346_3;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_UnlockScriptID)(this)).ScriptId))));
					goto IL_003b;
				default:
					{
						num2 = 0;
						if (((Cfg.Task.TaskCondition_UnlockScriptID)(this)).ScriptId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_003b;
					}
					IL_003b:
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
						goto __obf_state_347_default;
			__obf_state_347_2:
				((Cfg.Task.TaskCondition_UnlockScriptID)(this)).ScriptId = (((Cfg.Task.TaskCondition_UnlockScriptID)(other)).ScriptId);
				goto IL_0054;
			__obf_state_347_default:
				if (((Cfg.Task.TaskCondition_UnlockScriptID)(other)).ScriptId != 0)
				{
					goto __obf_state_347_2;
				}
				goto IL_0054;
			__obf_state_347_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_347_1;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((Cfg.Task.TaskCondition_UnlockScriptID)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
