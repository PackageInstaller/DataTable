namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BattleStalementAmount : IMessage<TaskCondition_BattleStalementAmount>, IMessage, IEquatable<TaskCondition_BattleStalementAmount>, IDeepCloneable<TaskCondition_BattleStalementAmount>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleStalementAmount> _parser = new MessageParser<TaskCondition_BattleStalementAmount>(() => new TaskCondition_BattleStalementAmount());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int StalementAmountFieldNumber = 2;

		private int stalementAmount_;

		public const int CompareTypeFieldNumber = 3;

		private int compareType_;

		public const int IsWinFieldNumber = 4;

		private global::Cfg.Dungeonconf.EBattleResultType isWin_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleStalementAmount> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_BattleStalementAmount.Descriptor;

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
		public int StalementAmount
		{
			get
			{
				return stalementAmount_;
			}
			set
			{
				stalementAmount_ = value;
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
		public TaskCondition_BattleStalementAmount()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleStalementAmount(TaskCondition_BattleStalementAmount other)
			: this()
		{
			cnt_ = other.cnt_;
			stalementAmount_ = other.stalementAmount_;
			compareType_ = other.compareType_;
			isWin_ = other.isWin_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleStalementAmount Clone()
		{
			return new TaskCondition_BattleStalementAmount(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).Equals((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other as TaskCondition_BattleStalementAmount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleStalementAmount other)
		{
			int num = ((other != null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).IsWin != ((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).IsWin) ? 5 : 9);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).Cnt) ? 8 : 11);
					break;
				case 11:
					num = ((((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).StalementAmount != ((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).StalementAmount) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 3 : 6);
					break;
				case 4:
					num = ((((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).CompareType == ((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).CompareType) ? 1 : 10);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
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
				case 2:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).CompareType.GetHashCode();
					goto IL_0166;
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).IsWin.GetHashCode();
					goto IL_00a8;
				case 1:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).Cnt.GetHashCode();
					goto IL_0131;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0131;
				case 4:
					if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).CompareType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0166;
				case 3:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 7;
						continue;
					}
					goto IL_00a8;
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).StalementAmount.GetHashCode();
					goto IL_00ff;
				case 6:
					{
						if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).StalementAmount != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00ff;
					}
					IL_00ff:
					num = 4;
					continue;
					IL_00a8:
					num = 3;
					continue;
					IL_0166:
					num = 8;
					continue;
					IL_0131:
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
						goto __obf_state_113_default;
			__obf_state_113_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_113_3:
				if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_113_7;
				}
				goto IL_004f;
			__obf_state_113_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).Cnt));
				goto IL_00d9;
			__obf_state_113_5:
				if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).CompareType != 0)
				{
					goto __obf_state_113_9;
				}
				goto IL_00e4;
			__obf_state_113_8:
				if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).StalementAmount != 0)
				{
					goto __obf_state_113_4;
				}
				goto IL_00ef;
			__obf_state_113_default:
				if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).Cnt != 0)
				{
					goto __obf_state_113_2;
				}
				goto IL_00d9;
			__obf_state_113_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).CompareType));
				goto IL_00e4;
			__obf_state_113_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).StalementAmount));
				goto IL_00ef;
			__obf_state_113_6:
				if (_unknownFields != null)
				{
					goto __obf_state_113_1;
				}
				return;
			__obf_state_113_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).IsWin));
					goto IL_004f;
				}
			IL_00d9:
				goto __obf_state_113_8;
			IL_00ef:
				goto __obf_state_113_5;
			IL_004f:
				goto __obf_state_113_6;
			IL_00e4:
				goto __obf_state_113_3;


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
				case 6:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).Cnt != 0)
					{
						num = 9;
						continue;
					}
					goto IL_004e;
				case 5:
					if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).CompareType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0081;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).StalementAmount));
					goto IL_0071;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).StalementAmount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0071;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).Cnt));
					goto IL_004e;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).IsWin))));
					goto IL_017c;
				case 8:
					if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 4;
						continue;
					}
					goto IL_017c;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).CompareType));
						goto IL_0081;
					}
					IL_017c:
					num = 6;
					continue;
					IL_0071:
					num = 5;
					continue;
					IL_004e:
					num = 3;
					continue;
					IL_0081:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleStalementAmount other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_114_default;
			__obf_state_114_4:
				if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).StalementAmount != 0)
				{
					goto __obf_state_114_1;
				}
				goto IL_009e;
			__obf_state_114_default:
				if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).Cnt != 0)
				{
					goto __obf_state_114_5;
				}
				goto IL_003f;
			__obf_state_114_1:
				((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).StalementAmount = (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).StalementAmount);
				goto IL_009e;
			__obf_state_114_3:
				if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_114_0;
				}
				goto IL_012f;
			__obf_state_114_5:
				((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).Cnt);
				goto IL_003f;
			__obf_state_114_0:
				((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)((int)((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).IsWin);
				goto IL_012f;
			__obf_state_114_2:
				if (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).CompareType != 0)
				{
					goto __obf_state_114_7;
				}
				goto IL_0124;
			__obf_state_114_7:
				((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).CompareType = (((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(other)).CompareType);
				goto IL_0124;
			__obf_state_114_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003f:
				goto __obf_state_114_4;
			IL_0124:
				goto __obf_state_114_3;
			IL_012f:
				goto __obf_state_114_8;
			IL_009e:
				goto __obf_state_114_2;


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
					default:
						num = ((num2 <= (uint)16) ? 3 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_0188;
						}
						num = 8;
						continue;
					case 3:
						num = ((num2 != (uint)8) ? 9 : 7);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).CompareType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 1 : 5);
						continue;
					case 1:
						if (num2 != (uint)32)
						{
							goto IL_0188;
						}
						num = 4;
						continue;
					case 4:
						((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						{
							((Cfg.Taskconf.TaskCondition_BattleStalementAmount)(this)).StalementAmount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0188:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
