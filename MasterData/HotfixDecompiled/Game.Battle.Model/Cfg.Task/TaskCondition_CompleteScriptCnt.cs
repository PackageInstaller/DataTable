namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_CompleteScriptCnt.Descriptor;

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
			return ((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).Equals((Cfg.Task.TaskCondition_CompleteScriptCnt)(other as TaskCondition_CompleteScriptCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CompleteScriptCnt other)
		{
			int num = ((other != null) ? 8 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 8:
					num = ((other != this) ? 5 : 9);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).Difficulty != ((Cfg.Task.TaskCondition_CompleteScriptCnt)(other)).Difficulty) ? 0 : 7);
					break;
				case 3:
					num = ((((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).ScriptId != ((Cfg.Task.TaskCondition_CompleteScriptCnt)(other)).ScriptId) ? 1 : 2);
					break;
				case 9:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).WinCnt != ((Cfg.Task.TaskCondition_CompleteScriptCnt)(other)).WinCnt) ? 4 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 7:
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
				case 5:
					if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).ScriptId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0054;
				case 2:
					if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).Difficulty != 0)
					{
						num = 7;
						continue;
					}
					goto IL_002e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).WinCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d3;
				case 7:
					num2 ^= ((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).Difficulty.GetHashCode();
					goto IL_002e;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					num2 ^= ((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).ScriptId.GetHashCode();
					goto IL_0054;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					{
						num2 ^= ((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).WinCnt.GetHashCode();
						goto IL_00d3;
					}
					IL_002e:
					num = 4;
					continue;
					IL_00d3:
					num = 5;
					continue;
					IL_0054:
					num = 2;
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
						goto __obf_state_265_default;
			__obf_state_265_default:
				if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).WinCnt != 0)
				{
					goto __obf_state_265_3;
				}
				goto IL_0036;
			__obf_state_265_5:
				if (_unknownFields != null)
				{
					goto __obf_state_265_4;
				}
				return;
			__obf_state_265_2:
				if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).Difficulty != 0)
				{
					goto __obf_state_265_7;
				}
				goto IL_0130;
			__obf_state_265_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_265_0:
				if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).ScriptId != 0)
				{
					goto __obf_state_265_1;
				}
				goto IL_0055;
			__obf_state_265_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).ScriptId));
				goto IL_0055;
			__obf_state_265_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).WinCnt));
				goto IL_0036;
			__obf_state_265_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).Difficulty));
					goto IL_0130;
				}
			IL_0036:
				goto __obf_state_265_0;
			IL_0055:
				goto __obf_state_265_2;
			IL_0130:
				goto __obf_state_265_5;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).Difficulty));
					goto IL_0141;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).ScriptId));
					goto IL_00e0;
				case 0:
					if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).ScriptId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00e0;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).WinCnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00d5;
				case 3:
					if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).Difficulty != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0141;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).WinCnt));
						goto IL_00d5;
					}
					IL_00e0:
					num = 3;
					continue;
					IL_0141:
					num = 4;
					continue;
					IL_00d5:
					num = 0;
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
						goto __obf_state_266_default;
			__obf_state_266_5:
				((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).Difficulty = (((Cfg.Task.TaskCondition_CompleteScriptCnt)(other)).Difficulty);
				goto IL_0083;
			__obf_state_266_0:
				((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).ScriptId = (((Cfg.Task.TaskCondition_CompleteScriptCnt)(other)).ScriptId);
				goto IL_004a;
			__obf_state_266_2:
				((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).WinCnt = (((Cfg.Task.TaskCondition_CompleteScriptCnt)(other)).WinCnt);
				goto IL_006a;
			__obf_state_266_6:
				if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(other)).ScriptId != 0)
				{
					goto __obf_state_266_0;
				}
				goto IL_004a;
			__obf_state_266_4:
				if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(other)).Difficulty != 0)
				{
					goto __obf_state_266_5;
				}
				goto IL_0083;
			__obf_state_266_default:
				if (((Cfg.Task.TaskCondition_CompleteScriptCnt)(other)).WinCnt != 0)
				{
					goto __obf_state_266_2;
				}
				goto IL_006a;
			__obf_state_266_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004a:
				goto __obf_state_266_4;
			IL_0083:
				goto __obf_state_266_1;
			IL_006a:
				goto __obf_state_266_6;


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
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 7);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 1 : 6);
						continue;
					case 6:
						((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 3:
						((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).WinCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Task.TaskCondition_CompleteScriptCnt)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 4);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
