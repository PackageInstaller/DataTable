namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[42];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_BattleStalementAmount.Descriptor;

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
			return ((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).Equals((Cfg.Task.TaskCondition_BattleStalementAmount)(other as TaskCondition_BattleStalementAmount));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleStalementAmount other)
		{
			int num = ((other != null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).IsWin == ((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).IsWin) ? 9 : 8);
					break;
				case 6:
					num = ((other == this) ? 2 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).Cnt == ((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).Cnt) ? 4 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).CompareType == ((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).CompareType) ? 10 : 3);
					break;
				case 4:
					num = ((((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).StalementAmount != ((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).StalementAmount) ? 7 : 11);
					break;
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
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).CompareType.GetHashCode()));
					goto IL_00ca;
				case 0:
					num2 ^= ((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).StalementAmount.GetHashCode();
					goto IL_00bf;
				case 4:
					if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 7;
						continue;
					}
					goto IL_0036;
				default:
					num2 = 1;
					if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0067;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).CompareType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00ca;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).Cnt.GetHashCode()));
					goto IL_0067;
				case 8:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					num2 ^= ((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).IsWin.GetHashCode();
					goto IL_0036;
				case 3:
					{
						if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).StalementAmount != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00bf;
					}
					IL_0036:
					num = 8;
					continue;
					IL_00bf:
					num = 6;
					continue;
					IL_0067:
					num = 3;
					continue;
					IL_00ca:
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
						goto __obf_state_324_default;
			__obf_state_324_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_324_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).StalementAmount));
				goto IL_011f;
			__obf_state_324_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).CompareType));
				goto IL_0095;
			__obf_state_324_default:
				if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).Cnt != 0)
				{
					goto __obf_state_324_1;
				}
				goto IL_0142;
			__obf_state_324_8:
				if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).CompareType != 0)
				{
					goto __obf_state_324_0;
				}
				goto IL_0095;
			__obf_state_324_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).Cnt));
				goto IL_0142;
			__obf_state_324_2:
				if (_unknownFields != null)
				{
					goto __obf_state_324_7;
				}
				return;
			__obf_state_324_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).IsWin));
				goto IL_0187;
			__obf_state_324_3:
				if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).StalementAmount != 0)
				{
					goto __obf_state_324_4;
				}
				goto IL_011f;
			__obf_state_324_5:
				{
					if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						goto __obf_state_324_9;
					}
					goto IL_0187;
				}
			IL_0095:
				goto __obf_state_324_5;
			IL_0187:
				goto __obf_state_324_2;
			IL_011f:
				goto __obf_state_324_8;
			IL_0142:
				goto __obf_state_324_3;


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
				case 4:
					if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 6;
						continue;
					}
					goto IL_0039;
				case 8:
					if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).StalementAmount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00db;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).CompareType));
					goto IL_0073;
				case 2:
					if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).CompareType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0073;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0051;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).IsWin))));
					goto IL_0039;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).Cnt))));
					goto IL_0051;
				case 7:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).StalementAmount));
						goto IL_00db;
					}
					IL_0051:
					num = 8;
					continue;
					IL_0073:
					num = 4;
					continue;
					IL_0039:
					num = 5;
					continue;
					IL_00db:
					num = 2;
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
						goto __obf_state_325_default;
			__obf_state_325_5:
				((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).Cnt = (((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).Cnt);
				goto IL_0132;
			__obf_state_325_default:
				if (((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).Cnt != 0)
				{
					goto __obf_state_325_5;
				}
				goto IL_0132;
			__obf_state_325_7:
				((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).StalementAmount = (((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).StalementAmount);
				goto IL_0057;
			__obf_state_325_0:
				if (((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).IsWin != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_325_1;
				}
				goto IL_013d;
			__obf_state_325_8:
				if (((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).CompareType != 0)
				{
					goto __obf_state_325_4;
				}
				goto IL_0103;
			__obf_state_325_3:
				if (((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).StalementAmount != 0)
				{
					goto __obf_state_325_7;
				}
				goto IL_0057;
			__obf_state_325_4:
				((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).CompareType = (((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).CompareType);
				goto IL_0103;
			__obf_state_325_1:
				((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)((int)((Cfg.Task.TaskCondition_BattleStalementAmount)(other)).IsWin);
				goto IL_013d;
			__obf_state_325_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0132:
				goto __obf_state_325_3;
			IL_0103:
				goto __obf_state_325_0;
			IL_013d:
				goto __obf_state_325_6;
			IL_0057:
				goto __obf_state_325_8;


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
					case 1:
						((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).IsWin = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						num = ((num2 != (uint)8) ? 2 : 7);
						continue;
					case 9:
						((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).CompareType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).StalementAmount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if (num2 == (uint)16)
						{
							num = 3;
							continue;
						}
						goto IL_0179;
					default:
						num = ((num2 > (uint)16) ? 0 : 10);
						continue;
					case 6:
						if (num2 == (uint)32)
						{
							num = 1;
							continue;
						}
						goto IL_0179;
					case 0:
						num = ((num2 == (uint)(24)) ? 9 : 6);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 7:
						{
							((Cfg.Task.TaskCondition_BattleStalementAmount)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0179:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
