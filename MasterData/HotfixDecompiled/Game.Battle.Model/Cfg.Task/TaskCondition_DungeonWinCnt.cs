namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_DungeonWinCnt.Descriptor;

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
			return ((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).Equals((Cfg.Task.TaskCondition_DungeonWinCnt)(other as TaskCondition_DungeonWinCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_DungeonWinCnt other)
		{
			int num = ((other != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 6 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).WinCnt == ((Cfg.Task.TaskCondition_DungeonWinCnt)(other)).WinCnt) ? 1 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).DungeonId == ((Cfg.Task.TaskCondition_DungeonWinCnt)(other)).DungeonId) ? 7 : 4);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).WinCnt.GetHashCode();
					goto IL_0026;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).WinCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).DungeonId.GetHashCode();
					goto IL_00b2;
				case 4:
					{
						if (((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).DungeonId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00b2;
					}
					IL_0026:
					num = 4;
					continue;
					IL_00b2:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).WinCnt));
					goto IL_0074;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).WinCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0074;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).DungeonId));
					break;
				case 2:
					{
						if (((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).DungeonId != 0)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0074:
					num = 2;
					continue;
				}
				num = 1;
			}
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
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).DungeonId));
					goto IL_0078;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).WinCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0070;
				case 5:
					if (((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).DungeonId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0078;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).WinCnt))))));
					goto IL_0070;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0070:
					num = 5;
					continue;
					IL_0078:
					num = 0;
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
						goto __obf_state_269_default;
			__obf_state_269_default:
				if (((Cfg.Task.TaskCondition_DungeonWinCnt)(other)).WinCnt != 0)
				{
					goto __obf_state_269_0;
				}
				goto IL_0048;
			__obf_state_269_0:
				((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).WinCnt = (((Cfg.Task.TaskCondition_DungeonWinCnt)(other)).WinCnt);
				goto IL_0048;
			__obf_state_269_3:
				((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).DungeonId = (((Cfg.Task.TaskCondition_DungeonWinCnt)(other)).DungeonId);
				goto IL_0071;
			__obf_state_269_4:
				if (((Cfg.Task.TaskCondition_DungeonWinCnt)(other)).DungeonId != 0)
				{
					goto __obf_state_269_3;
				}
				goto IL_0071;
			__obf_state_269_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0048:
				goto __obf_state_269_4;
			IL_0071:
				goto __obf_state_269_2;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Task.TaskCondition_DungeonWinCnt)(this)).WinCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 4);
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
