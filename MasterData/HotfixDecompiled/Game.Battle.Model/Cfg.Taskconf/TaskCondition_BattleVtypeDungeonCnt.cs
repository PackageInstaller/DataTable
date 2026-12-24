namespace Cfg.Taskconf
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

		private static readonly FieldCodec<int> _repeated_dungeonId_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> dungeonId_ = new RepeatedField<int>();

		public const int BattleResultFieldNumber = 4;

		private global::Cfg.Dungeonconf.EBattleResultType battleResult_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleVtypeDungeonCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[45];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt.Descriptor;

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
		public RepeatedField<int> DungeonId => dungeonId_;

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
			dungeonId_ = ((RepeatedField<int>)(other.dungeonId_)).Clone();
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
			return ((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(other as TaskCondition_BattleVtypeDungeonCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleVtypeDungeonCnt other)
		{
			int num = ((other == null) ? 6 : 8);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(other)).Cnt) ? 7 : 11);
					break;
				case 8:
					num = ((other == this) ? 9 : 2);
					break;
				case 5:
					num = (((RepeatedField<int>)(dungeonId_)).Equals((RepeatedField<int>)(other.dungeonId_)) ? 3 : 1);
					break;
				case 10:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult != ((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(other)).BattleResult) ? 0 : 4);
					break;
				case 7:
					num = ((((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype != ((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(other)).Vtype) ? 10 : 5);
					break;
				case 9:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult.GetHashCode()));
					goto IL_0031;
				case 2:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt.GetHashCode();
					goto IL_0039;
				case 7:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype.GetHashCode();
					goto IL_0068;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 ^= dungeonId_.GetHashCode();
					if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 0;
						continue;
					}
					goto IL_0031;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					{
						if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0068;
					}
					IL_0039:
					num = 1;
					continue;
					IL_0031:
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
						goto __obf_state_127_default;
			__obf_state_127_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype));
				goto IL_0136;
			__obf_state_127_1:
				((RepeatedField<int>)(dungeonId_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_dungeonId_codec));
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_127_2;
				}
				goto IL_008e;
			__obf_state_127_default:
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt != 0)
				{
					goto __obf_state_127_4;
				}
				goto IL_0036;
			__obf_state_127_6:
				if (_unknownFields != null)
				{
					goto __obf_state_127_3;
				}
				return;
			__obf_state_127_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt));
				goto IL_0036;
			__obf_state_127_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult));
				goto IL_008e;
			__obf_state_127_0:
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype != 0)
				{
					goto __obf_state_127_7;
				}
				goto IL_0136;
			__obf_state_127_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0136:
				goto __obf_state_127_1;
			IL_008e:
				goto __obf_state_127_6;
			IL_0036:
				goto __obf_state_127_0;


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
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype))));
					goto IL_00db;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00db;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt))));
					goto IL_0199;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult))));
					goto IL_0164;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0199;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					{
						num2 += ((RepeatedField<int>)(dungeonId_)).CalculateSize((FieldCodec<int>)(_repeated_dungeonId_codec));
						if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
						{
							num = 2;
							continue;
						}
						goto IL_0164;
					}
					IL_00db:
					num = 6;
					continue;
					IL_0164:
					num = 5;
					continue;
					IL_0199:
					num = 0;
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
						goto __obf_state_128_default;
			__obf_state_128_default:
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(other)).Cnt != 0)
				{
					goto __obf_state_128_2;
				}
				goto IL_009e;
			__obf_state_128_3:
				((RepeatedField<int>)(dungeonId_)).Add((IEnumerable<int>)(other.dungeonId_));
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(other)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_128_6;
				}
				goto IL_003b;
			__obf_state_128_2:
				((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(other)).Cnt);
				goto IL_009e;
			__obf_state_128_0:
				if (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(other)).Vtype != 0)
				{
					goto __obf_state_128_4;
				}
				goto IL_0043;
			__obf_state_128_6:
				((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult = (Cfg.Dungeonconf.EBattleResultType)((int)((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(other)).BattleResult);
				goto IL_003b;
			__obf_state_128_4:
				((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype = (((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(other)).Vtype);
				goto IL_0043;
			__obf_state_128_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0043:
				goto __obf_state_128_3;
			IL_009e:
				goto __obf_state_128_0;
			IL_003b:
				goto __obf_state_128_1;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 2:
						((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).BattleResult = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						num = ((num2 != (uint)8) ? 11 : 7);
						continue;
					case 5:
						if (num2 != (uint)(26))
						{
							num = 8;
							continue;
						}
						goto IL_0096;
					case 4:
						((RepeatedField<int>)(dungeonId_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_dungeonId_codec));
						break;
					default:
						num = ((num2 > (uint)16) ? 3 : 9);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 7:
						((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Taskconf.TaskCondition_BattleVtypeDungeonCnt)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 == (uint)32)
						{
							num = 2;
							continue;
						}
						goto IL_0173;
					case 11:
						if (num2 == (uint)16)
						{
							num = 6;
							continue;
						}
						goto IL_0173;
					case 3:
						{
							if (num2 != (uint)(24))
							{
								num = 5;
								continue;
							}
							goto IL_0096;
						}
						IL_0173:
						num = 1;
						continue;
						IL_0096:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
