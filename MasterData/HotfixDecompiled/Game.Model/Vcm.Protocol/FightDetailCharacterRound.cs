namespace Vcm.Protocol
{
	public sealed class FightDetailCharacterRound : IMessage<FightDetailCharacterRound>, IMessage, IEquatable<FightDetailCharacterRound>, IDeepCloneable<FightDetailCharacterRound>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FightDetailCharacterRound> _parser = new MessageParser<FightDetailCharacterRound>(() => new FightDetailCharacterRound());

		private UnknownFieldSet _unknownFields;

		public const int UltimateSkillTimesFieldNumber = 1;

		private int ultimateSkillTimes_;

		public const int DodgeCountFieldNumber = 2;

		private int dodgeCount_;

		public const int BlockCountFieldNumber = 3;

		private int blockCount_;

		public const int CounterHitCountFieldNumber = 4;

		private int counterHitCount_;

		public const int CriticalHitCountFieldNumber = 5;

		private int criticalHitCount_;

		public const int IsOnFieldFieldNumber = 6;

		private int isOnField_;

		public const int HealingAmountFieldNumber = 7;

		private int healingAmount_;

		public const int SwitchSkillCountFieldNumber = 8;

		private int switchSkillCount_;

		public const int LinkSkillCountFieldNumber = 9;

		private int linkSkillCount_;

		public const int SummonMonsterCountFieldNumber = 10;

		private int summonMonsterCount_;

		public const int MonsterDiedCountFieldNumber = 11;

		private int monsterDiedCount_;

		public const int RebornCharacterCountFieldNumber = 12;

		private int rebornCharacterCount_;

		[DebuggerNonUserCode]
		public static MessageParser<FightDetailCharacterRound> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[39];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FightDetailCharacterRound.Descriptor;

		[DebuggerNonUserCode]
		public int UltimateSkillTimes
		{
			get
			{
				return ultimateSkillTimes_;
			}
			set
			{
				ultimateSkillTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DodgeCount
		{
			get
			{
				return dodgeCount_;
			}
			set
			{
				dodgeCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BlockCount
		{
			get
			{
				return blockCount_;
			}
			set
			{
				blockCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CounterHitCount
		{
			get
			{
				return counterHitCount_;
			}
			set
			{
				counterHitCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CriticalHitCount
		{
			get
			{
				return criticalHitCount_;
			}
			set
			{
				criticalHitCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsOnField
		{
			get
			{
				return isOnField_;
			}
			set
			{
				isOnField_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int HealingAmount
		{
			get
			{
				return healingAmount_;
			}
			set
			{
				healingAmount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SwitchSkillCount
		{
			get
			{
				return switchSkillCount_;
			}
			set
			{
				switchSkillCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LinkSkillCount
		{
			get
			{
				return linkSkillCount_;
			}
			set
			{
				linkSkillCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SummonMonsterCount
		{
			get
			{
				return summonMonsterCount_;
			}
			set
			{
				summonMonsterCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MonsterDiedCount
		{
			get
			{
				return monsterDiedCount_;
			}
			set
			{
				monsterDiedCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RebornCharacterCount
		{
			get
			{
				return rebornCharacterCount_;
			}
			set
			{
				rebornCharacterCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FightDetailCharacterRound()
		{
		}

		[DebuggerNonUserCode]
		public FightDetailCharacterRound(FightDetailCharacterRound other)
			: this()
		{
			ultimateSkillTimes_ = other.ultimateSkillTimes_;
			dodgeCount_ = other.dodgeCount_;
			blockCount_ = other.blockCount_;
			counterHitCount_ = other.counterHitCount_;
			criticalHitCount_ = other.criticalHitCount_;
			isOnField_ = other.isOnField_;
			healingAmount_ = other.healingAmount_;
			switchSkillCount_ = other.switchSkillCount_;
			linkSkillCount_ = other.linkSkillCount_;
			summonMonsterCount_ = other.summonMonsterCount_;
			monsterDiedCount_ = other.monsterDiedCount_;
			rebornCharacterCount_ = other.rebornCharacterCount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FightDetailCharacterRound Clone()
		{
			return new FightDetailCharacterRound(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FightDetailCharacterRound)(this)).Equals((FightDetailCharacterRound)(other as FightDetailCharacterRound));
		}

		[DebuggerNonUserCode]
		public bool Equals(FightDetailCharacterRound other)
		{
			int num = ((other != null) ? 10 : 18);
			while (true)
			{
				switch (num)
				{
				case 16:
					num = ((((FightDetailCharacterRound)(this)).LinkSkillCount != ((FightDetailCharacterRound)(other)).LinkSkillCount) ? 13 : 26);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 25:
					num = ((((FightDetailCharacterRound)(this)).CriticalHitCount == ((FightDetailCharacterRound)(other)).CriticalHitCount) ? 15 : 6);
					break;
				case 26:
					num = ((((FightDetailCharacterRound)(this)).SummonMonsterCount != ((FightDetailCharacterRound)(other)).SummonMonsterCount) ? 24 : 23);
					break;
				case 15:
					num = ((((FightDetailCharacterRound)(this)).IsOnField != ((FightDetailCharacterRound)(other)).IsOnField) ? 17 : 14);
					break;
				case 22:
					num = ((((FightDetailCharacterRound)(this)).DodgeCount != ((FightDetailCharacterRound)(other)).DodgeCount) ? 1 : 11);
					break;
				case 7:
					num = ((((FightDetailCharacterRound)(this)).SwitchSkillCount == ((FightDetailCharacterRound)(other)).SwitchSkillCount) ? 16 : 8);
					break;
				case 1:
					return (byte)(0) != 0;
				case 27:
					num = ((((FightDetailCharacterRound)(this)).CounterHitCount != ((FightDetailCharacterRound)(other)).CounterHitCount) ? 0 : 25);
					break;
				case 14:
					num = ((((FightDetailCharacterRound)(this)).HealingAmount == ((FightDetailCharacterRound)(other)).HealingAmount) ? 7 : 12);
					break;
				case 21:
					return (byte)(0) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((FightDetailCharacterRound)(this)).UltimateSkillTimes != ((FightDetailCharacterRound)(other)).UltimateSkillTimes) ? 20 : 22);
					break;
				case 19:
					num = ((((FightDetailCharacterRound)(this)).RebornCharacterCount != ((FightDetailCharacterRound)(other)).RebornCharacterCount) ? 5 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 10:
					num = ((other != this) ? 9 : 3);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 24:
					return (byte)(0) != 0;
				case 23:
					num = ((((FightDetailCharacterRound)(this)).MonsterDiedCount != ((FightDetailCharacterRound)(other)).MonsterDiedCount) ? 2 : 19);
					break;
				case 11:
					num = ((((FightDetailCharacterRound)(this)).BlockCount != ((FightDetailCharacterRound)(other)).BlockCount) ? 21 : 27);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 20;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((FightDetailCharacterRound)(this)).SummonMonsterCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_035f;
				case 1:
					if (((FightDetailCharacterRound)(this)).CriticalHitCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_03ec;
				case 16:
					if (((FightDetailCharacterRound)(this)).MonsterDiedCount != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0392;
				case 8:
					num2 ^= ((FightDetailCharacterRound)(this)).UltimateSkillTimes.GetHashCode();
					goto IL_033c;
				case 24:
					if (((FightDetailCharacterRound)(this)).SwitchSkillCount != 0)
					{
						num = 23;
						continue;
					}
					goto IL_01c2;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					num2 ^= ((FightDetailCharacterRound)(this)).SummonMonsterCount.GetHashCode();
					goto IL_035f;
				default:
					num2 = 1;
					if (((FightDetailCharacterRound)(this)).UltimateSkillTimes != 0)
					{
						num = 8;
						continue;
					}
					goto IL_033c;
				case 11:
					num2 ^= ((FightDetailCharacterRound)(this)).BlockCount.GetHashCode();
					goto IL_0255;
				case 15:
					num2 = ExprUtility.Xor((num2), (((FightDetailCharacterRound)(this)).CounterHitCount.GetHashCode()));
					goto IL_02b9;
				case 25:
					if (((FightDetailCharacterRound)(this)).DodgeCount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01a5;
				case 2:
					num2 ^= ((FightDetailCharacterRound)(this)).CriticalHitCount.GetHashCode();
					goto IL_03ec;
				case 7:
					num2 ^= ((FightDetailCharacterRound)(this)).DodgeCount.GetHashCode();
					goto IL_01a5;
				case 18:
					num2 ^= ((FightDetailCharacterRound)(this)).HealingAmount.GetHashCode();
					goto IL_00d3;
				case 5:
					if (((FightDetailCharacterRound)(this)).LinkSkillCount != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0326;
				case 14:
					if (((FightDetailCharacterRound)(this)).RebornCharacterCount != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0226;
				case 21:
					if (((FightDetailCharacterRound)(this)).BlockCount != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0255;
				case 19:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 12:
					num2 = ExprUtility.Xor((num2), (((FightDetailCharacterRound)(this)).IsOnField.GetHashCode()));
					goto IL_02f7;
				case 6:
					if (((FightDetailCharacterRound)(this)).HealingAmount != 0)
					{
						num = 18;
						continue;
					}
					goto IL_00d3;
				case 22:
					num2 = ExprUtility.Xor((num2), (((FightDetailCharacterRound)(this)).RebornCharacterCount.GetHashCode()));
					goto IL_0226;
				case 17:
					num2 ^= ((FightDetailCharacterRound)(this)).MonsterDiedCount.GetHashCode();
					goto IL_0392;
				case 10:
					if (((FightDetailCharacterRound)(this)).IsOnField != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02f7;
				case 23:
					num2 = ExprUtility.Xor((num2), (((FightDetailCharacterRound)(this)).SwitchSkillCount.GetHashCode()));
					goto IL_01c2;
				case 0:
					if (((FightDetailCharacterRound)(this)).CounterHitCount != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02b9;
				case 13:
					{
						num2 = ExprUtility.Xor((num2), (((FightDetailCharacterRound)(this)).LinkSkillCount.GetHashCode()));
						goto IL_0326;
					}
					IL_03ec:
					num = 10;
					continue;
					IL_01c2:
					num = 5;
					continue;
					IL_02f7:
					num = 6;
					continue;
					IL_033c:
					num = 25;
					continue;
					IL_0226:
					num = 19;
					continue;
					IL_0392:
					num = 14;
					continue;
					IL_0326:
					num = 9;
					continue;
					IL_00d3:
					num = 24;
					continue;
					IL_01a5:
					num = 21;
					continue;
					IL_02b9:
					num = 1;
					continue;
					IL_0255:
					num = 0;
					continue;
					IL_035f:
					num = 16;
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
						goto __obf_state_100_default;
			__obf_state_100_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).LinkSkillCount));
				goto IL_03a6;
			__obf_state_100_4:
				if (((FightDetailCharacterRound)(this)).RebornCharacterCount != 0)
				{
					goto __obf_state_100_23;
				}
				goto IL_0150;
			__obf_state_100_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).UltimateSkillTimes));
				goto IL_039b;
			__obf_state_100_6:
				if (((FightDetailCharacterRound)(this)).CriticalHitCount != 0)
				{
					goto __obf_state_100_18;
				}
				goto IL_00fe;
			__obf_state_100_15:
				if (_unknownFields != null)
				{
					goto __obf_state_100_7;
				}
				return;
			__obf_state_100_1:
				if (((FightDetailCharacterRound)(this)).CounterHitCount != 0)
				{
					goto __obf_state_100_20;
				}
				goto IL_01f6;
			__obf_state_100_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_100_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).CounterHitCount));
				goto IL_01f6;
			__obf_state_100_2:
				if (((FightDetailCharacterRound)(this)).HealingAmount != 0)
				{
					goto __obf_state_100_5;
				}
				goto IL_011f;
			__obf_state_100_3:
				if (((FightDetailCharacterRound)(this)).DodgeCount != 0)
				{
					goto __obf_state_100_14;
				}
				goto IL_0079;
			__obf_state_100_25:
				if (((FightDetailCharacterRound)(this)).LinkSkillCount != 0)
				{
					goto __obf_state_100_13;
				}
				goto IL_03a6;
			__obf_state_100_10:
				if (((FightDetailCharacterRound)(this)).BlockCount != 0)
				{
					goto __obf_state_100_11;
				}
				goto IL_0390;
			__obf_state_100_default:
				if (((FightDetailCharacterRound)(this)).UltimateSkillTimes != 0)
				{
					goto __obf_state_100_12;
				}
				goto IL_039b;
			__obf_state_100_17:
				if (((FightDetailCharacterRound)(this)).IsOnField != 0)
				{
					goto __obf_state_100_0;
				}
				goto IL_0186;
			__obf_state_100_19:
				if (((FightDetailCharacterRound)(this)).SummonMonsterCount != 0)
				{
					goto __obf_state_100_22;
				}
				goto IL_0402;
			__obf_state_100_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).SummonMonsterCount));
				goto IL_0402;
			__obf_state_100_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).CriticalHitCount));
				goto IL_00fe;
			__obf_state_100_16:
				if (((FightDetailCharacterRound)(this)).SwitchSkillCount != 0)
				{
					goto __obf_state_100_8;
				}
				goto IL_0201;
			__obf_state_100_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).BlockCount));
				goto IL_0390;
			__obf_state_100_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).DodgeCount));
				goto IL_0079;
			__obf_state_100_24:
				if (((FightDetailCharacterRound)(this)).MonsterDiedCount != 0)
				{
					goto __obf_state_100_9;
				}
				goto IL_012a;
			__obf_state_100_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).RebornCharacterCount));
				goto IL_0150;
			__obf_state_100_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).IsOnField));
				goto IL_0186;
			__obf_state_100_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).HealingAmount));
				goto IL_011f;
			__obf_state_100_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).SwitchSkillCount));
				goto IL_0201;
			__obf_state_100_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailCharacterRound)(this)).MonsterDiedCount));
					goto IL_012a;
				}
			IL_01f6:
				goto __obf_state_100_6;
			IL_012a:
				goto __obf_state_100_4;
			IL_0201:
				goto __obf_state_100_25;
			IL_0150:
				goto __obf_state_100_15;
			IL_0402:
				goto __obf_state_100_24;
			IL_0186:
				goto __obf_state_100_2;
			IL_00fe:
				goto __obf_state_100_17;
			IL_0390:
				goto __obf_state_100_1;
			IL_039b:
				goto __obf_state_100_3;
			IL_0079:
				goto __obf_state_100_10;
			IL_011f:
				goto __obf_state_100_16;
			IL_03a6:
				goto __obf_state_100_19;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).IsOnField))));
					goto IL_03ac;
				case 15:
					if (((FightDetailCharacterRound)(this)).SummonMonsterCount != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0107;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).LinkSkillCount));
					goto IL_03e7;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).SwitchSkillCount))));
					goto IL_03dc;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).HealingAmount));
					goto IL_0194;
				case 1:
					if (((FightDetailCharacterRound)(this)).CounterHitCount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f1;
				case 13:
					if (((FightDetailCharacterRound)(this)).CriticalHitCount != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01dc;
				case 12:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).SummonMonsterCount))));
					goto IL_0107;
				case 9:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 21:
					if (((FightDetailCharacterRound)(this)).DodgeCount != 0)
					{
						num = 20;
						continue;
					}
					goto IL_017e;
				case 20:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).DodgeCount))));
					goto IL_017e;
				case 18:
					if (((FightDetailCharacterRound)(this)).RebornCharacterCount != 0)
					{
						num = 22;
						continue;
					}
					goto IL_03a1;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).CriticalHitCount));
					goto IL_01dc;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((FightDetailCharacterRound)(this)).UltimateSkillTimes != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0173;
				case 17:
					if (((FightDetailCharacterRound)(this)).HealingAmount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0194;
				case 25:
					if (((FightDetailCharacterRound)(this)).MonsterDiedCount != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0299;
				case 10:
					if (((FightDetailCharacterRound)(this)).SwitchSkillCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_03dc;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).CounterHitCount));
					goto IL_00f1;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).BlockCount))));
					goto IL_0247;
				case 5:
					if (((FightDetailCharacterRound)(this)).LinkSkillCount != 0)
					{
						num = 8;
						continue;
					}
					goto IL_03e7;
				case 16:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).MonsterDiedCount))));
					goto IL_0299;
				case 19:
					if (((FightDetailCharacterRound)(this)).IsOnField != 0)
					{
						num = 23;
						continue;
					}
					goto IL_03ac;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 24:
					if (((FightDetailCharacterRound)(this)).BlockCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0247;
				case 22:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).RebornCharacterCount))));
					goto IL_03a1;
				case 11:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailCharacterRound)(this)).UltimateSkillTimes));
						goto IL_0173;
					}
					IL_00f1:
					num = 13;
					continue;
					IL_0247:
					num = 1;
					continue;
					IL_0194:
					num = 10;
					continue;
					IL_0299:
					num = 18;
					continue;
					IL_03dc:
					num = 5;
					continue;
					IL_0173:
					num = 21;
					continue;
					IL_03e7:
					num = 15;
					continue;
					IL_03a1:
					num = 9;
					continue;
					IL_017e:
					num = 24;
					continue;
					IL_03ac:
					num = 17;
					continue;
					IL_0107:
					num = 25;
					continue;
					IL_01dc:
					num = 19;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FightDetailCharacterRound other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_101_default;
			__obf_state_101_3:
				((FightDetailCharacterRound)(this)).SwitchSkillCount = (((FightDetailCharacterRound)(other)).SwitchSkillCount);
				goto IL_023c;
			__obf_state_101_19:
				if (((FightDetailCharacterRound)(other)).CounterHitCount != 0)
				{
					goto __obf_state_101_1;
				}
				goto IL_016f;
			__obf_state_101_4:
				((FightDetailCharacterRound)(this)).MonsterDiedCount = (((FightDetailCharacterRound)(other)).MonsterDiedCount);
				goto IL_02b8;
			__obf_state_101_13:
				((FightDetailCharacterRound)(this)).BlockCount = (((FightDetailCharacterRound)(other)).BlockCount);
				goto IL_013c;
			__obf_state_101_24:
				if (((FightDetailCharacterRound)(other)).SummonMonsterCount != 0)
				{
					goto __obf_state_101_17;
				}
				goto IL_017a;
			__obf_state_101_1:
				((FightDetailCharacterRound)(this)).CounterHitCount = (((FightDetailCharacterRound)(other)).CounterHitCount);
				goto IL_016f;
			__obf_state_101_6:
				((FightDetailCharacterRound)(this)).RebornCharacterCount = (((FightDetailCharacterRound)(other)).RebornCharacterCount);
				goto IL_02ef;
			__obf_state_101_18:
				if (((FightDetailCharacterRound)(other)).RebornCharacterCount != 0)
				{
					goto __obf_state_101_6;
				}
				goto IL_02ef;
			__obf_state_101_9:
				((FightDetailCharacterRound)(this)).DodgeCount = (((FightDetailCharacterRound)(other)).DodgeCount);
				goto IL_02e4;
			__obf_state_101_5:
				((FightDetailCharacterRound)(this)).LinkSkillCount = (((FightDetailCharacterRound)(other)).LinkSkillCount);
				goto IL_037d;
			__obf_state_101_default:
				if (((FightDetailCharacterRound)(other)).UltimateSkillTimes != 0)
				{
					goto __obf_state_101_20;
				}
				goto IL_0152;
			__obf_state_101_16:
				((FightDetailCharacterRound)(this)).HealingAmount = (((FightDetailCharacterRound)(other)).HealingAmount);
				goto IL_030c;
			__obf_state_101_23:
				if (((FightDetailCharacterRound)(other)).SwitchSkillCount != 0)
				{
					goto __obf_state_101_3;
				}
				goto IL_023c;
			__obf_state_101_2:
				((FightDetailCharacterRound)(this)).CriticalHitCount = (((FightDetailCharacterRound)(other)).CriticalHitCount);
				goto IL_033c;
			__obf_state_101_14:
				if (((FightDetailCharacterRound)(other)).MonsterDiedCount != 0)
				{
					goto __obf_state_101_4;
				}
				goto IL_02b8;
			__obf_state_101_10:
				if (((FightDetailCharacterRound)(other)).HealingAmount != 0)
				{
					goto __obf_state_101_16;
				}
				goto IL_030c;
			__obf_state_101_8:
				if (((FightDetailCharacterRound)(other)).BlockCount != 0)
				{
					goto __obf_state_101_13;
				}
				goto IL_013c;
			__obf_state_101_7:
				if (((FightDetailCharacterRound)(other)).IsOnField != 0)
				{
					goto __obf_state_101_21;
				}
				goto IL_0147;
			__obf_state_101_12:
				if (((FightDetailCharacterRound)(other)).DodgeCount != 0)
				{
					goto __obf_state_101_9;
				}
				goto IL_02e4;
			__obf_state_101_0:
				if (((FightDetailCharacterRound)(other)).LinkSkillCount != 0)
				{
					goto __obf_state_101_5;
				}
				goto IL_037d;
			__obf_state_101_21:
				((FightDetailCharacterRound)(this)).IsOnField = (((FightDetailCharacterRound)(other)).IsOnField);
				goto IL_0147;
			__obf_state_101_17:
				((FightDetailCharacterRound)(this)).SummonMonsterCount = (((FightDetailCharacterRound)(other)).SummonMonsterCount);
				goto IL_017a;
			__obf_state_101_20:
				((FightDetailCharacterRound)(this)).UltimateSkillTimes = (((FightDetailCharacterRound)(other)).UltimateSkillTimes);
				goto IL_0152;
			__obf_state_101_22:
				if (((FightDetailCharacterRound)(other)).CriticalHitCount != 0)
				{
					goto __obf_state_101_2;
				}
				goto IL_033c;
			__obf_state_101_11:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_017a:
				goto __obf_state_101_14;
			IL_0147:
				goto __obf_state_101_10;
			IL_013c:
				goto __obf_state_101_19;
			IL_02b8:
				goto __obf_state_101_18;
			IL_033c:
				goto __obf_state_101_7;
			IL_030c:
				goto __obf_state_101_23;
			IL_023c:
				goto __obf_state_101_0;
			IL_0152:
				goto __obf_state_101_12;
			IL_037d:
				goto __obf_state_101_24;
			IL_02e4:
				goto __obf_state_101_8;
			IL_016f:
				goto __obf_state_101_22;
			IL_02ef:
				goto __obf_state_101_11;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 12:
						if (num2 != (uint)72)
						{
							goto IL_0360;
						}
						num = 11;
						continue;
					case 13:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 4 : 6);
						continue;
					case 20:
						num = ((num2 == (uint)56) ? 17 : 7);
						continue;
					case 7:
						num = ((num2 != (uint)64) ? 12 : 10);
						continue;
					case 21:
						num = ((num2 == (uint)8) ? 3 : 18);
						continue;
					case 23:
						((FightDetailCharacterRound)(this)).MonsterDiedCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 22 : 8);
						continue;
					case 10:
						((FightDetailCharacterRound)(this)).SwitchSkillCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)32) ? 24 : 13);
						continue;
					case 6:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 5;
							continue;
						}
						goto IL_0360;
					case 28:
						num = ((num2 == (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 23 : 26);
						continue;
					case 25:
						((FightDetailCharacterRound)(this)).DodgeCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((FightDetailCharacterRound)(this)).UltimateSkillTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						num = ((num2 == (uint)16) ? 25 : 9);
						continue;
					case 14:
						((FightDetailCharacterRound)(this)).BlockCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)(24))
						{
							goto IL_0360;
						}
						num = 14;
						continue;
					case 5:
						((FightDetailCharacterRound)(this)).IsOnField = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((FightDetailCharacterRound)(this)).CriticalHitCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)80) ? 16 : 28);
						continue;
					case 24:
						((FightDetailCharacterRound)(this)).CounterHitCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((FightDetailCharacterRound)(this)).HealingAmount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						num = ((num2 <= (uint)72) ? 20 : 0);
						continue;
					case 11:
						((FightDetailCharacterRound)(this)).LinkSkillCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 > (uint)(24)) ? 2 : 21);
						continue;
					case 27:
						((FightDetailCharacterRound)(this)).RebornCharacterCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						if (num2 == (uint)(537900291 ^ 0x200FB563))
						{
							num = 27;
							continue;
						}
						goto IL_0360;
					case 16:
						((FightDetailCharacterRound)(this)).SummonMonsterCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 15;
								continue;
							}
							return;
						}
						IL_0360:
						num = 19;
						continue;
					}
					break;
				}
			}
		}
	}
}
