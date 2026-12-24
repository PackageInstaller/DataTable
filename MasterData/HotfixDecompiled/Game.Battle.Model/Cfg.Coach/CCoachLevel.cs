namespace Cfg.Coach
{
	public sealed class CCoachLevel : IMessage<CCoachLevel>, IMessage, IEquatable<CCoachLevel>, IDeepCloneable<CCoachLevel>, IBufferMessage
	{
		private static readonly MessageParser<CCoachLevel> _parser = new MessageParser<CCoachLevel>(() => new CCoachLevel());

		private UnknownFieldSet _unknownFields;

		public const int LevelFieldNumber = 1;

		private int level_;

		public const int GradeFieldNumber = 2;

		private ECoachGrade grade_;

		public const int MaxActivateCountFieldNumber = 3;

		private int maxActivateCount_;

		public const int MaxPrivilegePointFieldNumber = 4;

		private int maxPrivilegePoint_;

		public const int UnlockExtraRewardListFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_unlockExtraRewardList_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> unlockExtraRewardList_ = new RepeatedField<int>();

		public const int RequiredTeamGradeFieldNumber = 6;

		private global::Cfg.Common.EGradeType requiredTeamGrade_;

		public const int BattleIDFieldNumber = 7;

		private int battleID_;

		public const int RankPercentFieldNumber = 8;

		private int rankPercent_;

		[DebuggerNonUserCode]
		public static MessageParser<CCoachLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.CCoachLevel.Descriptor;

		[DebuggerNonUserCode]
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ECoachGrade Grade
		{
			get
			{
				return grade_;
			}
			set
			{
				grade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxActivateCount
		{
			get
			{
				return maxActivateCount_;
			}
			set
			{
				maxActivateCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxPrivilegePoint
		{
			get
			{
				return maxPrivilegePoint_;
			}
			set
			{
				maxPrivilegePoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> UnlockExtraRewardList => unlockExtraRewardList_;

		[DebuggerNonUserCode]
		public global::Cfg.Common.EGradeType RequiredTeamGrade
		{
			get
			{
				return requiredTeamGrade_;
			}
			set
			{
				requiredTeamGrade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleID
		{
			get
			{
				return battleID_;
			}
			set
			{
				battleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RankPercent
		{
			get
			{
				return rankPercent_;
			}
			set
			{
				rankPercent_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCoachLevel()
		{
		}

		[DebuggerNonUserCode]
		public CCoachLevel(CCoachLevel other)
			: this()
		{
			level_ = other.level_;
			grade_ = other.grade_;
			maxActivateCount_ = other.maxActivateCount_;
			maxPrivilegePoint_ = other.maxPrivilegePoint_;
			unlockExtraRewardList_ = ((RepeatedField<int>)(other.unlockExtraRewardList_)).Clone();
			requiredTeamGrade_ = other.requiredTeamGrade_;
			battleID_ = other.battleID_;
			rankPercent_ = other.rankPercent_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCoachLevel Clone()
		{
			return new CCoachLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Coach.CCoachLevel)(this)).Equals((Cfg.Coach.CCoachLevel)(other as CCoachLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCoachLevel other)
		{
			int num = ((other == null) ? 4 : 19);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Coach.CCoachLevel)(this)).Grade != ((Cfg.Coach.CCoachLevel)(other)).Grade) ? 17 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade == ((Cfg.Coach.CCoachLevel)(other)).RequiredTeamGrade) ? 10 : 7);
					break;
				case 3:
					num = ((((Cfg.Coach.CCoachLevel)(this)).MaxActivateCount != ((Cfg.Coach.CCoachLevel)(other)).MaxActivateCount) ? 6 : 16);
					break;
				case 7:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Coach.CCoachLevel)(this)).RankPercent == ((Cfg.Coach.CCoachLevel)(other)).RankPercent) ? 12 : 0);
					break;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(0) != 0;
				case 19:
					num = ((other == this) ? 11 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<int>)(unlockExtraRewardList_)).Equals((RepeatedField<int>)(other.unlockExtraRewardList_))) ? 8 : 13);
					break;
				case 16:
					num = ((((Cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint == ((Cfg.Coach.CCoachLevel)(other)).MaxPrivilegePoint) ? 2 : 18);
					break;
				case 10:
					num = ((((Cfg.Coach.CCoachLevel)(this)).BattleID == ((Cfg.Coach.CCoachLevel)(other)).BattleID) ? 15 : 5);
					break;
				case 11:
					return (byte)(1) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Coach.CCoachLevel)(this)).Level == ((Cfg.Coach.CCoachLevel)(other)).Level) ? 9 : 14);
					break;
				case 12:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((Cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0264;
				case 5:
					num2 = ExprUtility.Xor((num2), (unlockExtraRewardList_.GetHashCode()));
					if (((Cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade != global::Cfg.Common.EGradeType.GradeF)
					{
						num = 0;
						continue;
					}
					goto IL_02be;
				case 14:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 11:
					num2 ^= ((Cfg.Coach.CCoachLevel)(this)).Level.GetHashCode();
					goto IL_0053;
				case 15:
					if (((Cfg.Coach.CCoachLevel)(this)).RankPercent != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00c8;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint.GetHashCode()));
					goto IL_0264;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Coach.CCoachLevel)(this)).Level != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0053;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade.GetHashCode()));
					goto IL_02be;
				case 12:
					num2 = ExprUtility.Xor((num2), (((Cfg.Coach.CCoachLevel)(this)).MaxActivateCount.GetHashCode()));
					goto IL_0077;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Coach.CCoachLevel)(this)).Grade.GetHashCode();
					goto IL_00ef;
				case 6:
					if (((Cfg.Coach.CCoachLevel)(this)).Grade != ECoachGrade.Low)
					{
						num = 3;
						continue;
					}
					goto IL_00ef;
				case 4:
					if (((Cfg.Coach.CCoachLevel)(this)).MaxActivateCount != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0077;
				case 8:
					num2 ^= ((Cfg.Coach.CCoachLevel)(this)).RankPercent.GetHashCode();
					goto IL_00c8;
				case 7:
					if (((Cfg.Coach.CCoachLevel)(this)).BattleID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_005c;
				case 13:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Coach.CCoachLevel)(this)).BattleID.GetHashCode()));
						goto IL_005c;
					}
					IL_005c:
					num = 15;
					continue;
					IL_00ef:
					num = 4;
					continue;
					IL_0077:
					num = 9;
					continue;
					IL_0264:
					num = 5;
					continue;
					IL_02be:
					num = 7;
					continue;
					IL_00c8:
					num = 14;
					continue;
					IL_0053:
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
						goto __obf_state_1338_default;
			__obf_state_1338_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint));
				goto IL_0059;
			__obf_state_1338_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachLevel)(this)).Level));
				goto IL_02e9;
			__obf_state_1338_14:
				if (((Cfg.Coach.CCoachLevel)(this)).BattleID != 0)
				{
					goto __obf_state_1338_13;
				}
				goto IL_0240;
			__obf_state_1338_0:
				if (((Cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint != 0)
				{
					goto __obf_state_1338_12;
				}
				goto IL_0059;
			__obf_state_1338_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachLevel)(this)).BattleID));
				goto IL_0240;
			__obf_state_1338_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1338_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1338_4;
				}
				return;
			__obf_state_1338_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Coach.CCoachLevel)(this)).Grade));
				goto IL_0235;
			__obf_state_1338_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachLevel)(this)).MaxActivateCount));
				goto IL_00d1;
			__obf_state_1338_default:
				if (((Cfg.Coach.CCoachLevel)(this)).Level != 0)
				{
					goto __obf_state_1338_8;
				}
				goto IL_02e9;
			__obf_state_1338_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade));
				goto IL_01df;
			__obf_state_1338_2:
				if (((Cfg.Coach.CCoachLevel)(this)).Grade != ECoachGrade.Low)
				{
					goto __obf_state_1338_3;
				}
				goto IL_0235;
			__obf_state_1338_10:
				((RepeatedField<int>)(unlockExtraRewardList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_unlockExtraRewardList_codec));
				if (((Cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade != global::Cfg.Common.EGradeType.GradeF)
				{
					goto __obf_state_1338_7;
				}
				goto IL_01df;
			__obf_state_1338_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Coach.CCoachLevel)(this)).RankPercent));
				goto IL_0089;
			__obf_state_1338_1:
				if (((Cfg.Coach.CCoachLevel)(this)).MaxActivateCount != 0)
				{
					goto __obf_state_1338_11;
				}
				goto IL_00d1;
			__obf_state_1338_15:
				{
					if (((Cfg.Coach.CCoachLevel)(this)).RankPercent != 0)
					{
						goto __obf_state_1338_6;
					}
					goto IL_0089;
				}
			IL_0089:
				goto __obf_state_1338_5;
			IL_0059:
				goto __obf_state_1338_10;
			IL_0240:
				goto __obf_state_1338_15;
			IL_01df:
				goto __obf_state_1338_14;
			IL_00d1:
				goto __obf_state_1338_0;
			IL_0235:
				goto __obf_state_1338_1;
			IL_02e9:
				goto __obf_state_1338_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Coach.CCoachLevel)(this)).Level != 0)
					{
						num = 13;
						continue;
					}
					goto IL_004e;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachLevel)(this)).RankPercent))));
					goto IL_0264;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Coach.CCoachLevel)(this)).Grade))));
					goto IL_031b;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint));
					goto IL_026f;
				case 10:
					if (((Cfg.Coach.CCoachLevel)(this)).MaxActivateCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005e;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 15:
					num2 += ((RepeatedField<int>)(unlockExtraRewardList_)).CalculateSize((FieldCodec<int>)(_repeated_unlockExtraRewardList_codec));
					if (((Cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade != global::Cfg.Common.EGradeType.GradeF)
					{
						num = 7;
						continue;
					}
					goto IL_0056;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade))));
					goto IL_0056;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachLevel)(this)).Level))))));
					goto IL_004e;
				case 2:
					if (((Cfg.Coach.CCoachLevel)(this)).RankPercent != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0264;
				case 0:
					if (((Cfg.Coach.CCoachLevel)(this)).Grade != ECoachGrade.Low)
					{
						num = 14;
						continue;
					}
					goto IL_031b;
				case 5:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachLevel)(this)).MaxActivateCount));
					goto IL_005e;
				case 1:
					if (((Cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint != 0)
					{
						num = 12;
						continue;
					}
					goto IL_026f;
				case 9:
					if (((Cfg.Coach.CCoachLevel)(this)).BattleID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_017a;
				case 4:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Coach.CCoachLevel)(this)).BattleID))));
						goto IL_017a;
					}
					IL_026f:
					num = 15;
					continue;
					IL_017a:
					num = 2;
					continue;
					IL_031b:
					num = 10;
					continue;
					IL_0264:
					num = 5;
					continue;
					IL_0056:
					num = 9;
					continue;
					IL_004e:
					num = 0;
					continue;
					IL_005e:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCoachLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1339_default;
			__obf_state_1339_14:
				((Cfg.Coach.CCoachLevel)(this)).Level = (((Cfg.Coach.CCoachLevel)(other)).Level);
				goto IL_00d5;
			__obf_state_1339_13:
				((RepeatedField<int>)(unlockExtraRewardList_)).Add((IEnumerable<int>)(other.unlockExtraRewardList_));
				if (((Cfg.Coach.CCoachLevel)(other)).RequiredTeamGrade != global::Cfg.Common.EGradeType.GradeF)
				{
					goto __obf_state_1339_9;
				}
				goto IL_0221;
			__obf_state_1339_10:
				((Cfg.Coach.CCoachLevel)(this)).RankPercent = (((Cfg.Coach.CCoachLevel)(other)).RankPercent);
				goto IL_0052;
			__obf_state_1339_11:
				((Cfg.Coach.CCoachLevel)(this)).MaxActivateCount = (((Cfg.Coach.CCoachLevel)(other)).MaxActivateCount);
				goto IL_0123;
			__obf_state_1339_3:
				if (((Cfg.Coach.CCoachLevel)(other)).BattleID != 0)
				{
					goto __obf_state_1339_6;
				}
				goto IL_0139;
			__obf_state_1339_1:
				if (((Cfg.Coach.CCoachLevel)(other)).MaxActivateCount != 0)
				{
					goto __obf_state_1339_11;
				}
				goto IL_0123;
			__obf_state_1339_5:
				if (((Cfg.Coach.CCoachLevel)(other)).Grade != ECoachGrade.Low)
				{
					goto __obf_state_1339_4;
				}
				goto IL_012e;
			__obf_state_1339_4:
				((Cfg.Coach.CCoachLevel)(this)).Grade = (Cfg.Coach.ECoachGrade)((int)((Cfg.Coach.CCoachLevel)(other)).Grade);
				goto IL_012e;
			__obf_state_1339_12:
				if (((Cfg.Coach.CCoachLevel)(other)).RankPercent != 0)
				{
					goto __obf_state_1339_10;
				}
				goto IL_0052;
			__obf_state_1339_default:
				if (((Cfg.Coach.CCoachLevel)(other)).Level != 0)
				{
					goto __obf_state_1339_14;
				}
				goto IL_00d5;
			__obf_state_1339_9:
				((Cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade = (Cfg.Common.EGradeType)((int)((Cfg.Coach.CCoachLevel)(other)).RequiredTeamGrade);
				goto IL_0221;
			__obf_state_1339_0:
				((Cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint = (((Cfg.Coach.CCoachLevel)(other)).MaxPrivilegePoint);
				goto IL_01de;
			__obf_state_1339_7:
				if (((Cfg.Coach.CCoachLevel)(other)).MaxPrivilegePoint != 0)
				{
					goto __obf_state_1339_0;
				}
				goto IL_01de;
			__obf_state_1339_6:
				((Cfg.Coach.CCoachLevel)(this)).BattleID = (((Cfg.Coach.CCoachLevel)(other)).BattleID);
				goto IL_0139;
			__obf_state_1339_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01de:
				goto __obf_state_1339_13;
			IL_0052:
				goto __obf_state_1339_8;
			IL_00d5:
				goto __obf_state_1339_5;
			IL_012e:
				goto __obf_state_1339_1;
			IL_0221:
				goto __obf_state_1339_3;
			IL_0139:
				goto __obf_state_1339_12;
			IL_0123:
				goto __obf_state_1339_7;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 18:
						if (num2 != (uint)(40))
						{
							num = 8;
							continue;
						}
						goto IL_02b9;
					case 4:
						((Cfg.Coach.CCoachLevel)(this)).MaxActivateCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Coach.CCoachLevel)(this)).RankPercent = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 == (uint)8) ? 11 : 2);
						continue;
					case 7:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 4 : 13);
						continue;
					default:
						num = ((num2 > (uint)32) ? 10 : 12);
						continue;
					case 1:
						num = ((num2 != (uint)56) ? 21 : 15);
						continue;
					case 11:
						((Cfg.Coach.CCoachLevel)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Coach.CCoachLevel)(this)).MaxPrivilegePoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 > (uint)(42)) ? 5 : 18);
						continue;
					case 8:
						if (num2 == (uint)(42))
						{
							goto IL_02b9;
						}
						goto IL_032a;
					case 19:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 12:
						num = ((num2 <= (uint)16) ? 20 : 7);
						continue;
					case 17:
						((RepeatedField<int>)(unlockExtraRewardList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_unlockExtraRewardList_codec));
						break;
					case 5:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 16 : 1);
						continue;
					case 13:
						if (num2 == (uint)32)
						{
							num = 6;
							continue;
						}
						goto IL_032a;
					case 14:
						((Cfg.Coach.CCoachLevel)(this)).Grade = (Cfg.Coach.ECoachGrade)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 21:
						if (num2 == (uint)64)
						{
							num = 3;
							continue;
						}
						goto IL_032a;
					case 15:
						((Cfg.Coach.CCoachLevel)(this)).BattleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 == (uint)16)
						{
							num = 14;
							continue;
						}
						goto IL_032a;
					case 16:
						{
							((Cfg.Coach.CCoachLevel)(this)).RequiredTeamGrade = (Cfg.Common.EGradeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
							break;
						}
						IL_02b9:
						num = 17;
						continue;
						IL_032a:
						num = 19;
						continue;
					}
					break;
				}
			}
		}
	}
}
