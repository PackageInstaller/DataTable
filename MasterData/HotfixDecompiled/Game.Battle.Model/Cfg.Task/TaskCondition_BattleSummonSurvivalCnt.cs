namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[46];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleSummonSurvivalCnt.Descriptor;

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
			return ((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Equals((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(other as TaskCondition_BattleSummonSurvivalCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleSummonSurvivalCnt other)
		{
			int num = ((other == null) ? 1 : 3);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(other)).Cnt) ? 5 : 7);
					break;
				case 0:
					num = ((((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt == ((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(other)).SummonSurvivalCnt) ? 2 : 4);
					break;
				case 5:
					num = ((((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype == ((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(other)).Vtype) ? 0 : 9);
					break;
				case 3:
					num = ((other == this) ? 8 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 8:
					return (byte)(1) != 0;
				case 2:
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
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt.GetHashCode()));
					goto IL_00c1;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c1;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype != 0)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt.GetHashCode()));
					goto IL_0036;
				case 6:
					if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0036;
				case 5:
					{
						num2 ^= ((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype.GetHashCode();
						goto IL_002e;
					}
					IL_0036:
					num = 4;
					continue;
					IL_00c1:
					num = 7;
					continue;
					IL_002e:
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
						goto __obf_state_332_default;
			__obf_state_332_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_332_7:
				if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype != 0)
				{
					goto __obf_state_332_0;
				}
				goto IL_0097;
			__obf_state_332_default:
				if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt != 0)
				{
					goto __obf_state_332_6;
				}
				goto IL_0054;
			__obf_state_332_4:
				if (_unknownFields != null)
				{
					goto __obf_state_332_3;
				}
				return;
			__obf_state_332_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt));
				goto IL_0115;
			__obf_state_332_2:
				if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt != 0)
				{
					goto __obf_state_332_5;
				}
				goto IL_0115;
			__obf_state_332_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt));
				goto IL_0054;
			__obf_state_332_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype));
					goto IL_0097;
				}
			IL_0115:
				goto __obf_state_332_4;
			IL_0097:
				goto __obf_state_332_2;
			IL_0054:
				goto __obf_state_332_7;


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
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt))))));
					goto IL_0031;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00da;
				case 6:
					if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00e5;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype));
					goto IL_00da;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0031;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt));
						goto IL_00e5;
					}
					IL_0031:
					num = 3;
					continue;
					IL_00e5:
					num = 7;
					continue;
					IL_00da:
					num = 6;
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
						goto __obf_state_333_default;
			__obf_state_333_1:
				if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(other)).SummonSurvivalCnt != 0)
				{
					goto __obf_state_333_5;
				}
				goto IL_00ab;
			__obf_state_333_5:
				((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt = (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(other)).SummonSurvivalCnt);
				goto IL_00ab;
			__obf_state_333_default:
				if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(other)).Cnt != 0)
				{
					goto __obf_state_333_4;
				}
				goto IL_00b6;
			__obf_state_333_0:
				((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype = (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(other)).Vtype);
				goto IL_00cc;
			__obf_state_333_4:
				((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(other)).Cnt);
				goto IL_00b6;
			__obf_state_333_3:
				if (((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(other)).Vtype != 0)
				{
					goto __obf_state_333_0;
				}
				goto IL_00cc;
			__obf_state_333_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00cc:
				goto __obf_state_333_1;
			IL_00ab:
				goto __obf_state_333_6;
			IL_00b6:
				goto __obf_state_333_3;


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
					default:
						num = ((num2 == (uint)8) ? 6 : 1);
						continue;
					case 7:
						num = ((num2 != (uint)(24)) ? 5 : 4);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).SummonSurvivalCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Task.TaskCondition_BattleSummonSurvivalCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)16) ? 7 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
