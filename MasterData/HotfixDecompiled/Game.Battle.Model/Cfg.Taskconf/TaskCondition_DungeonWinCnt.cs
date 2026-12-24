namespace Cfg.Taskconf
{
	public sealed class TaskCondition_DungeonWinCnt : IMessage<TaskCondition_DungeonWinCnt>, IMessage, IEquatable<TaskCondition_DungeonWinCnt>, IDeepCloneable<TaskCondition_DungeonWinCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_DungeonWinCnt> _parser = new MessageParser<TaskCondition_DungeonWinCnt>(() => new TaskCondition_DungeonWinCnt());

		private UnknownFieldSet _unknownFields;

		public const int WinCntFieldNumber = 1;

		private int winCnt_;

		public const int DungeonIdFieldNumber = 2;

		private int dungeonId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_DungeonWinCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_DungeonWinCnt.Descriptor;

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
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_DungeonWinCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_DungeonWinCnt(TaskCondition_DungeonWinCnt other)
			: this()
		{
			winCnt_ = other.winCnt_;
			dungeonId_ = other.dungeonId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_DungeonWinCnt Clone()
		{
			return new TaskCondition_DungeonWinCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(other as TaskCondition_DungeonWinCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_DungeonWinCnt other)
		{
			int num = ((other == null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).WinCnt == ((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(other)).WinCnt) ? 2 : 6);
					break;
				case 7:
					num = ((other == this) ? 1 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).DungeonId == ((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(other)).DungeonId) ? 3 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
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
				case 0:
					if (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).DungeonId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0061;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).WinCnt.GetHashCode()));
					goto IL_00cc;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).WinCnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00cc;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).DungeonId.GetHashCode();
						goto IL_0061;
					}
					IL_0061:
					num = 5;
					continue;
					IL_00cc:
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
						goto __obf_state_59_default;
			__obf_state_59_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).WinCnt));
				goto IL_0064;
			__obf_state_59_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_59_1:
				if (_unknownFields != null)
				{
					goto __obf_state_59_0;
				}
				return;
			__obf_state_59_4:
				if (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).DungeonId != 0)
				{
					goto __obf_state_59_2;
				}
				goto IL_00dd;
			__obf_state_59_default:
				if (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).WinCnt != 0)
				{
					goto __obf_state_59_3;
				}
				goto IL_0064;
			__obf_state_59_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).DungeonId));
					goto IL_00dd;
				}
			IL_00dd:
				goto __obf_state_59_1;
			IL_0064:
				goto __obf_state_59_4;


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
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).WinCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e6;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).DungeonId));
					goto IL_007a;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).WinCnt));
					goto IL_00e6;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).DungeonId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_007a;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00e6:
					num = 5;
					continue;
					IL_007a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_DungeonWinCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_60_default;
			__obf_state_60_4:
				((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).WinCnt = (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(other)).WinCnt);
				goto IL_0034;
			__obf_state_60_0:
				((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).DungeonId = (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(other)).DungeonId);
				goto IL_002c;
			__obf_state_60_2:
				if (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(other)).DungeonId != 0)
				{
					goto __obf_state_60_0;
				}
				goto IL_002c;
			__obf_state_60_default:
				if (((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(other)).WinCnt != 0)
				{
					goto __obf_state_60_4;
				}
				goto IL_0034;
			__obf_state_60_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_60_2;
			IL_002c:
				goto __obf_state_60_3;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 5);
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Taskconf.TaskCondition_DungeonWinCnt)(this)).WinCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)16) ? 2 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
