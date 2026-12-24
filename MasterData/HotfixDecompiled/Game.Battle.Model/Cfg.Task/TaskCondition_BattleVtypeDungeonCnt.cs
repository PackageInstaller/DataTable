namespace Cfg.Task
{
	public sealed class TaskCondition_BattleVtypeDungeonCnt : IMessage<TaskCondition_BattleVtypeDungeonCnt>, IMessage, IEquatable<TaskCondition_BattleVtypeDungeonCnt>, IDeepCloneable<TaskCondition_BattleVtypeDungeonCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleVtypeDungeonCnt> _parser = new MessageParser<TaskCondition_BattleVtypeDungeonCnt>(() => new TaskCondition_BattleVtypeDungeonCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int VtypeFieldNumber = 2;

		private int vtype_;

		public const int DungeonIdFieldNumber = 3;

		private int dungeonId_;

		public const int BattleResultFieldNumber = 4;

		private global::Cfg.Dungeonconf.EBattleResultType battleResult_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleVtypeDungeonCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1701099547), (-457783901))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleVtypeDungeonCnt.Descriptor;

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
		public global::Cfg.Dungeonconf.EBattleResultType BattleResult
		{
			get
			{
				return battleResult_;
			}
			set
			{
				battleResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleVtypeDungeonCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleVtypeDungeonCnt(TaskCondition_BattleVtypeDungeonCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			vtype_ = other.vtype_;
			dungeonId_ = other.dungeonId_;
			battleResult_ = other.battleResult_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleVtypeDungeonCnt Clone()
		{
			return new TaskCondition_BattleVtypeDungeonCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Equals((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other as TaskCondition_BattleVtypeDungeonCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleVtypeDungeonCnt other)
		{
			int num = ((other != null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).DungeonId == ((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).DungeonId) ? 1 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 7 : 11);
					break;
				case 7:
					num = ((((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt != ((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).Cnt) ? 3 : 2);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype != ((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).Vtype) ? 9 : 8);
					break;
				case 11:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult == ((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).BattleResult) ? 0 : 10);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 ^= ((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).DungeonId.GetHashCode();
					goto IL_017c;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype.GetHashCode();
					goto IL_0069;
				case 5:
					if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).DungeonId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_017c;
				case 7:
					num2 ^= ((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt.GetHashCode();
					goto IL_00c1;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 8:
					if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0069;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00c1;
				case 3:
					if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 1;
						continue;
					}
					goto IL_00f3;
				case 1:
					{
						num2 ^= ((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult.GetHashCode();
						goto IL_00f3;
					}
					IL_0069:
					num = 5;
					continue;
					IL_00f3:
					num = 0;
					continue;
					IL_017c:
					num = 3;
					continue;
					IL_00c1:
					num = 8;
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
						goto __obf_state_338_default;
			__obf_state_338_default:
				if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt != 0)
				{
					goto __obf_state_338_7;
				}
				goto IL_01b3;
			__obf_state_338_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).DungeonId));
				goto IL_011b;
			__obf_state_338_4:
				if (_unknownFields != null)
				{
					goto __obf_state_338_3;
				}
				return;
			__obf_state_338_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_338_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult));
				goto IL_0193;
			__obf_state_338_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype));
				goto IL_009c;
			__obf_state_338_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt));
				goto IL_01b3;
			__obf_state_338_5:
				if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_338_1;
				}
				goto IL_0193;
			__obf_state_338_2:
				if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype != 0)
				{
					goto __obf_state_338_0;
				}
				goto IL_009c;
			__obf_state_338_8:
				{
					if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).DungeonId != 0)
					{
						goto __obf_state_338_9;
					}
					goto IL_011b;
				}
			IL_011b:
				goto __obf_state_338_5;
			IL_009c:
				goto __obf_state_338_8;
			IL_0193:
				goto __obf_state_338_4;
			IL_01b3:
				goto __obf_state_338_2;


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
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).DungeonId))))));
					goto IL_00e1;
				case 5:
					if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 3;
						continue;
					}
					goto IL_018a;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult))));
					goto IL_018a;
				case 7:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype))));
					goto IL_01cd;
				case 6:
					if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).DungeonId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00e1;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt))));
					goto IL_01e3;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01e3;
				case 0:
					{
						if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype != 0)
						{
							num = 2;
							continue;
						}
						goto IL_01cd;
					}
					IL_018a:
					num = 7;
					continue;
					IL_01e3:
					num = 0;
					continue;
					IL_01cd:
					num = 6;
					continue;
					IL_00e1:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleVtypeDungeonCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_339_default;
			__obf_state_339_2:
				((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype = (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).Vtype);
				goto IL_00c6;
			__obf_state_339_3:
				((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).Cnt);
				goto IL_0101;
			__obf_state_339_0:
				((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult = (Cfg.Dungeonconf.EBattleResultType)((int)((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).BattleResult);
				goto IL_0092;
			__obf_state_339_default:
				if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).Cnt != 0)
				{
					goto __obf_state_339_3;
				}
				goto IL_0101;
			__obf_state_339_5:
				if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).Vtype != 0)
				{
					goto __obf_state_339_2;
				}
				goto IL_00c6;
			__obf_state_339_6:
				if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).DungeonId != 0)
				{
					goto __obf_state_339_4;
				}
				goto IL_0057;
			__obf_state_339_4:
				((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).DungeonId = (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).DungeonId);
				goto IL_0057;
			__obf_state_339_1:
				if (((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(other)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_339_0;
				}
				goto IL_0092;
			__obf_state_339_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0101:
				goto __obf_state_339_5;
			IL_0057:
				goto __obf_state_339_1;
			IL_00c6:
				goto __obf_state_339_6;
			IL_0092:
				goto __obf_state_339_8;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 8:
						((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 10:
						if (num2 != (uint)32)
						{
							goto IL_00f6;
						}
						num = 8;
						continue;
					case 6:
						num = ((num2 != (uint)8) ? 2 : 5);
						continue;
					case 2:
						if (num2 == (uint)16)
						{
							num = 1;
							continue;
						}
						goto IL_00f6;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)(24)) ? 10 : 9);
						continue;
					case 1:
						((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Task.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						{
							num = ((num2 > (uint)16) ? 3 : 6);
							continue;
						}
						IL_00f6:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
