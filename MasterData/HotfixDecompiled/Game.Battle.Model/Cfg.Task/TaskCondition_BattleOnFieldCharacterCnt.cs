namespace Cfg.Task
{
	public sealed class TaskCondition_BattleOnFieldCharacterCnt : IMessage<TaskCondition_BattleOnFieldCharacterCnt>, IMessage, IEquatable<TaskCondition_BattleOnFieldCharacterCnt>, IDeepCloneable<TaskCondition_BattleOnFieldCharacterCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleOnFieldCharacterCnt> _parser = new MessageParser<TaskCondition_BattleOnFieldCharacterCnt>(() => new TaskCondition_BattleOnFieldCharacterCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int CharacterCntFieldNumber = 2;

		private int characterCnt_;

		public const int CompareTypeFieldNumber = 3;

		private int compareType_;

		public const int IsWinFieldNumber = 4;

		private global::Cfg.Dungeonconf.EBattleResultType isWin_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleOnFieldCharacterCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[41];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt.Descriptor;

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
		public int CharacterCnt
		{
			get
			{
				return characterCnt_;
			}
			set
			{
				characterCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CompareType
		{
			get
			{
				return compareType_;
			}
			set
			{
				compareType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Dungeonconf.EBattleResultType IsWin
		{
			get
			{
				return isWin_;
			}
			set
			{
				isWin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOnFieldCharacterCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOnFieldCharacterCnt(TaskCondition_BattleOnFieldCharacterCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			characterCnt_ = other.characterCnt_;
			compareType_ = other.compareType_;
			isWin_ = other.isWin_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleOnFieldCharacterCnt Clone()
		{
			return new TaskCondition_BattleOnFieldCharacterCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).Equals((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other as TaskCondition_BattleOnFieldCharacterCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleOnFieldCharacterCnt other)
		{
			int num = ((other == null) ? 9 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt != ((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).Cnt) ? 3 : 0);
					break;
				case 5:
					num = ((((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType == ((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).CompareType) ? 10 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(1) != 0;
				case 11:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin == ((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).IsWin) ? 2 : 4);
					break;
				case 1:
					num = ((other == this) ? 8 : 7);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt == ((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).CharacterCnt) ? 5 : 11);
					break;
				case 2:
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
					num2 ^= ((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType.GetHashCode();
					goto IL_0099;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt.GetHashCode()));
					goto IL_00eb;
				case 8:
					if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00eb;
				case 9:
					num2 ^= ((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt.GetHashCode();
					goto IL_0039;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0099;
				case 7:
					num2 ^= ((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin.GetHashCode();
					goto IL_00af;
				case 1:
					if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 7;
						continue;
					}
					goto IL_00af;
				default:
					{
						num2 = 1;
						if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt != 0)
						{
							num = 9;
							continue;
						}
						goto IL_0039;
					}
					IL_00eb:
					num = 5;
					continue;
					IL_00af:
					num = 3;
					continue;
					IL_0099:
					num = 1;
					continue;
					IL_0039:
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
						goto __obf_state_322_default;
			__obf_state_322_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType));
				goto IL_01a9;
			__obf_state_322_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt));
				goto IL_0039;
			__obf_state_322_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_322_0:
				if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_322_8;
				}
				goto IL_0104;
			__obf_state_322_7:
				if (_unknownFields != null)
				{
					goto __obf_state_322_4;
				}
				return;
			__obf_state_322_5:
				if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt != 0)
				{
					goto __obf_state_322_1;
				}
				goto IL_0099;
			__obf_state_322_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt));
				goto IL_0099;
			__obf_state_322_2:
				if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType != 0)
				{
					goto __obf_state_322_3;
				}
				goto IL_01a9;
			__obf_state_322_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin));
				goto IL_0104;
			__obf_state_322_default:
				{
					if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt != 0)
					{
						goto __obf_state_322_9;
					}
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_322_5;
			IL_0099:
				goto __obf_state_322_2;
			IL_01a9:
				goto __obf_state_322_0;
			IL_0104:
				goto __obf_state_322_7;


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
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 6;
						continue;
					}
					goto IL_01d8;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType))));
					goto IL_01cd;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin))));
					goto IL_01d8;
				case 2:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01cd;
				case 4:
					if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0041;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0121;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt))));
					goto IL_0041;
				case 1:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt))));
						goto IL_0121;
					}
					IL_01cd:
					num = 0;
					continue;
					IL_0121:
					num = 4;
					continue;
					IL_0041:
					num = 3;
					continue;
					IL_01d8:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleOnFieldCharacterCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_323_default;
			__obf_state_323_2:
				((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt = (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).CharacterCnt);
				goto IL_00c3;
			__obf_state_323_0:
				((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)((int)((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).IsWin);
				goto IL_00ad;
			__obf_state_323_default:
				if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).Cnt != 0)
				{
					goto __obf_state_323_3;
				}
				goto IL_00d9;
			__obf_state_323_8:
				if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).CharacterCnt != 0)
				{
					goto __obf_state_323_2;
				}
				goto IL_00c3;
			__obf_state_323_5:
				if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).CompareType != 0)
				{
					goto __obf_state_323_1;
				}
				goto IL_0074;
			__obf_state_323_1:
				((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType = (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).CompareType);
				goto IL_0074;
			__obf_state_323_3:
				((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).Cnt);
				goto IL_00d9;
			__obf_state_323_6:
				if (((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(other)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_323_0;
				}
				goto IL_00ad;
			__obf_state_323_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ad:
				goto __obf_state_323_4;
			IL_0074:
				goto __obf_state_323_6;
			IL_00c3:
				goto __obf_state_323_5;
			IL_00d9:
				goto __obf_state_323_8;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 2:
						((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						num = ((num2 == (uint)(24)) ? 10 : 0);
						continue;
					case 1:
						((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_00da;
						}
						num = 1;
						continue;
					case 10:
						((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)16) ? 8 : 5);
						continue;
					case 0:
						if (num2 == (uint)32)
						{
							num = 2;
							continue;
						}
						goto IL_00da;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((Cfg.Task.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						{
							num = ((num2 == (uint)8) ? 7 : 6);
							continue;
						}
						IL_00da:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
