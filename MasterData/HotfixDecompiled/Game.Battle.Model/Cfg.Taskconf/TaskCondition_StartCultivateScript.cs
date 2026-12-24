namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_StartCultivateScript.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).Equals((Cfg.Taskconf.TaskCondition_StartCultivateScript)(other as TaskCondition_StartCultivateScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_StartCultivateScript other)
		{
			int num = ((other != null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).ScriptId == ((Cfg.Taskconf.TaskCondition_StartCultivateScript)(other)).ScriptId) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((other != this) ? 1 : 5);
					break;
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_StartCultivateScript)(other)).Cnt) ? 4 : 6);
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d4;
				case 2:
					num2 ^= ((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).Cnt.GetHashCode();
					goto IL_00d4;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).ScriptId.GetHashCode();
					goto IL_0042;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					{
						if (((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).ScriptId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0042;
					}
					IL_00d4:
					num = 4;
					continue;
					IL_0042:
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
						goto __obf_state_69_default;
			__obf_state_69_default:
				if (((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).Cnt != 0)
				{
					goto __obf_state_69_0;
				}
				goto IL_006a;
			__obf_state_69_3:
				if (_unknownFields != null)
				{
					goto __obf_state_69_5;
				}
				return;
			__obf_state_69_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_69_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).Cnt));
				goto IL_006a;
			__obf_state_69_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).ScriptId));
				goto IL_0052;
			__obf_state_69_2:
				{
					if (((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).ScriptId != 0)
					{
						goto __obf_state_69_1;
					}
					goto IL_0052;
				}
			IL_0052:
				goto __obf_state_69_3;
			IL_006a:
				goto __obf_state_69_2;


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
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ba;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).Cnt))));
					goto IL_00ba;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).ScriptId));
					goto IL_0044;
				case 0:
					{
						if (((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).ScriptId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0044;
					}
					IL_0044:
					num = 1;
					continue;
					IL_00ba:
					num = 0;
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
						goto __obf_state_70_default;
			__obf_state_70_4:
				((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).ScriptId = (((Cfg.Taskconf.TaskCondition_StartCultivateScript)(other)).ScriptId);
				goto IL_0080;
			__obf_state_70_default:
				if (((Cfg.Taskconf.TaskCondition_StartCultivateScript)(other)).Cnt != 0)
				{
					goto __obf_state_70_3;
				}
				goto IL_0078;
			__obf_state_70_3:
				((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_StartCultivateScript)(other)).Cnt);
				goto IL_0078;
			__obf_state_70_1:
				if (((Cfg.Taskconf.TaskCondition_StartCultivateScript)(other)).ScriptId != 0)
				{
					goto __obf_state_70_4;
				}
				goto IL_0080;
			__obf_state_70_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_70_0;
			IL_0078:
				goto __obf_state_70_1;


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
					case 2:
						((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_StartCultivateScript)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)16) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
