namespace Cfg.Task
{
	public sealed class TaskCondition_TotalPvpArenaWinCnt : IMessage<TaskCondition_TotalPvpArenaWinCnt>, IMessage, IEquatable<TaskCondition_TotalPvpArenaWinCnt>, IDeepCloneable<TaskCondition_TotalPvpArenaWinCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_TotalPvpArenaWinCnt> _parser = new MessageParser<TaskCondition_TotalPvpArenaWinCnt>(() => new TaskCondition_TotalPvpArenaWinCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_TotalPvpArenaWinCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[21];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_TotalPvpArenaWinCnt.Descriptor;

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
		public TaskCondition_TotalPvpArenaWinCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_TotalPvpArenaWinCnt(TaskCondition_TotalPvpArenaWinCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_TotalPvpArenaWinCnt Clone()
		{
			return new TaskCondition_TotalPvpArenaWinCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(this)).Equals((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(other as TaskCondition_TotalPvpArenaWinCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_TotalPvpArenaWinCnt other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other != this) ? 3 : 0);
					break;
				case 3:
					num = ((((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(other)).Cnt) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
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
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt.GetHashCode();
					goto IL_0030;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0030;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0030:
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
						goto __obf_state_287_default;
			__obf_state_287_2:
				if (_unknownFields != null)
				{
					goto __obf_state_287_1;
				}
				return;
			__obf_state_287_default:
				if (((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt != 0)
				{
					goto __obf_state_287_0;
				}
				goto IL_0028;
			__obf_state_287_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt));
				goto IL_0028;
			__obf_state_287_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0028:
				goto __obf_state_287_2;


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
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_002b;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt))))));
						goto IL_002b;
					}
					IL_002b:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_TotalPvpArenaWinCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_288_default;
			__obf_state_288_0:
				((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(other)).Cnt);
				goto IL_0059;
			__obf_state_288_default:
				if (((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(other)).Cnt != 0)
				{
					goto __obf_state_288_0;
				}
				goto IL_0059;
			__obf_state_288_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_288_2;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 1:
						((Cfg.Task.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
