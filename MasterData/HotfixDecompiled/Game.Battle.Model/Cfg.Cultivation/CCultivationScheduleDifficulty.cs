namespace Cfg.Cultivation
{
	public sealed class CCultivationScheduleDifficulty : IMessage<CCultivationScheduleDifficulty>, IMessage, IEquatable<CCultivationScheduleDifficulty>, IDeepCloneable<CCultivationScheduleDifficulty>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationScheduleDifficulty> _parser = new MessageParser<CCultivationScheduleDifficulty>(() => new CCultivationScheduleDifficulty());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int DifficultyFieldNumber = 2;

		private int difficulty_;

		public const int FixedLiveIDFieldNumber = 3;

		private int fixedLiveID_;

		public const int FixedLivePoolIDFieldNumber = 4;

		private int fixedLivePoolID_;

		public const int LivePoolListFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_livePoolList_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> livePoolList_ = new RepeatedField<int>();

		public const int NoConditionLivePoolIDFieldNumber = 6;

		private int noConditionLivePoolID_;

		public const int TraningPoolIDFieldNumber = 7;

		private int traningPoolID_;

		public const int LiveExtraPercentFieldNumber = 8;

		private int liveExtraPercent_;

		public const int TraningExralPercentFieldNumber = 9;

		private int traningExralPercent_;

		public const int CompetitionTaskExtraChangePressureFieldNumber = 10;

		private int competitionTaskExtraChangePressure_;

		public const int CompetitionTaskExtraRewardFieldNumber = 11;

		private int competitionTaskExtraReward_;

		public const int ExtraRewardTaskTextIDFieldNumber = 12;

		private int extraRewardTaskTextID_;

		public const int CompetitionTaskPoolListFieldNumber = 13;

		private static readonly FieldCodec<int> _repeated_competitionTaskPoolList_codec = FieldCodec.ForInt32(((uint)106));

		private readonly RepeatedField<int> competitionTaskPoolList_ = new RepeatedField<int>();

		public const int ParticipationRequirementsTaskListFieldNumber = 14;

		private static readonly FieldCodec<ParticipationRequirementsTask> _repeated_participationRequirementsTaskList_codec = FieldCodec.ForMessage(((uint)(114)), (MessageParser<Cfg.Cultivation.ParticipationRequirementsTask>)(Cfg.Cultivation.ParticipationRequirementsTask.Parser));

		private readonly RepeatedField<ParticipationRequirementsTask> participationRequirementsTaskList_ = new RepeatedField<ParticipationRequirementsTask>();

		public const int WeatherRandomIDFieldNumber = 15;

		private int weatherRandomID_;

		public const int FestivalRandomIDFieldNumber = 16;

		private int festivalRandomID_;

		public const int IntelCountFieldNumber = 17;

		private int intelCount_;

		public const int IntelWeightListFieldNumber = 18;

		private static readonly FieldCodec<int> _repeated_intelWeightList_codec = FieldCodec.ForInt32(((uint)(146)));

		private readonly RepeatedField<int> intelWeightList_ = new RepeatedField<int>();

		public const int StoryDungeonListFieldNumber = 19;

		private static readonly FieldCodec<StoryDungeonMapping> _repeated_storyDungeonList_codec = FieldCodec.ForMessage(((uint)(154)), (MessageParser<Cfg.Cultivation.StoryDungeonMapping>)(Cfg.Cultivation.StoryDungeonMapping.Parser));

		private readonly RepeatedField<StoryDungeonMapping> storyDungeonList_ = new RepeatedField<StoryDungeonMapping>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationScheduleDifficulty> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Add((-1712765078), (1712765111))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationScheduleDifficulty.Descriptor;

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
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FixedLiveID
		{
			get
			{
				return fixedLiveID_;
			}
			set
			{
				fixedLiveID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FixedLivePoolID
		{
			get
			{
				return fixedLivePoolID_;
			}
			set
			{
				fixedLivePoolID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> LivePoolList => livePoolList_;

		[DebuggerNonUserCode]
		public int NoConditionLivePoolID
		{
			get
			{
				return noConditionLivePoolID_;
			}
			set
			{
				noConditionLivePoolID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TraningPoolID
		{
			get
			{
				return traningPoolID_;
			}
			set
			{
				traningPoolID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LiveExtraPercent
		{
			get
			{
				return liveExtraPercent_;
			}
			set
			{
				liveExtraPercent_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TraningExralPercent
		{
			get
			{
				return traningExralPercent_;
			}
			set
			{
				traningExralPercent_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CompetitionTaskExtraChangePressure
		{
			get
			{
				return competitionTaskExtraChangePressure_;
			}
			set
			{
				competitionTaskExtraChangePressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CompetitionTaskExtraReward
		{
			get
			{
				return competitionTaskExtraReward_;
			}
			set
			{
				competitionTaskExtraReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExtraRewardTaskTextID
		{
			get
			{
				return extraRewardTaskTextID_;
			}
			set
			{
				extraRewardTaskTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> CompetitionTaskPoolList => competitionTaskPoolList_;

		[DebuggerNonUserCode]
		public RepeatedField<ParticipationRequirementsTask> ParticipationRequirementsTaskList => participationRequirementsTaskList_;

		[DebuggerNonUserCode]
		public int WeatherRandomID
		{
			get
			{
				return weatherRandomID_;
			}
			set
			{
				weatherRandomID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FestivalRandomID
		{
			get
			{
				return festivalRandomID_;
			}
			set
			{
				festivalRandomID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IntelCount
		{
			get
			{
				return intelCount_;
			}
			set
			{
				intelCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> IntelWeightList => intelWeightList_;

		[DebuggerNonUserCode]
		public RepeatedField<StoryDungeonMapping> StoryDungeonList => storyDungeonList_;

		[DebuggerNonUserCode]
		public CCultivationScheduleDifficulty()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationScheduleDifficulty(CCultivationScheduleDifficulty other)
			: this()
		{
			iD_ = other.iD_;
			difficulty_ = other.difficulty_;
			fixedLiveID_ = other.fixedLiveID_;
			fixedLivePoolID_ = other.fixedLivePoolID_;
			livePoolList_ = ((RepeatedField<int>)(other.livePoolList_)).Clone();
			noConditionLivePoolID_ = other.noConditionLivePoolID_;
			traningPoolID_ = other.traningPoolID_;
			liveExtraPercent_ = other.liveExtraPercent_;
			traningExralPercent_ = other.traningExralPercent_;
			competitionTaskExtraChangePressure_ = other.competitionTaskExtraChangePressure_;
			competitionTaskExtraReward_ = other.competitionTaskExtraReward_;
			extraRewardTaskTextID_ = other.extraRewardTaskTextID_;
			competitionTaskPoolList_ = ((RepeatedField<int>)(other.competitionTaskPoolList_)).Clone();
			participationRequirementsTaskList_ = ((RepeatedField<Cfg.Cultivation.ParticipationRequirementsTask>)(other.participationRequirementsTaskList_)).Clone();
			weatherRandomID_ = other.weatherRandomID_;
			festivalRandomID_ = other.festivalRandomID_;
			intelCount_ = other.intelCount_;
			intelWeightList_ = ((RepeatedField<int>)(other.intelWeightList_)).Clone();
			storyDungeonList_ = ((RepeatedField<Cfg.Cultivation.StoryDungeonMapping>)(other.storyDungeonList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationScheduleDifficulty Clone()
		{
			return new CCultivationScheduleDifficulty(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Equals((Cfg.Cultivation.CCultivationScheduleDifficulty)(other as CCultivationScheduleDifficulty));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationScheduleDifficulty other)
		{
			int num = ((other != null) ? 31 : 9);
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID != ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).ExtraRewardTaskTextID) ? 38 : 6);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty == ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).Difficulty) ? 27 : 20);
					break;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLivePoolID == ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).FixedLivePoolID) ? 30 : 16);
					break;
				case 41:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraChangePressure == ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).CompetitionTaskExtraChangePressure) ? 7 : 40);
					break;
				case 28:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FestivalRandomID != ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).FestivalRandomID) ? 35 : 12);
					break;
				case 21:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).WeatherRandomID == ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).WeatherRandomID) ? 28 : 33);
					break;
				case 38:
					return (byte)(0) != 0;
				case 23:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID != ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).ID) ? 17 : 2);
					break;
				case 33:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 29:
					num = (((RepeatedField<Cfg.Cultivation.StoryDungeonMapping>)(storyDungeonList_)).Equals((RepeatedField<Cfg.Cultivation.StoryDungeonMapping>)(other.storyDungeonList_)) ? 36 : 15);
					break;
				case 40:
					return (byte)(0) != 0;
				case 32:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					return (byte)(0) != 0;
				case 35:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 34:
					num = (((RepeatedField<int>)(intelWeightList_)).Equals((RepeatedField<int>)(other.intelWeightList_)) ? 29 : 8);
					break;
				case 6:
					num = ((!((RepeatedField<int>)(competitionTaskPoolList_)).Equals((RepeatedField<int>)(other.competitionTaskPoolList_))) ? 14 : 39);
					break;
				case 10:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningPoolID != ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).TraningPoolID) ? 0 : 5);
					break;
				case 31:
					num = ((other != this) ? 23 : 19);
					break;
				case 30:
					num = (((RepeatedField<int>)(livePoolList_)).Equals((RepeatedField<int>)(other.livePoolList_)) ? 3 : 4);
					break;
				case 12:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).IntelCount != ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).IntelCount) ? 26 : 34);
					break;
				case 16:
					return (byte)(0) != 0;
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 37:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningExralPercent == ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).TraningExralPercent) ? 41 : 25);
					break;
				case 39:
					num = ((!((RepeatedField<Cfg.Cultivation.ParticipationRequirementsTask>)(participationRequirementsTaskList_)).Equals((RepeatedField<Cfg.Cultivation.ParticipationRequirementsTask>)(other.participationRequirementsTaskList_))) ? 13 : 21);
					break;
				case 5:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).LiveExtraPercent != ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).LiveExtraPercent) ? 18 : 37);
					break;
				case 3:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).NoConditionLivePoolID == ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).NoConditionLivePoolID) ? 10 : 22);
					break;
				case 7:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraReward == ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).CompetitionTaskExtraReward) ? 11 : 1);
					break;
				case 27:
					num = ((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLiveID != ((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).FixedLiveID) ? 32 : 24);
					break;
				case 19:
					return (byte)(1) != 0;
				case 36:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 23;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 ^= ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningPoolID.GetHashCode();
					goto IL_04cc;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLiveID.GetHashCode()));
					goto IL_04ff;
				case 27:
					num2 = ExprUtility.Xor((num2), (competitionTaskPoolList_.GetHashCode()));
					num2 ^= participationRequirementsTaskList_.GetHashCode();
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).WeatherRandomID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_03c8;
				case 21:
					num2 ^= ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty.GetHashCode();
					goto IL_014d;
				case 16:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FestivalRandomID != 0)
					{
						num = 26;
						continue;
					}
					goto IL_044e;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraReward.GetHashCode()));
					goto IL_0390;
				case 18:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningPoolID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_04cc;
				case 19:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty != 0)
					{
						num = 21;
						continue;
					}
					goto IL_014d;
				case 26:
					num2 ^= ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FestivalRandomID.GetHashCode();
					goto IL_044e;
				case 2:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0089;
				case 3:
					num2 ^= ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).NoConditionLivePoolID.GetHashCode();
					goto IL_050a;
				case 13:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLiveID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_04ff;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraChangePressure.GetHashCode()));
					goto IL_01ae;
				case 5:
					num2 ^= intelWeightList_.GetHashCode();
					num2 ^= storyDungeonList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 17;
						continue;
					}
					break;
				case 17:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 20:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).IntelCount != 0)
					{
						num = 29;
						continue;
					}
					goto IL_020f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01e9;
				case 28:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLivePoolID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0137;
				case 1:
					num2 = ExprUtility.Xor((num2), (livePoolList_.GetHashCode()));
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).NoConditionLivePoolID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_050a;
				case 11:
					num2 ^= ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).WeatherRandomID.GetHashCode();
					goto IL_03c8;
				case 25:
					num2 ^= ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningExralPercent.GetHashCode();
					goto IL_017c;
				case 0:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningExralPercent != 0)
					{
						num = 25;
						continue;
					}
					goto IL_017c;
				case 12:
					num2 ^= ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLivePoolID.GetHashCode();
					goto IL_0137;
				case 10:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID.GetHashCode()));
					goto IL_01e9;
				case 29:
					num2 ^= ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).IntelCount.GetHashCode();
					goto IL_020f;
				case 15:
					num2 ^= ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID.GetHashCode();
					goto IL_0089;
				case 6:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).LiveExtraPercent != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0385;
				case 22:
					num2 ^= ((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).LiveExtraPercent.GetHashCode();
					goto IL_0385;
				case 14:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraChangePressure != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01ae;
				case 24:
					{
						if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraReward != 0)
						{
							num = 9;
							continue;
						}
						goto IL_0390;
					}
					IL_04ff:
					num = 28;
					continue;
					IL_0390:
					num = 2;
					continue;
					IL_0385:
					num = 0;
					continue;
					IL_017c:
					num = 14;
					continue;
					IL_044e:
					num = 20;
					continue;
					IL_0137:
					num = 1;
					continue;
					IL_01e9:
					num = 19;
					continue;
					IL_014d:
					num = 13;
					continue;
					IL_020f:
					num = 5;
					continue;
					IL_01ae:
					num = 24;
					continue;
					IL_04cc:
					num = 6;
					continue;
					IL_050a:
					num = 18;
					continue;
					IL_03c8:
					num = 16;
					continue;
					IL_0089:
					num = 27;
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
						goto __obf_state_967_default;
			__obf_state_967_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FestivalRandomID));
				goto IL_0345;
			__obf_state_967_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningExralPercent));
				goto IL_010c;
			__obf_state_967_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).WeatherRandomID));
				goto IL_033a;
			__obf_state_967_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLivePoolID));
				goto IL_020c;
			__obf_state_967_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningPoolID));
				goto IL_035b;
			__obf_state_967_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).NoConditionLivePoolID));
				goto IL_02c3;
			__obf_state_967_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID));
				goto IL_0518;
			__obf_state_967_20:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLivePoolID != 0)
				{
					goto __obf_state_967_2;
				}
				goto IL_020c;
			__obf_state_967_15:
				((RepeatedField<int>)(intelWeightList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_intelWeightList_codec));
				((RepeatedField<Cfg.Cultivation.StoryDungeonMapping>)(storyDungeonList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.StoryDungeonMapping>)(_repeated_storyDungeonList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_967_12;
				}
				return;
			__obf_state_967_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID));
				goto IL_0616;
			__obf_state_967_11:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLiveID != 0)
				{
					goto __obf_state_967_21;
				}
				goto IL_0468;
			__obf_state_967_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraChangePressure));
				goto IL_03d3;
			__obf_state_967_18:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).LiveExtraPercent != 0)
				{
					goto __obf_state_967_25;
				}
				goto IL_028d;
			__obf_state_967_26:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningPoolID != 0)
				{
					goto __obf_state_967_7;
				}
				goto IL_035b;
			__obf_state_967_27:
				((RepeatedField<int>)(competitionTaskPoolList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_competitionTaskPoolList_codec));
				((RepeatedField<Cfg.Cultivation.ParticipationRequirementsTask>)(participationRequirementsTaskList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.ParticipationRequirementsTask>)(_repeated_participationRequirementsTaskList_codec));
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).WeatherRandomID != 0)
				{
					goto __obf_state_967_10;
				}
				goto IL_033a;
			__obf_state_967_19:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningExralPercent != 0)
				{
					goto __obf_state_967_0;
				}
				goto IL_010c;
			__obf_state_967_8:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).IntelCount != 0)
				{
					goto __obf_state_967_17;
				}
				goto IL_0366;
			__obf_state_967_14:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraChangePressure != 0)
				{
					goto __obf_state_967_29;
				}
				goto IL_03d3;
			__obf_state_967_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).IntelCount));
				goto IL_0366;
			__obf_state_967_12:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_967_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLiveID));
				goto IL_0468;
			__obf_state_967_5:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty != 0)
				{
					goto __obf_state_967_28;
				}
				goto IL_02a3;
			__obf_state_967_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).LiveExtraPercent));
				goto IL_028d;
			__obf_state_967_24:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FestivalRandomID != 0)
				{
					goto __obf_state_967_1;
				}
				goto IL_0345;
			__obf_state_967_9:
				((RepeatedField<int>)(livePoolList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_livePoolList_codec));
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).NoConditionLivePoolID != 0)
				{
					goto __obf_state_967_22;
				}
				goto IL_02c3;
			__obf_state_967_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraReward));
				goto IL_04e2;
			__obf_state_967_default:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID != 0)
				{
					goto __obf_state_967_6;
				}
				goto IL_0518;
			__obf_state_967_16:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraReward != 0)
				{
					goto __obf_state_967_13;
				}
				goto IL_04e2;
			__obf_state_967_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty));
				goto IL_02a3;
			__obf_state_967_4:
				{
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID != 0)
					{
						goto __obf_state_967_3;
					}
					goto IL_0616;
				}
			IL_0345:
				goto __obf_state_967_8;
			IL_0518:
				goto __obf_state_967_5;
			IL_04e2:
				goto __obf_state_967_4;
			IL_02c3:
				goto __obf_state_967_26;
			IL_02a3:
				goto __obf_state_967_11;
			IL_035b:
				goto __obf_state_967_18;
			IL_0366:
				goto __obf_state_967_15;
			IL_020c:
				goto __obf_state_967_9;
			IL_033a:
				goto __obf_state_967_24;
			IL_028d:
				goto __obf_state_967_19;
			IL_03d3:
				goto __obf_state_967_16;
			IL_010c:
				goto __obf_state_967_14;
			IL_0468:
				goto __obf_state_967_20;
			IL_0616:
				goto __obf_state_967_27;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLiveID))));
					goto IL_03ee;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningExralPercent));
					goto IL_0648;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty));
					goto IL_02e5;
				case 23:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FestivalRandomID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0328;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_05d5;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).WeatherRandomID));
					goto IL_01e9;
				case 28:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraChangePressure != 0)
					{
						num = 1;
						continue;
					}
					goto IL_063d;
				case 9:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FestivalRandomID));
					goto IL_0328;
				case 29:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).LiveExtraPercent));
					goto IL_055a;
				case 8:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningExralPercent != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0648;
				case 4:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).IntelCount));
					goto IL_0154;
				case 11:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(livePoolList_)).CalculateSize((FieldCodec<int>)(_repeated_livePoolList_codec))));
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).NoConditionLivePoolID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_033e;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLivePoolID))))));
					goto IL_0632;
				case 24:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLiveID != 0)
					{
						num = 21;
						continue;
					}
					goto IL_03ee;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 26:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraReward))))));
					goto IL_0454;
				case 5:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraReward != 0)
					{
						num = 26;
						continue;
					}
					goto IL_0454;
				case 27:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLivePoolID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0632;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID))))));
					goto IL_05d5;
				case 18:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).LiveExtraPercent != 0)
					{
						num = 29;
						continue;
					}
					goto IL_055a;
				case 14:
					num2 += ((RepeatedField<int>)(intelWeightList_)).CalculateSize((FieldCodec<int>)(_repeated_intelWeightList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.StoryDungeonMapping>)(storyDungeonList_)).CalculateSize((FieldCodec<Cfg.Cultivation.StoryDungeonMapping>)(_repeated_storyDungeonList_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 20:
					num2 += ((RepeatedField<int>)(competitionTaskPoolList_)).CalculateSize((FieldCodec<int>)(_repeated_competitionTaskPoolList_codec));
					num2 += ((RepeatedField<Cfg.Cultivation.ParticipationRequirementsTask>)(participationRequirementsTaskList_)).CalculateSize((FieldCodec<Cfg.Cultivation.ParticipationRequirementsTask>)(_repeated_participationRequirementsTaskList_codec));
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).WeatherRandomID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01e9;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraChangePressure))));
					goto IL_063d;
				case 17:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID))));
					goto IL_0449;
				case 25:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningPoolID))));
					goto IL_0653;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).NoConditionLivePoolID));
					goto IL_033e;
				case 19:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty != 0)
					{
						num = 2;
						continue;
					}
					goto IL_02e5;
				case 16:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningPoolID != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0653;
				case 13:
					if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).IntelCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0154;
				case 22:
					{
						if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID != 0)
						{
							num = 17;
							continue;
						}
						goto IL_0449;
					}
					IL_063d:
					num = 5;
					continue;
					IL_01e9:
					num = 23;
					continue;
					IL_0653:
					num = 18;
					continue;
					IL_0449:
					num = 20;
					continue;
					IL_05d5:
					num = 19;
					continue;
					IL_03ee:
					num = 27;
					continue;
					IL_0328:
					num = 13;
					continue;
					IL_0454:
					num = 22;
					continue;
					IL_0632:
					num = 11;
					continue;
					IL_02e5:
					num = 24;
					continue;
					IL_033e:
					num = 16;
					continue;
					IL_0154:
					num = 14;
					continue;
					IL_055a:
					num = 8;
					continue;
					IL_0648:
					num = 28;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationScheduleDifficulty other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_968_default;
			__obf_state_968_12:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).TraningExralPercent != 0)
				{
					goto __obf_state_968_14;
				}
				goto IL_0119;
			__obf_state_968_14:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningExralPercent = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).TraningExralPercent);
				goto IL_0119;
			__obf_state_968_5:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraReward = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).CompetitionTaskExtraReward);
				goto IL_0175;
			__obf_state_968_9:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).ExtraRewardTaskTextID);
				goto IL_02ad;
			__obf_state_968_1:
				((RepeatedField<int>)(livePoolList_)).Add((IEnumerable<int>)(other.livePoolList_));
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).NoConditionLivePoolID != 0)
				{
					goto __obf_state_968_22;
				}
				goto IL_0275;
			__obf_state_968_17:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).FestivalRandomID != 0)
				{
					goto __obf_state_968_18;
				}
				goto IL_0209;
			__obf_state_968_13:
				((RepeatedField<int>)(competitionTaskPoolList_)).Add((IEnumerable<int>)(other.competitionTaskPoolList_));
				((RepeatedField<Cfg.Cultivation.ParticipationRequirementsTask>)(participationRequirementsTaskList_)).Add((IEnumerable<Cfg.Cultivation.ParticipationRequirementsTask>)(other.participationRequirementsTaskList_));
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).WeatherRandomID != 0)
				{
					goto __obf_state_968_15;
				}
				goto IL_0214;
			__obf_state_968_15:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).WeatherRandomID = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).WeatherRandomID);
				goto IL_0214;
			__obf_state_968_23:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLiveID = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).FixedLiveID);
				goto IL_0488;
			__obf_state_968_7:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).LiveExtraPercent = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).LiveExtraPercent);
				goto IL_00f6;
			__obf_state_968_25:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).Difficulty != 0)
				{
					goto __obf_state_968_4;
				}
				goto IL_00ab;
			__obf_state_968_20:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).ID);
				goto IL_0316;
			__obf_state_968_2:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).FixedLivePoolID != 0)
				{
					goto __obf_state_968_19;
				}
				goto IL_019d;
			__obf_state_968_0:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningPoolID = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).TraningPoolID);
				goto IL_03c4;
			__obf_state_968_21:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).CompetitionTaskExtraChangePressure != 0)
				{
					goto __obf_state_968_27;
				}
				goto IL_0321;
			__obf_state_968_11:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).IntelCount = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).IntelCount);
				goto IL_00c8;
			__obf_state_968_28:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).CompetitionTaskExtraReward != 0)
				{
					goto __obf_state_968_5;
				}
				goto IL_0175;
			__obf_state_968_18:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FestivalRandomID = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).FestivalRandomID);
				goto IL_0209;
			__obf_state_968_8:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).IntelCount != 0)
				{
					goto __obf_state_968_11;
				}
				goto IL_00c8;
			__obf_state_968_27:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraChangePressure = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).CompetitionTaskExtraChangePressure);
				goto IL_0321;
			__obf_state_968_24:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).TraningPoolID != 0)
				{
					goto __obf_state_968_0;
				}
				goto IL_03c4;
			__obf_state_968_6:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).ExtraRewardTaskTextID != 0)
				{
					goto __obf_state_968_9;
				}
				goto IL_02ad;
			__obf_state_968_4:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).Difficulty);
				goto IL_00ab;
			__obf_state_968_default:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).ID != 0)
				{
					goto __obf_state_968_20;
				}
				goto IL_0316;
			__obf_state_968_26:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).LiveExtraPercent != 0)
				{
					goto __obf_state_968_7;
				}
				goto IL_00f6;
			__obf_state_968_16:
				if (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).FixedLiveID != 0)
				{
					goto __obf_state_968_23;
				}
				goto IL_0488;
			__obf_state_968_22:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).NoConditionLivePoolID = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).NoConditionLivePoolID);
				goto IL_0275;
			__obf_state_968_19:
				((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLivePoolID = (((Cfg.Cultivation.CCultivationScheduleDifficulty)(other)).FixedLivePoolID);
				goto IL_019d;
			__obf_state_968_10:
				{
					((RepeatedField<int>)(intelWeightList_)).Add((IEnumerable<int>)(other.intelWeightList_));
					((RepeatedField<Cfg.Cultivation.StoryDungeonMapping>)(storyDungeonList_)).Add((IEnumerable<Cfg.Cultivation.StoryDungeonMapping>)(other.storyDungeonList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0209:
				goto __obf_state_968_8;
			IL_0119:
				goto __obf_state_968_21;
			IL_0275:
				goto __obf_state_968_24;
			IL_00c8:
				goto __obf_state_968_10;
			IL_02ad:
				goto __obf_state_968_13;
			IL_0321:
				goto __obf_state_968_28;
			IL_03c4:
				goto __obf_state_968_26;
			IL_019d:
				goto __obf_state_968_1;
			IL_0316:
				goto __obf_state_968_25;
			IL_0175:
				goto __obf_state_968_6;
			IL_00ab:
				goto __obf_state_968_16;
			IL_00f6:
				goto __obf_state_968_12;
			IL_0488:
				goto __obf_state_968_2;
			IL_0214:
				goto __obf_state_968_17;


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
					case 32:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).WeatherRandomID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLivePoolID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 38:
						if (num2 != (uint)(144))
						{
							num = 47;
							continue;
						}
						goto IL_02b9;
					case 47:
						if (num2 != (uint)(146))
						{
							num = 12;
							continue;
						}
						goto IL_02b9;
					case 5:
						num = ((num2 > (uint)56) ? 27 : 24);
						continue;
					case 22:
						if (num2 != (uint)56)
						{
							goto IL_012a;
						}
						num = 13;
						continue;
					case 39:
						num = ((num2 == (uint)32) ? 4 : 21);
						continue;
					case 18:
						if (num2 != (uint)106)
						{
							num = 7;
							continue;
						}
						goto IL_06ea;
					case 34:
						num = ((num2 > (uint)(40)) ? 5 : 26);
						continue;
					case 45:
						num = ((num2 <= (uint)(537900291 ^ 0x200FB563)) ? 31 : 16);
						continue;
					case 20:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FixedLiveID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_012a;
						}
						goto IL_0500;
					case 12:
						if (num2 == (uint)(154))
						{
							num = 9;
							continue;
						}
						goto IL_012a;
					case 49:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 30:
						num = ((num2 == (uint)ExprUtility.Add((-171522565), (171522685))) ? 32 : 29);
						continue;
					case 46:
						((RepeatedField<Cfg.Cultivation.ParticipationRequirementsTask>)(participationRequirementsTaskList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.ParticipationRequirementsTask>)(_repeated_participationRequirementsTaskList_codec));
						break;
					case 25:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 19 : 22);
						continue;
					case 31:
						num = ((num2 != (uint)(88)) ? 42 : 3);
						continue;
					case 35:
						((RepeatedField<int>)(competitionTaskPoolList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_competitionTaskPoolList_codec));
						break;
					case 23:
						((RepeatedField<int>)(livePoolList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_livePoolList_codec));
						break;
					case 36:
						num = ((num2 == (uint)(24)) ? 20 : 39);
						continue;
					case 42:
						if (num2 == (uint)(537900291 ^ 0x200FB563))
						{
							num = 49;
							continue;
						}
						goto IL_012a;
					case 15:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraChangePressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 40:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningExralPercent = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						if (num2 != (uint)(136))
						{
							goto IL_012a;
						}
						num = 33;
						continue;
					default:
						num = ((num2 > (uint)80) ? 44 : 34);
						continue;
					case 29:
						num = ((num2 != (uint)(128)) ? 17 : 0);
						continue;
					case 26:
						num = ((num2 > (uint)16) ? 36 : 43);
						continue;
					case 41:
						((RepeatedField<int>)(intelWeightList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_intelWeightList_codec));
						break;
					case 16:
						if (num2 != (uint)104)
						{
							num = 18;
							continue;
						}
						goto IL_06ea;
					case 8:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).LiveExtraPercent = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).NoConditionLivePoolID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						num = ((num2 <= (uint)(136)) ? 30 : 38);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 13:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).TraningPoolID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 43:
						num = ((num2 != (uint)8) ? 10 : 40);
						continue;
					case 3:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).CompetitionTaskExtraReward = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						num = ((num2 != (uint)64) ? 37 : 8);
						continue;
					case 33:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).IntelCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)(114))
						{
							goto IL_012a;
						}
						num = 46;
						continue;
					case 9:
						((RepeatedField<Cfg.Cultivation.StoryDungeonMapping>)(storyDungeonList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.StoryDungeonMapping>)(_repeated_storyDungeonList_codec));
						break;
					case 6:
						if (num2 != (uint)80)
						{
							goto IL_012a;
						}
						num = 15;
						continue;
					case 24:
						if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							num = 25;
							continue;
						}
						goto IL_0500;
					case 0:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).FestivalRandomID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 48:
						((Cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 37:
						num = ((num2 == (uint)72) ? 11 : 6);
						continue;
					case 44:
						num = ((num2 <= (uint)(114)) ? 45 : 28);
						continue;
					case 10:
						{
							if (num2 != (uint)16)
							{
								goto IL_012a;
							}
							num = 48;
							continue;
						}
						IL_02b9:
						num = 41;
						continue;
						IL_06ea:
						num = 35;
						continue;
						IL_0500:
						num = 23;
						continue;
						IL_012a:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
