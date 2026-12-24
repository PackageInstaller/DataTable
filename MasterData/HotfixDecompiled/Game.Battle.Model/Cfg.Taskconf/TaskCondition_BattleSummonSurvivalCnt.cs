namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BattleSummonSurvivalCnt : IMessage<TaskCondition_BattleSummonSurvivalCnt>, IMessage, IEquatable<TaskCondition_BattleSummonSurvivalCnt>, IDeepCloneable<TaskCondition_BattleSummonSurvivalCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleSummonSurvivalCnt> _parser = new MessageParser<TaskCondition_BattleSummonSurvivalCnt>(() => new TaskCondition_BattleSummonSurvivalCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int VtypeFieldNumber = 2;

		private int vtype_;

		public const int SummonSurvivalCntFieldNumber = 3;

		private int summonSurvivalCnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleSummonSurvivalCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[42];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt.Descriptor;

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
		public int Vtype
		{
			get
			{
				return vtype_;
			}
			set
			{
				vtype_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SummonSurvivalCnt
		{
			get
			{
				return summonSurvivalCnt_;
			}
			set
			{
				summonSurvivalCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSummonSurvivalCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSummonSurvivalCnt(TaskCondition_BattleSummonSurvivalCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			vtype_ = other.vtype_;
			summonSurvivalCnt_ = other.summonSurvivalCnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleSummonSurvivalCnt Clone()
		{
			return new TaskCondition_BattleSummonSurvivalCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(other as TaskCondition_BattleSummonSurvivalCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleSummonSurvivalCnt other)
		{
			int num = ((other != null) ? 8 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((other != this) ? 9 : 3);
					break;
				case 7:
					num = ((((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt == ((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(other)).SummonSurvivalCnt) ? 4 : 1);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(other)).Cnt) ? 6 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype == ((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(other)).Vtype) ? 7 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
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
				case 7:
					if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0058;
				case 4:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt.GetHashCode();
					goto IL_00b5;
				case 5:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt.GetHashCode();
					goto IL_0078;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0078;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b5;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype.GetHashCode();
					goto IL_0058;
				case 6:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00b5:
					num = 7;
					continue;
					IL_0058:
					num = 0;
					continue;
					IL_0078:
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
						goto __obf_state_121_default;
			__obf_state_121_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt));
				goto IL_00fe;
			__obf_state_121_7:
				if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype != 0)
				{
					goto __obf_state_121_6;
				}
				goto IL_0073;
			__obf_state_121_2:
				if (_unknownFields != null)
				{
					goto __obf_state_121_4;
				}
				return;
			__obf_state_121_3:
				if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt != 0)
				{
					goto __obf_state_121_0;
				}
				goto IL_00fe;
			__obf_state_121_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt));
				goto IL_00f3;
			__obf_state_121_default:
				if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt != 0)
				{
					goto __obf_state_121_5;
				}
				goto IL_00f3;
			__obf_state_121_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype));
				goto IL_0073;
			__obf_state_121_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00fe:
				goto __obf_state_121_2;
			IL_00f3:
				goto __obf_state_121_7;
			IL_0073:
				goto __obf_state_121_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt))))));
					goto IL_003e;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00e0;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype));
					goto IL_00e0;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a0;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt));
						goto IL_00a0;
					}
					IL_00a0:
					num = 3;
					continue;
					IL_003e:
					num = 7;
					continue;
					IL_00e0:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleSummonSurvivalCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_122_default;
			__obf_state_122_default:
				if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(other)).Cnt != 0)
				{
					goto __obf_state_122_0;
				}
				goto IL_0090;
			__obf_state_122_0:
				((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(other)).Cnt);
				goto IL_0090;
			__obf_state_122_1:
				((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt = (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(other)).SummonSurvivalCnt);
				goto IL_0041;
			__obf_state_122_6:
				if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(other)).Vtype != 0)
				{
					goto __obf_state_122_3;
				}
				goto IL_00be;
			__obf_state_122_3:
				((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype = (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(other)).Vtype);
				goto IL_00be;
			__obf_state_122_5:
				if (((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(other)).SummonSurvivalCnt != 0)
				{
					goto __obf_state_122_1;
				}
				goto IL_0041;
			__obf_state_122_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0090:
				goto __obf_state_122_6;
			IL_00be:
				goto __obf_state_122_5;
			IL_0041:
				goto __obf_state_122_2;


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
						num = ((num2 == (uint)16) ? 4 : 7);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 2:
						((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Taskconf.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 7:
						num = ((num2 != (uint)(24)) ? 5 : 3);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
