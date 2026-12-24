namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[44];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(other as TaskCondition_BattleVtypeUltimateSkillCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleVtypeUltimateSkillCnt other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype != ((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Vtype) ? 5 : 3);
					break;
				case 6:
					num = ((((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Cnt) ? 7 : 2);
					break;
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt == ((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).UltimateSkillCnt) ? 8 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 6 : 9);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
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
					if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00d4;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0121;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt.GetHashCode();
					goto IL_0121;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt.GetHashCode()));
					goto IL_00d4;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype.GetHashCode()));
						goto IL_00b1;
					}
					IL_00b1:
					num = 0;
					continue;
					IL_0121:
					num = 4;
					continue;
					IL_00d4:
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
						goto __obf_state_125_default;
			__obf_state_125_4:
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt != 0)
				{
					goto __obf_state_125_7;
				}
				goto IL_0147;
			__obf_state_125_3:
				if (_unknownFields != null)
				{
					goto __obf_state_125_0;
				}
				return;
			__obf_state_125_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt));
				goto IL_0147;
			__obf_state_125_default:
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt != 0)
				{
					goto __obf_state_125_6;
				}
				goto IL_002e;
			__obf_state_125_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_125_5:
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype != 0)
				{
					goto __obf_state_125_1;
				}
				goto IL_013c;
			__obf_state_125_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt));
				goto IL_002e;
			__obf_state_125_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype));
					goto IL_013c;
				}
			IL_0147:
				goto __obf_state_125_3;
			IL_013c:
				goto __obf_state_125_4;
			IL_002e:
				goto __obf_state_125_5;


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
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00dc;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt));
					goto IL_00dc;
				case 2:
					if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e7;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00b9;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt))));
					goto IL_00b9;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype))))));
						goto IL_00e7;
					}
					IL_00b9:
					num = 2;
					continue;
					IL_00dc:
					num = 5;
					continue;
					IL_00e7:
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
						goto __obf_state_126_default;
			__obf_state_126_5:
				((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Cnt);
				goto IL_00c5;
			__obf_state_126_6:
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Vtype != 0)
				{
					goto __obf_state_126_2;
				}
				goto IL_00b9;
			__obf_state_126_1:
				((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt = (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).UltimateSkillCnt);
				goto IL_00db;
			__obf_state_126_0:
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).UltimateSkillCnt != 0)
				{
					goto __obf_state_126_1;
				}
				goto IL_00db;
			__obf_state_126_default:
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Cnt != 0)
				{
					goto __obf_state_126_5;
				}
				goto IL_00c5;
			__obf_state_126_2:
				((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype = (((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(other)).Vtype);
				goto IL_00b9;
			__obf_state_126_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b9:
				goto __obf_state_126_0;
			IL_00db:
				goto __obf_state_126_3;
			IL_00c5:
				goto __obf_state_126_6;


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
					case 5:
						num = ((num2 != (uint)(24)) ? 7 : 6);
						continue;
					case 1:
						((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 5 : 0);
						continue;
					case 6:
						((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).UltimateSkillCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Taskconf.TaskCondition_BattleVtypeUltimateSkillCnt)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
