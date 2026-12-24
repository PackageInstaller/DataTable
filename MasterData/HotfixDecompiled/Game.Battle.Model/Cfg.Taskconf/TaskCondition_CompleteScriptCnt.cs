namespace Cfg.Taskconf
{
	public sealed class TaskCondition_CompleteScriptCnt : IMessage<TaskCondition_CompleteScriptCnt>, IMessage, IEquatable<TaskCondition_CompleteScriptCnt>, IDeepCloneable<TaskCondition_CompleteScriptCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CompleteScriptCnt> _parser = new MessageParser<TaskCondition_CompleteScriptCnt>(() => new TaskCondition_CompleteScriptCnt());

		private UnknownFieldSet _unknownFields;

		public const int WinCntFieldNumber = 1;

		private int winCnt_;

		public const int ScriptIdFieldNumber = 2;

		private int scriptId_;

		public const int DifficultyFieldNumber = 3;

		private int difficulty_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CompleteScriptCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_CompleteScriptCnt.Descriptor;

		[DebuggerNonUserCode]
		public int WinCnt
		{
			get
			{
				return winCnt_;
			}
			set
			{
				winCnt_ = value;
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
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteScriptCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteScriptCnt(TaskCondition_CompleteScriptCnt other)
			: this()
		{
			winCnt_ = other.winCnt_;
			scriptId_ = other.scriptId_;
			difficulty_ = other.difficulty_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CompleteScriptCnt Clone()
		{
			return new TaskCondition_CompleteScriptCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(other as TaskCondition_CompleteScriptCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CompleteScriptCnt other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).ScriptId != ((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(other)).ScriptId) ? 8 : 3);
					break;
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).Difficulty == ((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(other)).Difficulty) ? 6 : 9);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 0 : 1);
					break;
				case 0:
					num = ((((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).WinCnt != ((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(other)).WinCnt) ? 7 : 5);
					break;
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).ScriptId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009e;
				case 7:
					num2 ^= ((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).Difficulty.GetHashCode();
					goto IL_00d6;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).Difficulty != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00d6;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).WinCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0102;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).WinCnt.GetHashCode()));
					goto IL_0102;
				case 1:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).ScriptId.GetHashCode();
						goto IL_009e;
					}
					IL_009e:
					num = 0;
					continue;
					IL_0102:
					num = 5;
					continue;
					IL_00d6:
					num = 6;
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
						goto __obf_state_55_default;
			__obf_state_55_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).WinCnt));
				goto IL_005e;
			__obf_state_55_4:
				if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).Difficulty != 0)
				{
					goto __obf_state_55_7;
				}
				goto IL_00ac;
			__obf_state_55_default:
				if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).WinCnt != 0)
				{
					goto __obf_state_55_3;
				}
				goto IL_005e;
			__obf_state_55_5:
				if (_unknownFields != null)
				{
					goto __obf_state_55_1;
				}
				return;
			__obf_state_55_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_55_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).ScriptId));
				goto IL_00a1;
			__obf_state_55_6:
				if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).ScriptId != 0)
				{
					goto __obf_state_55_2;
				}
				goto IL_00a1;
			__obf_state_55_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).Difficulty));
					goto IL_00ac;
				}
			IL_005e:
				goto __obf_state_55_6;
			IL_00a1:
				goto __obf_state_55_4;
			IL_00ac:
				goto __obf_state_55_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).ScriptId));
					goto IL_00dd;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).WinCnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_013e;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).Difficulty))))));
					goto IL_0149;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).ScriptId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00dd;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).WinCnt));
					goto IL_013e;
				case 0:
					{
						if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).Difficulty != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0149;
					}
					IL_00dd:
					num = 0;
					continue;
					IL_013e:
					num = 4;
					continue;
					IL_0149:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CompleteScriptCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_56_default;
			__obf_state_56_6:
				((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).WinCnt = (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(other)).WinCnt);
				goto IL_0089;
			__obf_state_56_4:
				if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(other)).Difficulty != 0)
				{
					goto __obf_state_56_5;
				}
				goto IL_0095;
			__obf_state_56_0:
				((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).ScriptId = (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(other)).ScriptId);
				goto IL_00c7;
			__obf_state_56_3:
				if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(other)).ScriptId != 0)
				{
					goto __obf_state_56_0;
				}
				goto IL_00c7;
			__obf_state_56_5:
				((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).Difficulty = (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(other)).Difficulty);
				goto IL_0095;
			__obf_state_56_default:
				if (((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(other)).WinCnt != 0)
				{
					goto __obf_state_56_6;
				}
				goto IL_0089;
			__obf_state_56_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0095:
				goto __obf_state_56_1;
			IL_00c7:
				goto __obf_state_56_4;
			IL_0089:
				goto __obf_state_56_3;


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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 6 : 4);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 0 : 1);
						continue;
					case 6:
						((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).WinCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Taskconf.TaskCondition_CompleteScriptCnt)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 7);
						continue;
					}
					break;
				}
			}
		}
	}
}
