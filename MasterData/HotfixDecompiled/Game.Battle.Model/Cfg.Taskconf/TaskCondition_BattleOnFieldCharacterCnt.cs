namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[37];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other as TaskCondition_BattleOnFieldCharacterCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleOnFieldCharacterCnt other)
		{
			int num = ((other == null) ? 9 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin == ((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).IsWin) ? 2 : 10);
					break;
				case 1:
					num = ((other != this) ? 0 : 3);
					break;
				case 5:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType == ((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).CompareType) ? 6 : 4);
					break;
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt != ((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).CharacterCnt) ? 8 : 5);
					break;
				case 0:
					num = ((((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).Cnt) ? 11 : 7);
					break;
				case 11:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 7;
						continue;
					}
					goto IL_00e9;
				case 7:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin.GetHashCode();
					goto IL_00e9;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_014d;
				case 9:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType.GetHashCode();
					goto IL_0046;
				case 3:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0046;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_011f;
				case 2:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt.GetHashCode();
					goto IL_014d;
				case 1:
					{
						num2 ^= ((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt.GetHashCode();
						goto IL_011f;
					}
					IL_011f:
					num = 5;
					continue;
					IL_0046:
					num = 6;
					continue;
					IL_00e9:
					num = 3;
					continue;
					IL_014d:
					num = 4;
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
						goto __obf_state_111_default;
			__obf_state_111_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType));
				goto IL_006f;
			__obf_state_111_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin));
				goto IL_008a;
			__obf_state_111_5:
				if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType != 0)
				{
					goto __obf_state_111_0;
				}
				goto IL_006f;
			__obf_state_111_default:
				if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt != 0)
				{
					goto __obf_state_111_1;
				}
				goto IL_0101;
			__obf_state_111_8:
				if (_unknownFields != null)
				{
					goto __obf_state_111_9;
				}
				return;
			__obf_state_111_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt));
				goto IL_0101;
			__obf_state_111_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_111_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt));
				goto IL_0181;
			__obf_state_111_3:
				if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt != 0)
				{
					goto __obf_state_111_4;
				}
				goto IL_0181;
			__obf_state_111_2:
				{
					if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						goto __obf_state_111_7;
					}
					goto IL_008a;
				}
			IL_006f:
				goto __obf_state_111_2;
			IL_0181:
				goto __obf_state_111_5;
			IL_008a:
				goto __obf_state_111_8;
			IL_0101:
				goto __obf_state_111_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f9;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin));
					goto IL_0185;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c3;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt))));
					goto IL_00c3;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0104;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType));
					goto IL_00f9;
				case 0:
					if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 4;
						continue;
					}
					goto IL_0185;
				case 9:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt));
						goto IL_0104;
					}
					IL_0185:
					num = 5;
					continue;
					IL_0104:
					num = 8;
					continue;
					IL_00c3:
					num = 3;
					continue;
					IL_00f9:
					num = 0;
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
						goto __obf_state_112_default;
			__obf_state_112_default:
				if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).Cnt != 0)
				{
					goto __obf_state_112_2;
				}
				goto IL_013a;
			__obf_state_112_3:
				if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).CompareType != 0)
				{
					goto __obf_state_112_6;
				}
				goto IL_0064;
			__obf_state_112_6:
				((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType = (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).CompareType);
				goto IL_0064;
			__obf_state_112_2:
				((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).Cnt);
				goto IL_013a;
			__obf_state_112_7:
				if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).CharacterCnt != 0)
				{
					goto __obf_state_112_8;
				}
				goto IL_0054;
			__obf_state_112_5:
				((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)((int)((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).IsWin);
				goto IL_005c;
			__obf_state_112_1:
				if (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_112_5;
				}
				goto IL_005c;
			__obf_state_112_8:
				((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt = (((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(other)).CharacterCnt);
				goto IL_0054;
			__obf_state_112_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0064:
				goto __obf_state_112_1;
			IL_005c:
				goto __obf_state_112_4;
			IL_0054:
				goto __obf_state_112_3;
			IL_013a:
				goto __obf_state_112_7;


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
					case 3:
						((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CharacterCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)16)
						{
							goto IL_009b;
						}
						num = 3;
						continue;
					default:
						num = ((num2 > (uint)16) ? 8 : 6);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 8:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 9 : 5);
						continue;
					case 0:
						((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).CompareType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.Taskconf.TaskCondition_BattleOnFieldCharacterCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						if (num2 == (uint)32)
						{
							num = 0;
							continue;
						}
						goto IL_009b;
					case 6:
						{
							num = ((num2 == (uint)8) ? 7 : 4);
							continue;
						}
						IL_009b:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
