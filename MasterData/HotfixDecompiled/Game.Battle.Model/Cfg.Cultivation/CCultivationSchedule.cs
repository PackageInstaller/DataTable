namespace Cfg.Cultivation
{
	public sealed class CCultivationSchedule : IMessage<CCultivationSchedule>, IMessage, IEquatable<CCultivationSchedule>, IDeepCloneable<CCultivationSchedule>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationSchedule> _parser = new MessageParser<CCultivationSchedule>(() => new CCultivationSchedule());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int SkipOverPressureFieldNumber = 2;

		private int skipOverPressure_;

		public const int ScriptIDFieldNumber = 3;

		private int scriptID_;

		public const int TypeFieldNumber = 4;

		private EScheduleType type_;

		public const int ApprovalRatingFieldNumber = 5;

		private int approvalRating_;

		public const int NameFieldNumber = 6;

		private int name_;

		public const int BattleAreaNameFieldNumber = 7;

		private int battleAreaName_;

		public const int VictoryTextIDFieldNumber = 8;

		private int victoryTextID_;

		public const int FailureTextIDFieldNumber = 9;

		private int failureTextID_;

		public const int StandbyListFieldNumber = 10;

		private static readonly FieldCodec<ScheduleStandby> _repeated_standbyList_codec = FieldCodec.ForMessage(((uint)82), (MessageParser<Cfg.Cultivation.ScheduleStandby>)(Cfg.Cultivation.ScheduleStandby.Parser));

		private readonly RepeatedField<ScheduleStandby> standbyList_ = new RepeatedField<ScheduleStandby>();

		public const int CalendarDateFieldNumber = 11;

		private int calendarDate_;

		public const int CalendarBattleNameFieldNumber = 12;

		private int calendarBattleName_;

		public const int NightHealingFinishTypeFieldNumber = 13;

		private ENightHealingFinishType nightHealingFinishType_;

		public const int RegionListFieldNumber = 14;

		private static readonly FieldCodec<int> _repeated_regionList_codec = FieldCodec.ForInt32(((uint)(114)));

		private readonly RepeatedField<int> regionList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationSchedule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[31];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationSchedule.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkipOverPressure
		{
			get
			{
				return skipOverPressure_;
			}
			set
			{
				skipOverPressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EScheduleType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ApprovalRating
		{
			get
			{
				return approvalRating_;
			}
			set
			{
				approvalRating_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleAreaName
		{
			get
			{
				return battleAreaName_;
			}
			set
			{
				battleAreaName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int VictoryTextID
		{
			get
			{
				return victoryTextID_;
			}
			set
			{
				victoryTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FailureTextID
		{
			get
			{
				return failureTextID_;
			}
			set
			{
				failureTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ScheduleStandby> StandbyList => standbyList_;

		[DebuggerNonUserCode]
		public int CalendarDate
		{
			get
			{
				return calendarDate_;
			}
			set
			{
				calendarDate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CalendarBattleName
		{
			get
			{
				return calendarBattleName_;
			}
			set
			{
				calendarBattleName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ENightHealingFinishType NightHealingFinishType
		{
			get
			{
				return nightHealingFinishType_;
			}
			set
			{
				nightHealingFinishType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> RegionList => regionList_;

		[DebuggerNonUserCode]
		public CCultivationSchedule()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationSchedule(CCultivationSchedule other)
			: this()
		{
			iD_ = other.iD_;
			skipOverPressure_ = other.skipOverPressure_;
			scriptID_ = other.scriptID_;
			type_ = other.type_;
			approvalRating_ = other.approvalRating_;
			name_ = other.name_;
			battleAreaName_ = other.battleAreaName_;
			victoryTextID_ = other.victoryTextID_;
			failureTextID_ = other.failureTextID_;
			standbyList_ = ((RepeatedField<Cfg.Cultivation.ScheduleStandby>)(other.standbyList_)).Clone();
			calendarDate_ = other.calendarDate_;
			calendarBattleName_ = other.calendarBattleName_;
			nightHealingFinishType_ = other.nightHealingFinishType_;
			regionList_ = ((RepeatedField<int>)(other.regionList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationSchedule Clone()
		{
			return new CCultivationSchedule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationSchedule)(this)).Equals((Cfg.Cultivation.CCultivationSchedule)(other as CCultivationSchedule));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationSchedule other)
		{
			int num = ((other != null) ? 25 : 5);
			while (true)
			{
				switch (num)
				{
				case 26:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).Type != ((Cfg.Cultivation.CCultivationSchedule)(other)).Type) ? 16 : 17);
					break;
				case 31:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 27:
					return (byte)(0) != 0;
				case 25:
					num = ((other != this) ? 8 : 10);
					break;
				case 15:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).SkipOverPressure != ((Cfg.Cultivation.CCultivationSchedule)(other)).SkipOverPressure) ? 30 : 6);
					break;
				case 8:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).ID != ((Cfg.Cultivation.CCultivationSchedule)(other)).ID) ? 1 : 15);
					break;
				case 18:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType == ((Cfg.Cultivation.CCultivationSchedule)(other)).NightHealingFinishType) ? 29 : 27);
					break;
				case 24:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID == ((Cfg.Cultivation.CCultivationSchedule)(other)).VictoryTextID) ? 22 : 11);
					break;
				case 13:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<Cfg.Cultivation.ScheduleStandby>)(standbyList_)).Equals((RepeatedField<Cfg.Cultivation.ScheduleStandby>)(other.standbyList_))) ? 19 : 12);
					break;
				case 30:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).Name == ((Cfg.Cultivation.CCultivationSchedule)(other)).Name) ? 7 : 13);
					break;
				case 7:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName == ((Cfg.Cultivation.CCultivationSchedule)(other)).BattleAreaName) ? 24 : 20);
					break;
				case 29:
					num = ((!((RepeatedField<int>)(regionList_)).Equals((RepeatedField<int>)(other.regionList_))) ? 21 : 4);
					break;
				case 22:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID != ((Cfg.Cultivation.CCultivationSchedule)(other)).FailureTextID) ? 31 : 3);
					break;
				case 6:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).ScriptID != ((Cfg.Cultivation.CCultivationSchedule)(other)).ScriptID) ? 0 : 26);
					break;
				case 19:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate != ((Cfg.Cultivation.CCultivationSchedule)(other)).CalendarDate) ? 14 : 2);
					break;
				case 14:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName != ((Cfg.Cultivation.CCultivationSchedule)(other)).CalendarBattleName) ? 28 : 18);
					break;
				case 20:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 17:
					num = ((((Cfg.Cultivation.CCultivationSchedule)(this)).ApprovalRating == ((Cfg.Cultivation.CCultivationSchedule)(other)).ApprovalRating) ? 9 : 23);
					break;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 24;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((Cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID.GetHashCode();
					goto IL_0347;
				case 11:
					num2 ^= ((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate.GetHashCode();
					goto IL_00ba;
				case 15:
					num2 ^= standbyList_.GetHashCode();
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00ba;
				case 0:
					num2 ^= regionList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 13:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02b7;
				case 2:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).Name != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0323;
				case 22:
					num2 ^= ((Cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName.GetHashCode();
					goto IL_021e;
				case 20:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName != 0)
					{
						num = 22;
						continue;
					}
					goto IL_021e;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationSchedule)(this)).Type.GetHashCode()));
					goto IL_032f;
				case 12:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).ScriptID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01fa;
				case 19:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0347;
				case 10:
					num2 ^= ((Cfg.Cultivation.CCultivationSchedule)(this)).SkipOverPressure.GetHashCode();
					goto IL_03a7;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).ID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_02f6;
				case 8:
					num2 ^= ((Cfg.Cultivation.CCultivationSchedule)(this)).ApprovalRating.GetHashCode();
					goto IL_0281;
				case 9:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).ApprovalRating != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0281;
				case 4:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).Type != EScheduleType.Cultivation)
					{
						num = 7;
						continue;
					}
					goto IL_032f;
				case 16:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).SkipOverPressure != 0)
					{
						num = 10;
						continue;
					}
					goto IL_03a7;
				case 25:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType != ENightHealingFinishType.Normal)
					{
						num = 18;
						continue;
					}
					goto IL_01ee;
				case 14:
					num2 ^= ((Cfg.Cultivation.CCultivationSchedule)(this)).ScriptID.GetHashCode();
					goto IL_01fa;
				case 21:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0206;
				case 17:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName.GetHashCode()));
					goto IL_0206;
				case 18:
					num2 ^= ((Cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType.GetHashCode();
					goto IL_01ee;
				case 5:
					num2 ^= ((Cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID.GetHashCode();
					goto IL_02b7;
				case 23:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationSchedule)(this)).Name.GetHashCode()));
					goto IL_0323;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					{
						num2 ^= ((Cfg.Cultivation.CCultivationSchedule)(this)).ID.GetHashCode();
						goto IL_02f6;
					}
					IL_0206:
					num = 25;
					continue;
					IL_0323:
					num = 20;
					continue;
					IL_01ee:
					num = 0;
					continue;
					IL_00ba:
					num = 21;
					continue;
					IL_02b7:
					num = 15;
					continue;
					IL_0281:
					num = 2;
					continue;
					IL_02f6:
					num = 16;
					continue;
					IL_03a7:
					num = 12;
					continue;
					IL_01fa:
					num = 4;
					continue;
					IL_032f:
					num = 9;
					continue;
					IL_0347:
					num = 13;
					continue;
					IL_021e:
					num = 19;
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
						goto __obf_state_963_default;
			__obf_state_963_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName));
				goto IL_0286;
			__obf_state_963_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationSchedule)(this)).ID));
				goto IL_0371;
			__obf_state_963_6:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).SkipOverPressure != 0)
				{
					goto __obf_state_963_23;
				}
				goto IL_008c;
			__obf_state_963_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CCultivationSchedule)(this)).Type));
				goto IL_01eb;
			__obf_state_963_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate));
				goto IL_027b;
			__obf_state_963_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType));
				goto IL_0228;
			__obf_state_963_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID));
				goto IL_01ad;
			__obf_state_963_default:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).ID != 0)
				{
					goto __obf_state_963_16;
				}
				goto IL_0371;
			__obf_state_963_19:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName != 0)
				{
					goto __obf_state_963_2;
				}
				goto IL_0291;
			__obf_state_963_9:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).Type != EScheduleType.Cultivation)
				{
					goto __obf_state_963_10;
				}
				goto IL_01eb;
			__obf_state_963_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationSchedule)(this)).SkipOverPressure));
				goto IL_008c;
			__obf_state_963_13:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).Name != 0)
				{
					goto __obf_state_963_15;
				}
				goto IL_0245;
			__obf_state_963_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationSchedule)(this)).ApprovalRating));
				goto IL_01b8;
			__obf_state_963_25:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).ScriptID != 0)
				{
					goto __obf_state_963_8;
				}
				goto IL_04c5;
			__obf_state_963_0:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType != ENightHealingFinishType.Normal)
				{
					goto __obf_state_963_22;
				}
				goto IL_0228;
			__obf_state_963_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID));
				goto IL_0387;
			__obf_state_963_17:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_963_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationSchedule)(this)).Name));
				goto IL_0245;
			__obf_state_963_20:
				((RepeatedField<Cfg.Cultivation.ScheduleStandby>)(standbyList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.ScheduleStandby>)(_repeated_standbyList_codec));
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate != 0)
				{
					goto __obf_state_963_3;
				}
				goto IL_027b;
			__obf_state_963_1:
				((RepeatedField<int>)(regionList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_regionList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_963_17;
				}
				return;
			__obf_state_963_24:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID != 0)
				{
					goto __obf_state_963_18;
				}
				goto IL_01ad;
			__obf_state_963_12:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID != 0)
				{
					goto __obf_state_963_5;
				}
				goto IL_0387;
			__obf_state_963_21:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName != 0)
				{
					goto __obf_state_963_7;
				}
				goto IL_0286;
			__obf_state_963_4:
				if (((Cfg.Cultivation.CCultivationSchedule)(this)).ApprovalRating != 0)
				{
					goto __obf_state_963_11;
				}
				goto IL_01b8;
			__obf_state_963_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationSchedule)(this)).ScriptID));
				goto IL_04c5;
			__obf_state_963_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName));
					goto IL_0291;
				}
			IL_0228:
				goto __obf_state_963_1;
			IL_027b:
				goto __obf_state_963_19;
			IL_01eb:
				goto __obf_state_963_4;
			IL_0387:
				goto __obf_state_963_24;
			IL_0286:
				goto __obf_state_963_12;
			IL_04c5:
				goto __obf_state_963_9;
			IL_01b8:
				goto __obf_state_963_13;
			IL_008c:
				goto __obf_state_963_25;
			IL_0245:
				goto __obf_state_963_21;
			IL_0371:
				goto __obf_state_963_6;
			IL_0291:
				goto __obf_state_963_0;
			IL_01ad:
				goto __obf_state_963_20;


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
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CCultivationSchedule)(this)).Type));
					goto IL_04a1;
				case 24:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0466;
				case 14:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0325;
				case 4:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType != ENightHealingFinishType.Normal)
					{
						num = 15;
						continue;
					}
					goto IL_0471;
				case 23:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID))));
					goto IL_0189;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationSchedule)(this)).ScriptID))));
					goto IL_00d7;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).ID != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0194;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationSchedule)(this)).SkipOverPressure));
					goto IL_04f4;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID));
					goto IL_0466;
				case 9:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).Name != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0401;
				case 19:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0189;
				case 17:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).Type != EScheduleType.Cultivation)
					{
						num = 1;
						continue;
					}
					goto IL_04a1;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate));
					goto IL_0262;
				case 22:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationSchedule)(this)).ID));
					goto IL_0194;
				case 2:
					num2 += ((RepeatedField<Cfg.Cultivation.ScheduleStandby>)(standbyList_)).CalculateSize((FieldCodec<Cfg.Cultivation.ScheduleStandby>)(_repeated_standbyList_codec));
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0262;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(regionList_)).CalculateSize((FieldCodec<int>)(_repeated_regionList_codec))));
					if (_unknownFields != null)
					{
						num = 21;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).ApprovalRating != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0257;
				case 16:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationSchedule)(this)).ApprovalRating))));
					goto IL_0257;
				case 15:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType))));
					goto IL_0471;
				case 25:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).ScriptID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00d7;
				case 18:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationSchedule)(this)).Name))));
					goto IL_0401;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName))))));
					goto IL_0160;
				case 10:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).SkipOverPressure != 0)
					{
						num = 7;
						continue;
					}
					goto IL_04f4;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName))));
					goto IL_0325;
				case 20:
					if (((Cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0160;
				case 21:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0189:
					num = 24;
					continue;
					IL_0160:
					num = 19;
					continue;
					IL_0466:
					num = 2;
					continue;
					IL_0257:
					num = 9;
					continue;
					IL_0471:
					num = 3;
					continue;
					IL_0262:
					num = 14;
					continue;
					IL_0325:
					num = 4;
					continue;
					IL_0401:
					num = 20;
					continue;
					IL_04f4:
					num = 25;
					continue;
					IL_04a1:
					num = 8;
					continue;
					IL_0194:
					num = 10;
					continue;
					IL_00d7:
					num = 17;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationSchedule other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_964_default;
			__obf_state_964_0:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).VictoryTextID != 0)
				{
					goto __obf_state_964_23;
				}
				goto IL_0239;
			__obf_state_964_24:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).ApprovalRating != 0)
				{
					goto __obf_state_964_16;
				}
				goto IL_008f;
			__obf_state_964_1:
				((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate = (((Cfg.Cultivation.CCultivationSchedule)(other)).CalendarDate);
				goto IL_031d;
			__obf_state_964_11:
				((Cfg.Cultivation.CCultivationSchedule)(this)).ID = (((Cfg.Cultivation.CCultivationSchedule)(other)).ID);
				goto IL_03cc;
			__obf_state_964_13:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).ScriptID != 0)
				{
					goto __obf_state_964_14;
				}
				goto IL_02ac;
			__obf_state_964_21:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).FailureTextID != 0)
				{
					goto __obf_state_964_4;
				}
				goto IL_0256;
			__obf_state_964_20:
				((Cfg.Cultivation.CCultivationSchedule)(this)).Type = (Cfg.Cultivation.EScheduleType)((int)((Cfg.Cultivation.CCultivationSchedule)(other)).Type);
				goto IL_02dd;
			__obf_state_964_default:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).ID != 0)
				{
					goto __obf_state_964_11;
				}
				goto IL_03cc;
			__obf_state_964_15:
				((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName = (((Cfg.Cultivation.CCultivationSchedule)(other)).CalendarBattleName);
				goto IL_03c1;
			__obf_state_964_3:
				((Cfg.Cultivation.CCultivationSchedule)(this)).Name = (((Cfg.Cultivation.CCultivationSchedule)(other)).Name);
				goto IL_01f7;
			__obf_state_964_5:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).Type != EScheduleType.Cultivation)
				{
					goto __obf_state_964_20;
				}
				goto IL_02dd;
			__obf_state_964_12:
				((RepeatedField<Cfg.Cultivation.ScheduleStandby>)(standbyList_)).Add((IEnumerable<Cfg.Cultivation.ScheduleStandby>)(other.standbyList_));
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).CalendarDate != 0)
				{
					goto __obf_state_964_1;
				}
				goto IL_031d;
			__obf_state_964_18:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).BattleAreaName != 0)
				{
					goto __obf_state_964_8;
				}
				goto IL_012b;
			__obf_state_964_19:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).NightHealingFinishType != ENightHealingFinishType.Normal)
				{
					goto __obf_state_964_17;
				}
				goto IL_00ac;
			__obf_state_964_16:
				((Cfg.Cultivation.CCultivationSchedule)(this)).ApprovalRating = (((Cfg.Cultivation.CCultivationSchedule)(other)).ApprovalRating);
				goto IL_008f;
			__obf_state_964_8:
				((Cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName = (((Cfg.Cultivation.CCultivationSchedule)(other)).BattleAreaName);
				goto IL_012b;
			__obf_state_964_23:
				((Cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID = (((Cfg.Cultivation.CCultivationSchedule)(other)).VictoryTextID);
				goto IL_0239;
			__obf_state_964_7:
				((Cfg.Cultivation.CCultivationSchedule)(this)).SkipOverPressure = (((Cfg.Cultivation.CCultivationSchedule)(other)).SkipOverPressure);
				goto IL_0312;
			__obf_state_964_2:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).SkipOverPressure != 0)
				{
					goto __obf_state_964_7;
				}
				goto IL_0312;
			__obf_state_964_17:
				((Cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType = (Cfg.Cultivation.ENightHealingFinishType)((int)((Cfg.Cultivation.CCultivationSchedule)(other)).NightHealingFinishType);
				goto IL_00ac;
			__obf_state_964_4:
				((Cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID = (((Cfg.Cultivation.CCultivationSchedule)(other)).FailureTextID);
				goto IL_0256;
			__obf_state_964_10:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).Name != 0)
				{
					goto __obf_state_964_3;
				}
				goto IL_01f7;
			__obf_state_964_14:
				((Cfg.Cultivation.CCultivationSchedule)(this)).ScriptID = (((Cfg.Cultivation.CCultivationSchedule)(other)).ScriptID);
				goto IL_02ac;
			__obf_state_964_22:
				if (((Cfg.Cultivation.CCultivationSchedule)(other)).CalendarBattleName != 0)
				{
					goto __obf_state_964_15;
				}
				goto IL_03c1;
			__obf_state_964_6:
				{
					((RepeatedField<int>)(regionList_)).Add((IEnumerable<int>)(other.regionList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02ac:
				goto __obf_state_964_5;
			IL_0312:
				goto __obf_state_964_13;
			IL_03cc:
				goto __obf_state_964_2;
			IL_00ac:
				goto __obf_state_964_6;
			IL_012b:
				goto __obf_state_964_0;
			IL_031d:
				goto __obf_state_964_22;
			IL_01f7:
				goto __obf_state_964_18;
			IL_03c1:
				goto __obf_state_964_19;
			IL_0239:
				goto __obf_state_964_21;
			IL_02dd:
				goto __obf_state_964_24;
			IL_008f:
				goto __obf_state_964_10;
			IL_0256:
				goto __obf_state_964_12;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 12:
						((Cfg.Cultivation.CCultivationSchedule)(this)).ApprovalRating = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						num = ((num2 > (uint)104) ? 35 : 29);
						continue;
					case 26:
						((Cfg.Cultivation.CCultivationSchedule)(this)).FailureTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						num = ((num2 > (uint)ExprUtility.Add((878968331), (-878968291))) ? 1 : 25);
						continue;
					case 13:
						((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarDate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 33:
						if (num2 != (uint)72)
						{
							goto IL_03b0;
						}
						num = 26;
						continue;
					case 24:
						((Cfg.Cultivation.CCultivationSchedule)(this)).Type = (Cfg.Cultivation.EScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 28:
						((Cfg.Cultivation.CCultivationSchedule)(this)).CalendarBattleName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						num = ((num2 != (uint)16) ? 2 : 21);
						continue;
					case 27:
						((Cfg.Cultivation.CCultivationSchedule)(this)).NightHealingFinishType = (Cfg.Cultivation.ENightHealingFinishType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 30:
						num = ((num2 != (uint)64) ? 33 : 23);
						continue;
					case 32:
						((Cfg.Cultivation.CCultivationSchedule)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)(24))
						{
							goto IL_03b0;
						}
						num = 7;
						continue;
					case 21:
						((Cfg.Cultivation.CCultivationSchedule)(this)).SkipOverPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 != (uint)56)
						{
							goto IL_03b0;
						}
						num = 20;
						continue;
					case 15:
						if (num2 != (uint)104)
						{
							goto IL_03b0;
						}
						num = 27;
						continue;
					case 36:
						num = ((num2 != (uint)8) ? 18 : 32);
						continue;
					case 0:
						if (num2 == (uint)ExprUtility.Add((1108619749), (-1108619635)))
						{
							goto IL_00aa;
						}
						goto IL_03b0;
					case 20:
						((Cfg.Cultivation.CCultivationSchedule)(this)).BattleAreaName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 > (uint)(88)) ? 17 : 19);
						continue;
					case 23:
						((Cfg.Cultivation.CCultivationSchedule)(this)).VictoryTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 34:
						num = ((num2 != (uint)82) ? 16 : 4);
						continue;
					case 4:
						((RepeatedField<Cfg.Cultivation.ScheduleStandby>)(standbyList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.ScheduleStandby>)(_repeated_standbyList_codec));
						break;
					case 35:
						if (num2 != (uint)ExprUtility.Multiply((-1283068237), (-1515113008)))
						{
							num = 0;
							continue;
						}
						goto IL_00aa;
					case 10:
						if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 12;
							continue;
						}
						goto IL_03b0;
					case 16:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							goto IL_03b0;
						}
						num = 13;
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 1:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 5 : 6);
						continue;
					case 3:
						((RepeatedField<int>)(regionList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_regionList_codec));
						break;
					case 5:
						((Cfg.Cultivation.CCultivationSchedule)(this)).Name = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.Cultivation.CCultivationSchedule)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)56) ? 8 : 22);
						continue;
					case 25:
						num = ((num2 != (uint)32) ? 10 : 24);
						continue;
					case 29:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 28 : 15);
						continue;
					case 19:
						num = ((num2 > (uint)72) ? 34 : 30);
						continue;
					case 22:
						{
							num = ((num2 > (uint)(24)) ? 31 : 36);
							continue;
						}
						IL_00aa:
						num = 3;
						continue;
						IL_03b0:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
