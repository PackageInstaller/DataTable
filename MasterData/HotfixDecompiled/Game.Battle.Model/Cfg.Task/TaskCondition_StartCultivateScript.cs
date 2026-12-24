namespace Cfg.Task
{
	public sealed class TaskCondition_StartCultivateScript : IMessage<TaskCondition_StartCultivateScript>, IMessage, IEquatable<TaskCondition_StartCultivateScript>, IDeepCloneable<TaskCondition_StartCultivateScript>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_StartCultivateScript> _parser = new MessageParser<TaskCondition_StartCultivateScript>(() => new TaskCondition_StartCultivateScript());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int ScriptIdFieldNumber = 2;

		private int scriptId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_StartCultivateScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_StartCultivateScript.Descriptor;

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
		public TaskCondition_StartCultivateScript()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartCultivateScript(TaskCondition_StartCultivateScript other)
			: this()
		{
			cnt_ = other.cnt_;
			scriptId_ = other.scriptId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartCultivateScript Clone()
		{
			return new TaskCondition_StartCultivateScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_StartCultivateScript)(this)).Equals((Cfg.Task.TaskCondition_StartCultivateScript)(other as TaskCondition_StartCultivateScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_StartCultivateScript other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 6 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Task.TaskCondition_StartCultivateScript)(this)).Cnt == ((Cfg.Task.TaskCondition_StartCultivateScript)(other)).Cnt) ? 0 : 1);
					break;
				case 6:
					return (byte)(1) != 0;
				case 0:
					num = ((((Cfg.Task.TaskCondition_StartCultivateScript)(this)).ScriptId != ((Cfg.Task.TaskCondition_StartCultivateScript)(other)).ScriptId) ? 4 : 7);
					break;
				case 7:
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
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_StartCultivateScript)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008e;
				case 5:
					num2 ^= ((Cfg.Task.TaskCondition_StartCultivateScript)(this)).ScriptId.GetHashCode();
					goto IL_002e;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_StartCultivateScript)(this)).Cnt.GetHashCode();
					goto IL_008e;
				case 4:
					{
						if (((Cfg.Task.TaskCondition_StartCultivateScript)(this)).ScriptId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_002e;
					}
					IL_008e:
					num = 4;
					continue;
					IL_002e:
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
						goto __obf_state_277_default;
			__obf_state_277_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_277_1:
				if (((Cfg.Task.TaskCondition_StartCultivateScript)(this)).ScriptId != 0)
				{
					goto __obf_state_277_2;
				}
				goto IL_0086;
			__obf_state_277_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_StartCultivateScript)(this)).Cnt));
				goto IL_009c;
			__obf_state_277_4:
				if (_unknownFields != null)
				{
					goto __obf_state_277_0;
				}
				return;
			__obf_state_277_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_StartCultivateScript)(this)).ScriptId));
				goto IL_0086;
			__obf_state_277_default:
				{
					if (((Cfg.Task.TaskCondition_StartCultivateScript)(this)).Cnt != 0)
					{
						goto __obf_state_277_5;
					}
					goto IL_009c;
				}
			IL_0086:
				goto __obf_state_277_4;
			IL_009c:
				goto __obf_state_277_1;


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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_StartCultivateScript)(this)).ScriptId));
					goto IL_00da;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_StartCultivateScript)(this)).Cnt));
					goto IL_00a0;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Task.TaskCondition_StartCultivateScript)(this)).ScriptId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00da;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Task.TaskCondition_StartCultivateScript)(this)).Cnt != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00a0;
					}
					IL_00da:
					num = 1;
					continue;
					IL_00a0:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_StartCultivateScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_278_default;
			__obf_state_278_3:
				((Cfg.Task.TaskCondition_StartCultivateScript)(this)).ScriptId = (((Cfg.Task.TaskCondition_StartCultivateScript)(other)).ScriptId);
				goto IL_0054;
			__obf_state_278_0:
				((Cfg.Task.TaskCondition_StartCultivateScript)(this)).Cnt = (((Cfg.Task.TaskCondition_StartCultivateScript)(other)).Cnt);
				goto IL_0098;
			__obf_state_278_default:
				if (((Cfg.Task.TaskCondition_StartCultivateScript)(other)).Cnt != 0)
				{
					goto __obf_state_278_0;
				}
				goto IL_0098;
			__obf_state_278_4:
				if (((Cfg.Task.TaskCondition_StartCultivateScript)(other)).ScriptId != 0)
				{
					goto __obf_state_278_3;
				}
				goto IL_0054;
			__obf_state_278_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_278_1;
			IL_0098:
				goto __obf_state_278_4;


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
					case 4:
						((Cfg.Task.TaskCondition_StartCultivateScript)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Task.TaskCondition_StartCultivateScript)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 5 : 4);
						continue;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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
