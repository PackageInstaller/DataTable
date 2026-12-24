namespace Cfg.Task
{
	public sealed class TaskCondition_BattleVtypeUltimateSkillCnt : IMessage<TaskCondition_BattleVtypeUltimateSkillCnt>, IMessage, IEquatable<TaskCondition_BattleVtypeUltimateSkillCnt>, IDeepCloneable<TaskCondition_BattleVtypeUltimateSkillCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleVtypeUltimateSkillCnt> _parser = new MessageParser<TaskCondition_BattleVtypeUltimateSkillCnt>(() => new TaskCondition_BattleVtypeUltimateSkillCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int VtypeFieldNumber = 2;

		private int vtype_;

		public const int UltimateSkillCntFieldNumber = 3;

		private int ultimateSkillCnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleVtypeUltimateSkillCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[2107430259 ^ 0x7D9CD543];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt.Descriptor;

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
		public int UltimateSkillCnt
		{
			get
			{
				return ultimateSkillCnt_;
			}
			set
			{
				ultimateSkillCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleVtypeUltimateSkillCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleVtypeUltimateSkillCnt(TaskCondition_BattleVtypeUltimateSkillCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			vtype_ = other.vtype_;
			ultimateSkillCnt_ = other.ultimateSkillCnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleVtypeUltimateSkillCnt Clone()
		{
			return new TaskCondition_BattleVtypeUltimateSkillCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Equals((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(other as TaskCondition_BattleVtypeUltimateSkillCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleVtypeUltimateSkillCnt other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 7 : 8);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype != ((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Vtype) ? 2 : 6);
					break;
				case 8:
					num = ((((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt != ((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Cnt) ? 1 : 0);
					break;
				case 6:
					num = ((((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt == ((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).UltimateSkillCnt) ? 3 : 9);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 3:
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
				case 4:
					num2 ^= ((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt.GetHashCode();
					goto IL_0036;
				case 1:
					if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0068;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0036;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype.GetHashCode()));
					goto IL_0068;
				case 5:
					if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00ae;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					{
						num2 ^= ((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt.GetHashCode();
						goto IL_00ae;
					}
					IL_0036:
					num = 1;
					continue;
					IL_00ae:
					num = 6;
					continue;
					IL_0068:
					num = 5;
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
						goto __obf_state_336_default;
			__obf_state_336_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype));
				goto IL_0059;
			__obf_state_336_3:
				if (_unknownFields != null)
				{
					goto __obf_state_336_1;
				}
				return;
			__obf_state_336_2:
				if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt != 0)
				{
					goto __obf_state_336_7;
				}
				goto IL_0134;
			__obf_state_336_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt));
				goto IL_0079;
			__obf_state_336_default:
				if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt != 0)
				{
					goto __obf_state_336_6;
				}
				goto IL_0079;
			__obf_state_336_5:
				if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype != 0)
				{
					goto __obf_state_336_4;
				}
				goto IL_0059;
			__obf_state_336_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt));
				goto IL_0134;
			__obf_state_336_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0059:
				goto __obf_state_336_2;
			IL_0079:
				goto __obf_state_336_5;
			IL_0134:
				goto __obf_state_336_3;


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
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype))));
					goto IL_00b1;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0142;
				case 0:
					if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00bc;
				case 2:
					if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b1;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt));
					goto IL_0142;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt))));
					goto IL_00bc;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 6:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00b1:
					num = 0;
					continue;
					IL_0142:
					num = 2;
					continue;
					IL_00bc:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleVtypeUltimateSkillCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_337_default;
			__obf_state_337_6:
				((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype = (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Vtype);
				goto IL_00c6;
			__obf_state_337_5:
				((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Cnt);
				goto IL_002f;
			__obf_state_337_4:
				if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).UltimateSkillCnt != 0)
				{
					goto __obf_state_337_1;
				}
				goto IL_0077;
			__obf_state_337_default:
				if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Cnt != 0)
				{
					goto __obf_state_337_5;
				}
				goto IL_002f;
			__obf_state_337_1:
				((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt = (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).UltimateSkillCnt);
				goto IL_0077;
			__obf_state_337_0:
				if (((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Vtype != 0)
				{
					goto __obf_state_337_6;
				}
				goto IL_00c6;
			__obf_state_337_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_337_0;
			IL_00c6:
				goto __obf_state_337_4;
			IL_0077:
				goto __obf_state_337_2;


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
					case 2:
						num = ((num2 != (uint)(24)) ? 7 : 1);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 2 : 3);
						continue;
					case 3:
						((Cfg.Task.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 4);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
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
