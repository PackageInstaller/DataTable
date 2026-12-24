namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((-225272162), (225272183))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(other as TaskCondition_TotalPvpArenaWinCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_TotalPvpArenaWinCnt other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(other)).Cnt) ? 0 : 2);
					break;
				case 3:
					num = ((other != this) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0054;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt.GetHashCode();
					goto IL_0054;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0054:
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
						goto __obf_state_81_default;
			__obf_state_81_2:
				if (_unknownFields != null)
				{
					goto __obf_state_81_1;
				}
				return;
			__obf_state_81_default:
				if (((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt != 0)
				{
					goto __obf_state_81_0;
				}
				goto IL_001e;
			__obf_state_81_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt));
				goto IL_001e;
			__obf_state_81_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_81_2;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0070;
				case 2:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt))));
						goto IL_0070;
					}
					IL_0070:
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
						goto __obf_state_82_default;
			__obf_state_82_0:
				((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(other)).Cnt);
				goto IL_001c;
			__obf_state_82_default:
				if (((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(other)).Cnt != 0)
				{
					goto __obf_state_82_0;
				}
				goto IL_001c;
			__obf_state_82_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_82_2;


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
						((Cfg.Taskconf.TaskCondition_TotalPvpArenaWinCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
