namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInfo : IMessage<ZoneCultivateInfo>, IMessage, IEquatable<ZoneCultivateInfo>, IDeepCloneable<ZoneCultivateInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInfo> _parser = new MessageParser<ZoneCultivateInfo>(() => new ZoneCultivateInfo());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int ScheduleIdFieldNumber = 2;

		private int scheduleId_;

		public const int SkipConsumePhysicalFieldNumber = 3;

		private int skipConsumePhysical_;

		public const int RegionIdFieldNumber = 4;

		private int regionId_;

		public const int TeamNameFieldNumber = 8;

		private int teamName_;

		public const int ScriptTypeFieldNumber = 9;

		private int scriptType_;

		public const int LiveCharacterCountLimitFieldNumber = 10;

		private int liveCharacterCountLimit_;

		public const int FansFieldNumber = 11;

		private int fans_;

		public const int PointsFieldNumber = 12;

		private int points_;

		public const int ScheduleTypeFieldNumber = 14;

		private int scheduleType_;

		public const int PreviewOpponentMaskFieldNumber = 15;

		private int previewOpponentMask_;

		public const int ScriptStateFieldNumber = 16;

		private int scriptState_;

		public const int StartCountFieldNumber = 17;

		private int startCount_;

		public const int ScoreMatchCurScoreFieldNumber = 18;

		private int scoreMatchCurScore_;

		public const int ScoreMatchPassThresholdFieldNumber = 19;

		private int scoreMatchPassThreshold_;

		public const int HasForceNextStageFieldNumber = 20;

		private int hasForceNextStage_;

		public const int CurScriptStartCountFieldNumber = 21;

		private int curScriptStartCount_;

		public const int CalendarInfoListFieldNumber = 24;

		private static readonly FieldCodec<ZoneCultivateCalendarInfoItem> _repeated_calendarInfoList_codec = FieldCodec.ForMessage(((uint)(194)), (MessageParser<ZoneCultivateCalendarInfoItem>)(ZoneCultivateCalendarInfoItem.Parser));

		private readonly RepeatedField<ZoneCultivateCalendarInfoItem> calendarInfoList_;

		public const int DayArrangeInfoFieldNumber = 25;

		private ZoneCultivateDayArrangeInfo dayArrangeInfo_;

		public const int NightArrangeInfoFieldNumber = 26;

		private ZoneCultivateNightArrangeInfo nightArrangeInfo_;

		public const int CharacterListFieldNumber = 31;

		private static readonly FieldCodec<ZoneCultivateCharacterInfo> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)250), (MessageParser<ZoneCultivateCharacterInfo>)(ZoneCultivateCharacterInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterInfo> characterList_;

		public const int MercenaryChangeFieldNumber = 33;

		private ZoneCultivateMercenaryInfo mercenaryChange_;

		public const int ScheduleStageFieldNumber = 41;

		private int scheduleStage_;

		public const int WatchingIpIdFieldNumber = 42;

		private int watchingIpId_;

		public const int InvestigateFlagFieldNumber = 43;

		private int investigateFlag_;

		public const int NightHealingIpIdFieldNumber = 44;

		private int nightHealingIpId_;

		public const int MercenaryFlagFieldNumber = 45;

		private int mercenaryFlag_;

		public const int DifficultyFieldNumber = 46;

		private int difficulty_;

		public const int GuestIpIdFieldNumber = 47;

		private int guestIpId_;

		public const int BattleOpponentInfoFieldNumber = 52;

		private CellBoxTeamInfo battleOpponentInfo_;

		public const int BattlePlayerInfoFieldNumber = 53;

		private CellBoxTeamInfo battlePlayerInfo_;

		public const int DungeonInfoFieldNumber = 54;

		private ZoneCultivateDungeonInfo dungeonInfo_;

		public const int ExplosionPointInfoFieldNumber = 55;

		private ZoneCultivateExplosionPointInfo explosionPointInfo_;

		public const int BattleSimpleInfoFieldNumber = 56;

		private ZoneCultivateBattleSimpleInfo battleSimpleInfo_;

		public const int StoryInfoFieldNumber = 61;

		private ZoneCultivateStoryInfoMsg storyInfo_;

		public const int RatingInfoFieldNumber = 62;

		private PlayerCultivateScriptRatingMsg ratingInfo_;

		public const int InquiryInfoFieldNumber = 63;

		private ZoneCultivateInquiryInfo inquiryInfo_;

		public const int HistoryInfoFieldNumber = 64;

		private ZoneCultivateHistoryInfo historyInfo_;

		public const int ChessCardUpgradeInfoFieldNumber = 66;

		private ZoneCultivateChessCardUpgradeInfo chessCardUpgradeInfo_;

		public const int NightBattleInfoFieldNumber = 67;

		private ZoneCultivateNightBattleInfo nightBattleInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[0x663CB294 ^ 1715253903];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleId
		{
			get
			{
				return scheduleId_;
			}
			set
			{
				scheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkipConsumePhysical
		{
			get
			{
				return skipConsumePhysical_;
			}
			set
			{
				skipConsumePhysical_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RegionId
		{
			get
			{
				return regionId_;
			}
			set
			{
				regionId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamName
		{
			get
			{
				return teamName_;
			}
			set
			{
				teamName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptType
		{
			get
			{
				return scriptType_;
			}
			set
			{
				scriptType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LiveCharacterCountLimit
		{
			get
			{
				return liveCharacterCountLimit_;
			}
			set
			{
				liveCharacterCountLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Fans
		{
			get
			{
				return fans_;
			}
			set
			{
				fans_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Points
		{
			get
			{
				return points_;
			}
			set
			{
				points_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PreviewOpponentMask
		{
			get
			{
				return previewOpponentMask_;
			}
			set
			{
				previewOpponentMask_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptState
		{
			get
			{
				return scriptState_;
			}
			set
			{
				scriptState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StartCount
		{
			get
			{
				return startCount_;
			}
			set
			{
				startCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScoreMatchCurScore
		{
			get
			{
				return scoreMatchCurScore_;
			}
			set
			{
				scoreMatchCurScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScoreMatchPassThreshold
		{
			get
			{
				return scoreMatchPassThreshold_;
			}
			set
			{
				scoreMatchPassThreshold_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int HasForceNextStage
		{
			get
			{
				return hasForceNextStage_;
			}
			set
			{
				hasForceNextStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurScriptStartCount
		{
			get
			{
				return curScriptStartCount_;
			}
			set
			{
				curScriptStartCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCalendarInfoItem> CalendarInfoList => calendarInfoList_;

		[DebuggerNonUserCode]
		public ZoneCultivateDayArrangeInfo DayArrangeInfo
		{
			get
			{
				return dayArrangeInfo_;
			}
			set
			{
				dayArrangeInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightArrangeInfo NightArrangeInfo
		{
			get
			{
				return nightArrangeInfo_;
			}
			set
			{
				nightArrangeInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterInfo> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public ZoneCultivateMercenaryInfo MercenaryChange
		{
			get
			{
				return mercenaryChange_;
			}
			set
			{
				mercenaryChange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleStage
		{
			get
			{
				return scheduleStage_;
			}
			set
			{
				scheduleStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WatchingIpId
		{
			get
			{
				return watchingIpId_;
			}
			set
			{
				watchingIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InvestigateFlag
		{
			get
			{
				return investigateFlag_;
			}
			set
			{
				investigateFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightHealingIpId
		{
			get
			{
				return nightHealingIpId_;
			}
			set
			{
				nightHealingIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MercenaryFlag
		{
			get
			{
				return mercenaryFlag_;
			}
			set
			{
				mercenaryFlag_ = value;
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
		public int GuestIpId
		{
			get
			{
				return guestIpId_;
			}
			set
			{
				guestIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo BattleOpponentInfo
		{
			get
			{
				return battleOpponentInfo_;
			}
			set
			{
				battleOpponentInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo BattlePlayerInfo
		{
			get
			{
				return battlePlayerInfo_;
			}
			set
			{
				battlePlayerInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateDungeonInfo DungeonInfo
		{
			get
			{
				return dungeonInfo_;
			}
			set
			{
				dungeonInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExplosionPointInfo ExplosionPointInfo
		{
			get
			{
				return explosionPointInfo_;
			}
			set
			{
				explosionPointInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateBattleSimpleInfo BattleSimpleInfo
		{
			get
			{
				return battleSimpleInfo_;
			}
			set
			{
				battleSimpleInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryInfoMsg StoryInfo
		{
			get
			{
				return storyInfo_;
			}
			set
			{
				storyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptRatingMsg RatingInfo
		{
			get
			{
				return ratingInfo_;
			}
			set
			{
				ratingInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryInfo InquiryInfo
		{
			get
			{
				return inquiryInfo_;
			}
			set
			{
				inquiryInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateHistoryInfo HistoryInfo
		{
			get
			{
				return historyInfo_;
			}
			set
			{
				historyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChessCardUpgradeInfo ChessCardUpgradeInfo
		{
			get
			{
				return chessCardUpgradeInfo_;
			}
			set
			{
				chessCardUpgradeInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNightBattleInfo NightBattleInfo
		{
			get
			{
				return nightBattleInfo_;
			}
			set
			{
				nightBattleInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfo()
		{
			calendarInfoList_ = new RepeatedField<ZoneCultivateCalendarInfoItem>();
			characterList_ = new RepeatedField<ZoneCultivateCharacterInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfo(ZoneCultivateInfo other)
		{
			int num = 30;
			ZoneCultivateInfo zoneCultivateInfo11 = default;
			ZoneCultivateInfo zoneCultivateInfo5 = default;
			ZoneCultivateInfo zoneCultivateInfo9 = default;
			ZoneCultivateInfo zoneCultivateInfo27 = default;
			ZoneCultivateInfo zoneCultivateInfo3 = default;
			ZoneCultivateInfo zoneCultivateInfo23 = default;
			ZoneCultivateInfo zoneCultivateInfo34 = default;
			object obj21 = default;
			ZoneCultivateInfo zoneCultivateInfo35 = default;
			ZoneCultivateInfo zoneCultivateInfo29 = default;
			object obj17 = default;
			ZoneCultivateInfo zoneCultivateInfo13 = default;
			ZoneCultivateInfo zoneCultivateInfo15 = default;
			ZoneCultivateInfo zoneCultivateInfo24 = default;
			ZoneCultivateInfo zoneCultivateInfo38 = default;
			object obj24 = default;
			ZoneCultivateInfo zoneCultivateInfo21 = default;
			ZoneCultivateInfo zoneCultivateInfo42 = default;
			object obj28 = default;
			ZoneCultivateInfo zoneCultivateInfo41 = default;
			object obj27 = default;
			ZoneCultivateInfo zoneCultivateInfo19 = default;
			ZoneCultivateInfo zoneCultivateInfo37 = default;
			object obj23 = default;
			ZoneCultivateInfo zoneCultivateInfo7 = default;
			ZoneCultivateInfo zoneCultivateInfo31 = default;
			ZoneCultivateInfo zoneCultivateInfo33 = default;
			object obj20 = default;
			ZoneCultivateInfo zoneCultivateInfo28 = default;
			object obj16 = default;
			ZoneCultivateInfo zoneCultivateInfo17 = default;
			object obj10 = default;
			ZoneCultivateInfo zoneCultivateInfo14 = default;
			object obj8 = default;
			ZoneCultivateInfo zoneCultivateInfo10 = default;
			object obj6 = default;
			ZoneCultivateInfo zoneCultivateInfo6 = default;
			object obj4 = default;
			ZoneCultivateInfo zoneCultivateInfo2 = default;
			object obj2 = default;
			ZoneCultivateInfo zoneCultivateInfo = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateInfo zoneCultivateInfo25;
				object obj14;
				ZoneCultivateInfo zoneCultivateInfo4;
				object obj3;
				ZoneCultivateInfo zoneCultivateInfo8;
				object obj5;
				ZoneCultivateInfo zoneCultivateInfo26;
				object obj15;
				ZoneCultivateInfo zoneCultivateInfo32;
				object obj19;
				ZoneCultivateInfo zoneCultivateInfo22;
				object obj13;
				ZoneCultivateInfo zoneCultivateInfo16;
				object obj9;
				ZoneCultivateInfo zoneCultivateInfo12;
				object obj7;
				ZoneCultivateInfo zoneCultivateInfo36;
				object obj22;
				ZoneCultivateInfo zoneCultivateInfo40;
				object obj26;
				ZoneCultivateInfo zoneCultivateInfo39;
				object obj25;
				ZoneCultivateInfo zoneCultivateInfo20;
				object obj12;
				ZoneCultivateInfo zoneCultivateInfo30;
				object obj18;
				ZoneCultivateInfo zoneCultivateInfo18;
				object obj11;
				switch (num)
				{
				case 4:
					zoneCultivateInfo25 = zoneCultivateInfo11;
					obj14 = null;
					goto IL_06b2;
				case 15:
					zoneCultivateInfo4 = zoneCultivateInfo5;
					obj3 = ((ZoneCultivateHistoryInfo)(other.historyInfo_)).Clone();
					goto IL_0704;
				case 38:
					zoneCultivateInfo8 = zoneCultivateInfo9;
					obj5 = null;
					goto IL_0660;
				case 21:
					zoneCultivateInfo26 = zoneCultivateInfo27;
					obj15 = ((ZoneCultivateDayArrangeInfo)(other.dayArrangeInfo_)).Clone();
					goto IL_0543;
				case 6:
					zoneCultivateInfo32 = zoneCultivateInfo3;
					obj19 = null;
					goto IL_05e5;
				case 0:
					zoneCultivateInfo22 = zoneCultivateInfo23;
					obj13 = null;
					goto IL_060e;
				case 11:
					zoneCultivateInfo34.dungeonInfo_ = (ZoneCultivateDungeonInfo)obj21;
					if (other.explosionPointInfo_ == null)
					{
						zoneCultivateInfo35 = this;
						num = 19;
					}
					else
					{
						zoneCultivateInfo35 = this;
						num = 27;
					}
					continue;
				case 31:
					zoneCultivateInfo29.mercenaryChange_ = (ZoneCultivateMercenaryInfo)obj17;
					scheduleStage_ = other.scheduleStage_;
					watchingIpId_ = other.watchingIpId_;
					investigateFlag_ = other.investigateFlag_;
					nightHealingIpId_ = other.nightHealingIpId_;
					mercenaryFlag_ = other.mercenaryFlag_;
					difficulty_ = other.difficulty_;
					guestIpId_ = other.guestIpId_;
					if (other.battleOpponentInfo_ == null)
					{
						zoneCultivateInfo13 = this;
						num = 22;
					}
					else
					{
						zoneCultivateInfo13 = this;
						num = 39;
					}
					continue;
				case 40:
					zoneCultivateInfo26 = zoneCultivateInfo27;
					obj15 = null;
					goto IL_0543;
				case 25:
					zoneCultivateInfo25 = zoneCultivateInfo11;
					obj14 = ((PlayerCultivateScriptRatingMsg)(other.ratingInfo_)).Clone();
					goto IL_06b2;
				case 33:
					zoneCultivateInfo16 = zoneCultivateInfo15;
					obj9 = null;
					goto IL_072d;
				case 22:
					zoneCultivateInfo12 = zoneCultivateInfo13;
					obj7 = null;
					goto IL_05bc;
				case 13:
					zoneCultivateInfo4 = zoneCultivateInfo5;
					obj3 = null;
					goto IL_0704;
				case 23:
					zoneCultivateInfo36 = zoneCultivateInfo24;
					obj22 = null;
					goto IL_0756;
				case 39:
					zoneCultivateInfo12 = zoneCultivateInfo13;
					obj7 = ((CellBoxTeamInfo)(other.battleOpponentInfo_)).Clone();
					goto IL_05bc;
				case 37:
					zoneCultivateInfo38.nightArrangeInfo_ = (ZoneCultivateNightArrangeInfo)obj24;
					characterList_ = ((RepeatedField<ZoneCultivateCharacterInfo>)(other.characterList_)).Clone();
					if (other.mercenaryChange_ == null)
					{
						zoneCultivateInfo21 = this;
						num = 14;
					}
					else
					{
						zoneCultivateInfo21 = this;
						num = 24;
					}
					continue;
				case 20:
					zoneCultivateInfo42.explosionPointInfo_ = (ZoneCultivateExplosionPointInfo)obj28;
					if (other.battleSimpleInfo_ == null)
					{
						zoneCultivateInfo9 = this;
						num = 38;
					}
					else
					{
						zoneCultivateInfo9 = this;
						num = 5;
					}
					continue;
				case 28:
					zoneCultivateInfo41.ratingInfo_ = (PlayerCultivateScriptRatingMsg)obj27;
					if (other.inquiryInfo_ == null)
					{
						zoneCultivateInfo19 = this;
						num = 7;
					}
					else
					{
						zoneCultivateInfo19 = this;
						num = 16;
					}
					continue;
				case 27:
					zoneCultivateInfo40 = zoneCultivateInfo35;
					obj26 = ((ZoneCultivateExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_0637;
				case 3:
					zoneCultivateInfo37.inquiryInfo_ = (ZoneCultivateInquiryInfo)obj23;
					if (other.historyInfo_ == null)
					{
						zoneCultivateInfo5 = this;
						num = 13;
					}
					else
					{
						zoneCultivateInfo5 = this;
						num = 15;
					}
					continue;
				case 19:
					zoneCultivateInfo40 = zoneCultivateInfo35;
					obj26 = null;
					goto IL_0637;
				case 17:
					zoneCultivateInfo39 = zoneCultivateInfo7;
					obj25 = null;
					goto IL_0689;
				case 41:
					zoneCultivateInfo16 = zoneCultivateInfo15;
					obj9 = ((ZoneCultivateChessCardUpgradeInfo)(other.chessCardUpgradeInfo_)).Clone();
					goto IL_072d;
				case 42:
					zoneCultivateInfo39 = zoneCultivateInfo7;
					obj25 = ((ZoneCultivateStoryInfoMsg)(other.storyInfo_)).Clone();
					goto IL_0689;
				case 24:
					zoneCultivateInfo20 = zoneCultivateInfo21;
					obj12 = ((ZoneCultivateMercenaryInfo)(other.mercenaryChange_)).Clone();
					goto IL_0593;
				case 18:
					zoneCultivateInfo30 = zoneCultivateInfo31;
					obj18 = null;
					goto IL_056a;
				case 16:
					zoneCultivateInfo18 = zoneCultivateInfo19;
					obj11 = ((ZoneCultivateInquiryInfo)(other.inquiryInfo_)).Clone();
					goto IL_06db;
				case 2:
					zoneCultivateInfo36 = zoneCultivateInfo24;
					obj22 = ((ZoneCultivateNightBattleInfo)(other.nightBattleInfo_)).Clone();
					goto IL_0756;
				case 5:
					zoneCultivateInfo8 = zoneCultivateInfo9;
					obj5 = ((ZoneCultivateBattleSimpleInfo)(other.battleSimpleInfo_)).Clone();
					goto IL_0660;
				case 9:
					zoneCultivateInfo33.dayArrangeInfo_ = (ZoneCultivateDayArrangeInfo)obj20;
					if (other.nightArrangeInfo_ == null)
					{
						zoneCultivateInfo31 = this;
						num = 18;
					}
					else
					{
						zoneCultivateInfo31 = this;
						num = 35;
					}
					continue;
				case 8:
					zoneCultivateInfo32 = zoneCultivateInfo3;
					obj19 = ((CellBoxTeamInfo)(other.battlePlayerInfo_)).Clone();
					goto IL_05e5;
				case 35:
					zoneCultivateInfo30 = zoneCultivateInfo31;
					obj18 = ((ZoneCultivateNightArrangeInfo)(other.nightArrangeInfo_)).Clone();
					goto IL_056a;
				case 10:
					zoneCultivateInfo28.battlePlayerInfo_ = (CellBoxTeamInfo)obj16;
					if (other.dungeonInfo_ == null)
					{
						zoneCultivateInfo23 = this;
						num = 0;
					}
					else
					{
						zoneCultivateInfo23 = this;
						num = 1;
					}
					continue;
				case 26:
					zoneCultivateInfo17.chessCardUpgradeInfo_ = (ZoneCultivateChessCardUpgradeInfo)obj10;
					if (other.nightBattleInfo_ == null)
					{
						zoneCultivateInfo24 = this;
						num = 23;
					}
					else
					{
						zoneCultivateInfo24 = this;
						num = 2;
					}
					continue;
				case 1:
					zoneCultivateInfo22 = zoneCultivateInfo23;
					obj13 = ((ZoneCultivateDungeonInfo)(other.dungeonInfo_)).Clone();
					goto IL_060e;
				case 14:
					zoneCultivateInfo20 = zoneCultivateInfo21;
					obj12 = null;
					goto IL_0593;
				case 7:
					zoneCultivateInfo18 = zoneCultivateInfo19;
					obj11 = null;
					goto IL_06db;
				case 32:
					zoneCultivateInfo14.historyInfo_ = (ZoneCultivateHistoryInfo)obj8;
					if (other.chessCardUpgradeInfo_ == null)
					{
						zoneCultivateInfo15 = this;
						num = 33;
					}
					else
					{
						zoneCultivateInfo15 = this;
						num = 41;
					}
					continue;
				case 12:
					zoneCultivateInfo10.storyInfo_ = (ZoneCultivateStoryInfoMsg)obj6;
					if (other.ratingInfo_ == null)
					{
						zoneCultivateInfo11 = this;
						num = 4;
					}
					else
					{
						zoneCultivateInfo11 = this;
						num = 25;
					}
					continue;
				case 34:
					zoneCultivateInfo6.battleSimpleInfo_ = (ZoneCultivateBattleSimpleInfo)obj4;
					if (other.storyInfo_ == null)
					{
						zoneCultivateInfo7 = this;
						num = 17;
					}
					else
					{
						zoneCultivateInfo7 = this;
						num = 42;
					}
					continue;
				case 29:
					zoneCultivateInfo2.battleOpponentInfo_ = (CellBoxTeamInfo)obj2;
					if (other.battlePlayerInfo_ == null)
					{
						zoneCultivateInfo3 = this;
						num = 6;
					}
					else
					{
						zoneCultivateInfo3 = this;
						num = 8;
					}
					continue;
				case 36:
					{
						zoneCultivateInfo.nightBattleInfo_ = (ZoneCultivateNightBattleInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0660:
					obj4 = obj5;
					zoneCultivateInfo6 = zoneCultivateInfo8;
					num = 34;
					continue;
					IL_05bc:
					obj2 = obj7;
					zoneCultivateInfo2 = zoneCultivateInfo12;
					num = 29;
					continue;
					IL_072d:
					obj10 = obj9;
					zoneCultivateInfo17 = zoneCultivateInfo16;
					num = 26;
					continue;
					IL_0704:
					obj8 = obj3;
					zoneCultivateInfo14 = zoneCultivateInfo4;
					num = 32;
					continue;
					IL_06db:
					obj23 = obj11;
					zoneCultivateInfo37 = zoneCultivateInfo18;
					num = 3;
					continue;
					IL_056a:
					obj24 = obj18;
					zoneCultivateInfo38 = zoneCultivateInfo30;
					num = 37;
					continue;
					IL_0593:
					obj17 = obj12;
					zoneCultivateInfo29 = zoneCultivateInfo20;
					num = 31;
					continue;
					IL_0689:
					obj6 = obj25;
					zoneCultivateInfo10 = zoneCultivateInfo39;
					num = 12;
					continue;
					IL_06b2:
					obj27 = obj14;
					zoneCultivateInfo41 = zoneCultivateInfo25;
					num = 28;
					continue;
					IL_0637:
					obj28 = obj26;
					zoneCultivateInfo42 = zoneCultivateInfo40;
					num = 20;
					continue;
					IL_060e:
					obj21 = obj13;
					zoneCultivateInfo34 = zoneCultivateInfo22;
					num = 11;
					continue;
					IL_05e5:
					obj16 = obj19;
					zoneCultivateInfo28 = zoneCultivateInfo32;
					num = 10;
					continue;
					IL_0543:
					obj20 = obj15;
					zoneCultivateInfo33 = zoneCultivateInfo26;
					num = 9;
					continue;
					IL_0756:
					obj = obj22;
					zoneCultivateInfo = zoneCultivateInfo36;
					num = 36;
					continue;
				}
				this..ctor();
				scriptId_ = other.scriptId_;
				scheduleId_ = other.scheduleId_;
				skipConsumePhysical_ = other.skipConsumePhysical_;
				regionId_ = other.regionId_;
				teamName_ = other.teamName_;
				scriptType_ = other.scriptType_;
				liveCharacterCountLimit_ = other.liveCharacterCountLimit_;
				fans_ = other.fans_;
				points_ = other.points_;
				scheduleType_ = other.scheduleType_;
				previewOpponentMask_ = other.previewOpponentMask_;
				scriptState_ = other.scriptState_;
				startCount_ = other.startCount_;
				scoreMatchCurScore_ = other.scoreMatchCurScore_;
				scoreMatchPassThreshold_ = other.scoreMatchPassThreshold_;
				hasForceNextStage_ = other.hasForceNextStage_;
				curScriptStartCount_ = other.curScriptStartCount_;
				calendarInfoList_ = ((RepeatedField<ZoneCultivateCalendarInfoItem>)(other.calendarInfoList_)).Clone();
				if (other.dayArrangeInfo_ == null)
				{
					zoneCultivateInfo27 = this;
					num = 40;
				}
				else
				{
					zoneCultivateInfo27 = this;
					num = 21;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInfo Clone()
		{
			return new ZoneCultivateInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInfo)(this)).Equals((ZoneCultivateInfo)(other as ZoneCultivateInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInfo other)
		{
			int num = ((other != null) ? 42 : 57);
			while (true)
			{
				switch (num)
				{
				case 68:
					num = (object.Equals(((ZoneCultivateInfo)(this)).NightArrangeInfo, ((ZoneCultivateInfo)(other)).NightArrangeInfo) ? 14 : 74);
					break;
				case 56:
					num = ((((ZoneCultivateInfo)(this)).ScoreMatchCurScore == ((ZoneCultivateInfo)(other)).ScoreMatchCurScore) ? 49 : 26);
					break;
				case 66:
					num = (object.Equals(((ZoneCultivateInfo)(this)).BattlePlayerInfo, ((ZoneCultivateInfo)(other)).BattlePlayerInfo) ? 41 : 50);
					break;
				default:
					return (byte)(0) != 0;
				case 72:
					return (byte)(0) != 0;
				case 52:
					num = ((((ZoneCultivateInfo)(this)).Fans != ((ZoneCultivateInfo)(other)).Fans) ? 46 : 43);
					break;
				case 45:
					num = ((((ZoneCultivateInfo)(this)).WatchingIpId == ((ZoneCultivateInfo)(other)).WatchingIpId) ? 35 : 2);
					break;
				case 3:
					num = ((((ZoneCultivateInfo)(this)).GuestIpId != ((ZoneCultivateInfo)(other)).GuestIpId) ? 75 : 60);
					break;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 82:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 59:
					return (byte)(0) != 0;
				case 60:
					num = ((!object.Equals(((ZoneCultivateInfo)(this)).BattleOpponentInfo, ((ZoneCultivateInfo)(other)).BattleOpponentInfo)) ? 62 : 66);
					break;
				case 32:
					num = ((((ZoneCultivateInfo)(this)).NightHealingIpId != ((ZoneCultivateInfo)(other)).NightHealingIpId) ? 1 : 24);
					break;
				case 83:
					num = ((!object.Equals(((ZoneCultivateInfo)(this)).ChessCardUpgradeInfo, ((ZoneCultivateInfo)(other)).ChessCardUpgradeInfo)) ? 20 : 12);
					break;
				case 18:
					return (byte)(0) != 0;
				case 41:
					num = ((!object.Equals(((ZoneCultivateInfo)(this)).DungeonInfo, ((ZoneCultivateInfo)(other)).DungeonInfo)) ? 25 : 48);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 63:
					num = ((((ZoneCultivateInfo)(this)).TeamName == ((ZoneCultivateInfo)(other)).TeamName) ? 69 : 79);
					break;
				case 14:
					num = (((RepeatedField<ZoneCultivateCharacterInfo>)(characterList_)).Equals((RepeatedField<ZoneCultivateCharacterInfo>)(other.characterList_)) ? 73 : 61);
					break;
				case 46:
					return (byte)(0) != 0;
				case 55:
					return (byte)(0) != 0;
				case 26:
					return (byte)(0) != 0;
				case 64:
					return (byte)(0) != 0;
				case 33:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = (((RepeatedField<ZoneCultivateCalendarInfoItem>)(calendarInfoList_)).Equals((RepeatedField<ZoneCultivateCalendarInfoItem>)(other.calendarInfoList_)) ? 21 : 78);
					break;
				case 71:
					num = ((((ZoneCultivateInfo)(this)).ScheduleId == ((ZoneCultivateInfo)(other)).ScheduleId) ? 0 : 54);
					break;
				case 20:
					return (byte)(0) != 0;
				case 30:
					return (byte)(1) != 0;
				case 78:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 22:
					num = ((((ZoneCultivateInfo)(this)).Difficulty != ((ZoneCultivateInfo)(other)).Difficulty) ? 33 : 3);
					break;
				case 58:
					num = ((((ZoneCultivateInfo)(this)).LiveCharacterCountLimit != ((ZoneCultivateInfo)(other)).LiveCharacterCountLimit) ? 72 : 52);
					break;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 38:
					num = ((((ZoneCultivateInfo)(this)).ScriptId == ((ZoneCultivateInfo)(other)).ScriptId) ? 71 : 29);
					break;
				case 76:
					return (byte)(0) != 0;
				case 75:
					return (byte)(0) != 0;
				case 16:
					num = ((((ZoneCultivateInfo)(this)).StartCount != ((ZoneCultivateInfo)(other)).StartCount) ? 64 : 56);
					break;
				case 6:
					return (byte)(0) != 0;
				case 62:
					return (byte)(0) != 0;
				case 81:
					num = ((!object.Equals(((ZoneCultivateInfo)(this)).InquiryInfo, ((ZoneCultivateInfo)(other)).InquiryInfo)) ? 9 : 51);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((ZoneCultivateInfo)(this)).SkipConsumePhysical != ((ZoneCultivateInfo)(other)).SkipConsumePhysical) ? 23 : 80);
					break;
				case 4:
					num = ((((ZoneCultivateInfo)(this)).ScheduleType != ((ZoneCultivateInfo)(other)).ScheduleType) ? 70 : 53);
					break;
				case 80:
					num = ((((ZoneCultivateInfo)(this)).RegionId != ((ZoneCultivateInfo)(other)).RegionId) ? 77 : 63);
					break;
				case 10:
					return (byte)(0) != 0;
				case 24:
					num = ((((ZoneCultivateInfo)(this)).MercenaryFlag != ((ZoneCultivateInfo)(other)).MercenaryFlag) ? 76 : 22);
					break;
				case 31:
					return (byte)(0) != 0;
				case 27:
					num = ((!object.Equals(((ZoneCultivateInfo)(this)).StoryInfo, ((ZoneCultivateInfo)(other)).StoryInfo)) ? 65 : 37);
					break;
				case 36:
					return (byte)(0) != 0;
				case 61:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneCultivateInfo)(this)).ScriptState == ((ZoneCultivateInfo)(other)).ScriptState) ? 16 : 17);
					break;
				case 37:
					num = ((!object.Equals(((ZoneCultivateInfo)(this)).RatingInfo, ((ZoneCultivateInfo)(other)).RatingInfo)) ? 19 : 81);
					break;
				case 73:
					num = (object.Equals(((ZoneCultivateInfo)(this)).MercenaryChange, ((ZoneCultivateInfo)(other)).MercenaryChange) ? 11 : 31);
					break;
				case 47:
					return (byte)(0) != 0;
				case 53:
					num = ((((ZoneCultivateInfo)(this)).PreviewOpponentMask == ((ZoneCultivateInfo)(other)).PreviewOpponentMask) ? 5 : 13);
					break;
				case 70:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 40:
					return (byte)(0) != 0;
				case 29:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 49:
					num = ((((ZoneCultivateInfo)(this)).ScoreMatchPassThreshold != ((ZoneCultivateInfo)(other)).ScoreMatchPassThreshold) ? 28 : 67);
					break;
				case 54:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 79:
					return (byte)(0) != 0;
				case 77:
					return (byte)(0) != 0;
				case 43:
					num = ((((ZoneCultivateInfo)(this)).Points != ((ZoneCultivateInfo)(other)).Points) ? 18 : 4);
					break;
				case 69:
					num = ((((ZoneCultivateInfo)(this)).ScriptType == ((ZoneCultivateInfo)(other)).ScriptType) ? 58 : 6);
					break;
				case 65:
					return (byte)(0) != 0;
				case 42:
					num = ((other == this) ? 30 : 38);
					break;
				case 50:
					return (byte)(0) != 0;
				case 51:
					num = ((!object.Equals(((ZoneCultivateInfo)(this)).HistoryInfo, ((ZoneCultivateInfo)(other)).HistoryInfo)) ? 47 : 83);
					break;
				case 21:
					num = (object.Equals(((ZoneCultivateInfo)(this)).DayArrangeInfo, ((ZoneCultivateInfo)(other)).DayArrangeInfo) ? 68 : 10);
					break;
				case 11:
					num = ((((ZoneCultivateInfo)(this)).ScheduleStage == ((ZoneCultivateInfo)(other)).ScheduleStage) ? 45 : 55);
					break;
				case 48:
					num = (object.Equals(((ZoneCultivateInfo)(this)).ExplosionPointInfo, ((ZoneCultivateInfo)(other)).ExplosionPointInfo) ? 15 : 7);
					break;
				case 39:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((!object.Equals(((ZoneCultivateInfo)(this)).BattleSimpleInfo, ((ZoneCultivateInfo)(other)).BattleSimpleInfo)) ? 36 : 27);
					break;
				case 25:
					return (byte)(0) != 0;
				case 34:
					num = ((((ZoneCultivateInfo)(this)).CurScriptStartCount != ((ZoneCultivateInfo)(other)).CurScriptStartCount) ? 59 : 8);
					break;
				case 74:
					return (byte)(0) != 0;
				case 67:
					num = ((((ZoneCultivateInfo)(this)).HasForceNextStage == ((ZoneCultivateInfo)(other)).HasForceNextStage) ? 34 : 40);
					break;
				case 12:
					num = ((!object.Equals(((ZoneCultivateInfo)(this)).NightBattleInfo, ((ZoneCultivateInfo)(other)).NightBattleInfo)) ? 39 : 44);
					break;
				case 35:
					num = ((((ZoneCultivateInfo)(this)).InvestigateFlag != ((ZoneCultivateInfo)(other)).InvestigateFlag) ? 82 : 32);
					break;
				case 44:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 77;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					if (((ZoneCultivateInfo)(this)).ScoreMatchCurScore != 0)
					{
						num = 53;
						continue;
					}
					goto IL_04ed;
				case 73:
					if (((ZoneCultivateInfo)(this)).Fans != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0bb8;
				case 6:
					if (((ZoneCultivateInfo)(this)).MercenaryFlag != 0)
					{
						num = 51;
						continue;
					}
					goto IL_063d;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInfo)(this)).ScheduleType.GetHashCode()));
					goto IL_082c;
				case 40:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInfo)(this)).MercenaryChange.GetHashCode()));
					goto IL_0bc3;
				case 57:
					if (battlePlayerInfo_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_0499;
				case 51:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInfo)(this)).MercenaryFlag.GetHashCode()));
					goto IL_063d;
				case 58:
					num2 ^= ((ZoneCultivateInfo)(this)).ScheduleId.GetHashCode();
					goto IL_037f;
				case 29:
					if (((ZoneCultivateInfo)(this)).InvestigateFlag != 0)
					{
						num = 35;
						continue;
					}
					goto IL_072d;
				case 59:
					if (((ZoneCultivateInfo)(this)).SkipConsumePhysical != 0)
					{
						num = 63;
						continue;
					}
					goto IL_0289;
				case 72:
					if (((ZoneCultivateInfo)(this)).RegionId != 0)
					{
						num = 32;
						continue;
					}
					goto IL_0942;
				case 3:
					if (explosionPointInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_08a4;
				case 56:
					if (inquiryInfo_ != null)
					{
						num = 62;
						continue;
					}
					goto IL_0722;
				case 69:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 28:
					num2 ^= ((ZoneCultivateInfo)(this)).CurScriptStartCount.GetHashCode();
					goto IL_0346;
				case 50:
					if (((ZoneCultivateInfo)(this)).NightHealingIpId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_04bc;
				case 26:
					num2 ^= ((ZoneCultivateInfo)(this)).Difficulty.GetHashCode();
					goto IL_040f;
				case 36:
					if (((ZoneCultivateInfo)(this)).PreviewOpponentMask != 0)
					{
						num = 54;
						continue;
					}
					goto IL_0551;
				case 76:
					if (((ZoneCultivateInfo)(this)).ScheduleType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_082c;
				case 75:
					num2 ^= ((ZoneCultivateInfo)(this)).DayArrangeInfo.GetHashCode();
					goto IL_0b56;
				case 42:
					if (((ZoneCultivateInfo)(this)).ScheduleStage != 0)
					{
						num = 37;
						continue;
					}
					goto IL_08af;
				case 33:
					num2 ^= ((ZoneCultivateInfo)(this)).WatchingIpId.GetHashCode();
					goto IL_0963;
				case 53:
					num2 ^= ((ZoneCultivateInfo)(this)).ScoreMatchCurScore.GetHashCode();
					goto IL_04ed;
				case 67:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInfo)(this)).StoryInfo.GetHashCode()));
					goto IL_06a4;
				case 10:
					if (dungeonInfo_ != null)
					{
						num = 65;
						continue;
					}
					goto IL_022a;
				case 55:
					num2 ^= ((ZoneCultivateInfo)(this)).Points.GetHashCode();
					goto IL_07d6;
				case 8:
					num2 ^= ((ZoneCultivateInfo)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_08a4;
				case 18:
					num2 ^= ((ZoneCultivateInfo)(this)).NightBattleInfo.GetHashCode();
					goto IL_09da;
				case 46:
					num2 ^= characterList_.GetHashCode();
					if (mercenaryChange_ != null)
					{
						num = 40;
						continue;
					}
					goto IL_0bc3;
				case 12:
					num2 ^= ((ZoneCultivateInfo)(this)).BattleSimpleInfo.GetHashCode();
					goto IL_02bc;
				case 70:
					if (((ZoneCultivateInfo)(this)).WatchingIpId != 0)
					{
						num = 33;
						continue;
					}
					goto IL_0963;
				case 66:
					num2 ^= ((ZoneCultivateInfo)(this)).ScriptState.GetHashCode();
					goto IL_0874;
				case 52:
					num2 ^= ((ZoneCultivateInfo)(this)).LiveCharacterCountLimit.GetHashCode();
					goto IL_01ac;
				case 35:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInfo)(this)).InvestigateFlag.GetHashCode()));
					goto IL_072d;
				case 62:
					num2 ^= ((ZoneCultivateInfo)(this)).InquiryInfo.GetHashCode();
					goto IL_0722;
				case 49:
					num2 ^= ((ZoneCultivateInfo)(this)).StartCount.GetHashCode();
					goto IL_042f;
				case 1:
					num2 ^= ((ZoneCultivateInfo)(this)).TeamName.GetHashCode();
					goto IL_0a2b;
				case 45:
					num2 ^= ((ZoneCultivateInfo)(this)).ScoreMatchPassThreshold.GetHashCode();
					goto IL_0214;
				case 38:
					num2 ^= calendarInfoList_.GetHashCode();
					if (dayArrangeInfo_ != null)
					{
						num = 75;
						continue;
					}
					goto IL_0b56;
				case 22:
					if (battleOpponentInfo_ != null)
					{
						num = 24;
						continue;
					}
					goto IL_02b1;
				case 32:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInfo)(this)).RegionId.GetHashCode()));
					goto IL_0942;
				case 61:
					if (((ZoneCultivateInfo)(this)).StartCount != 0)
					{
						num = 49;
						continue;
					}
					goto IL_042f;
				default:
					num2 = 1;
					if (((ZoneCultivateInfo)(this)).ScriptId != 0)
					{
						num = 74;
						continue;
					}
					goto IL_01e3;
				case 48:
					if (((ZoneCultivateInfo)(this)).Points != 0)
					{
						num = 55;
						continue;
					}
					goto IL_07d6;
				case 47:
					if (battleSimpleInfo_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_02bc;
				case 37:
					num2 ^= ((ZoneCultivateInfo)(this)).ScheduleStage.GetHashCode();
					goto IL_08af;
				case 65:
					num2 ^= ((ZoneCultivateInfo)(this)).DungeonInfo.GetHashCode();
					goto IL_022a;
				case 71:
					if (((ZoneCultivateInfo)(this)).LiveCharacterCountLimit != 0)
					{
						num = 52;
						continue;
					}
					goto IL_01ac;
				case 5:
					if (((ZoneCultivateInfo)(this)).TeamName != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0a2b;
				case 13:
					if (nightArrangeInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_02f7;
				case 64:
					num2 ^= ((ZoneCultivateInfo)(this)).ChessCardUpgradeInfo.GetHashCode();
					goto IL_05b5;
				case 21:
					if (((ZoneCultivateInfo)(this)).GuestIpId != 0)
					{
						num = 17;
						continue;
					}
					goto IL_021f;
				case 31:
					if (ratingInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0374;
				case 44:
					if (((ZoneCultivateInfo)(this)).Difficulty != 0)
					{
						num = 26;
						continue;
					}
					goto IL_040f;
				case 74:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInfo)(this)).ScriptId.GetHashCode()));
					goto IL_01e3;
				case 27:
					num2 ^= ((ZoneCultivateInfo)(this)).HasForceNextStage.GetHashCode();
					goto IL_01d8;
				case 4:
					num2 ^= ((ZoneCultivateInfo)(this)).RatingInfo.GetHashCode();
					goto IL_0374;
				case 54:
					num2 ^= ((ZoneCultivateInfo)(this)).PreviewOpponentMask.GetHashCode();
					goto IL_0551;
				case 19:
					num2 ^= ((ZoneCultivateInfo)(this)).Fans.GetHashCode();
					goto IL_0bb8;
				case 17:
					num2 ^= ((ZoneCultivateInfo)(this)).GuestIpId.GetHashCode();
					goto IL_021f;
				case 68:
					if (((ZoneCultivateInfo)(this)).ScriptState != 0)
					{
						num = 66;
						continue;
					}
					goto IL_0874;
				case 34:
					if (historyInfo_ != null)
					{
						num = 43;
						continue;
					}
					goto IL_07b3;
				case 41:
					if (_unknownFields != null)
					{
						num = 69;
						continue;
					}
					break;
				case 23:
					if (chessCardUpgradeInfo_ != null)
					{
						num = 64;
						continue;
					}
					goto IL_05b5;
				case 11:
					num2 ^= ((ZoneCultivateInfo)(this)).BattlePlayerInfo.GetHashCode();
					goto IL_0499;
				case 25:
					if (((ZoneCultivateInfo)(this)).CurScriptStartCount != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0346;
				case 7:
					if (nightBattleInfo_ != null)
					{
						num = 18;
						continue;
					}
					goto IL_09da;
				case 24:
					num2 ^= ((ZoneCultivateInfo)(this)).BattleOpponentInfo.GetHashCode();
					goto IL_02b1;
				case 16:
					num2 ^= ((ZoneCultivateInfo)(this)).NightHealingIpId.GetHashCode();
					goto IL_04bc;
				case 15:
					num2 ^= ((ZoneCultivateInfo)(this)).ScriptType.GetHashCode();
					goto IL_0455;
				case 0:
					num2 ^= ((ZoneCultivateInfo)(this)).NightArrangeInfo.GetHashCode();
					goto IL_02f7;
				case 14:
					if (((ZoneCultivateInfo)(this)).ScoreMatchPassThreshold != 0)
					{
						num = 45;
						continue;
					}
					goto IL_0214;
				case 63:
					num2 ^= ((ZoneCultivateInfo)(this)).SkipConsumePhysical.GetHashCode();
					goto IL_0289;
				case 43:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateInfo)(this)).HistoryInfo.GetHashCode()));
					goto IL_07b3;
				case 9:
					if (((ZoneCultivateInfo)(this)).ScriptType != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0455;
				case 60:
					if (((ZoneCultivateInfo)(this)).HasForceNextStage != 0)
					{
						num = 27;
						continue;
					}
					goto IL_01d8;
				case 39:
					if (storyInfo_ != null)
					{
						num = 67;
						continue;
					}
					goto IL_06a4;
				case 20:
					{
						if (((ZoneCultivateInfo)(this)).ScheduleId != 0)
						{
							num = 58;
							continue;
						}
						goto IL_037f;
					}
					IL_082c:
					num = 36;
					continue;
					IL_04bc:
					num = 6;
					continue;
					IL_0346:
					num = 38;
					continue;
					IL_0455:
					num = 71;
					continue;
					IL_0722:
					num = 34;
					continue;
					IL_07b3:
					num = 23;
					continue;
					IL_08a4:
					num = 47;
					continue;
					IL_01d8:
					num = 25;
					continue;
					IL_063d:
					num = 44;
					continue;
					IL_0374:
					num = 56;
					continue;
					IL_0942:
					num = 5;
					continue;
					IL_021f:
					num = 22;
					continue;
					IL_05b5:
					num = 7;
					continue;
					IL_02f7:
					num = 46;
					continue;
					IL_0289:
					num = 72;
					continue;
					IL_04ed:
					num = 14;
					continue;
					IL_072d:
					num = 50;
					continue;
					IL_01e3:
					num = 20;
					continue;
					IL_037f:
					num = 59;
					continue;
					IL_02b1:
					num = 57;
					continue;
					IL_0214:
					num = 60;
					continue;
					IL_0a2b:
					num = 9;
					continue;
					IL_042f:
					num = 30;
					continue;
					IL_01ac:
					num = 73;
					continue;
					IL_0874:
					num = 61;
					continue;
					IL_02bc:
					num = 39;
					continue;
					IL_0bb8:
					num = 48;
					continue;
					IL_09da:
					num = 41;
					continue;
					IL_07d6:
					num = 76;
					continue;
					IL_0499:
					num = 10;
					continue;
					IL_022a:
					num = 3;
					continue;
					IL_06a4:
					num = 31;
					continue;
					IL_0963:
					num = 29;
					continue;
					IL_08af:
					num = 70;
					continue;
					IL_0b56:
					num = 13;
					continue;
					IL_0bc3:
					num = 42;
					continue;
					IL_0551:
					num = 68;
					continue;
					IL_040f:
					num = 21;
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
						goto __obf_state_653_default;
			__obf_state_653_71:
				if (((ZoneCultivateInfo)(this)).GuestIpId != 0)
				{
					goto __obf_state_653_30;
				}
				goto IL_0f3c;
			__obf_state_653_57:
				if (((ZoneCultivateInfo)(this)).ScoreMatchCurScore != 0)
				{
					goto __obf_state_653_65;
				}
				goto IL_0e4f;
			__obf_state_653_65:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(144))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).ScoreMatchCurScore));
				goto IL_0e4f;
			__obf_state_653_41:
				if (dungeonInfo_ != null)
				{
					goto __obf_state_653_33;
				}
				goto IL_0211;
			__obf_state_653_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).LiveCharacterCountLimit));
				goto IL_0b87;
			__obf_state_653_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).ChessCardUpgradeInfo));
				goto IL_072b;
			__obf_state_653_55:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(232))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).MercenaryFlag));
				goto IL_0328;
			__obf_state_653_50:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).ScriptState));
				goto IL_0206;
			__obf_state_653_72:
				if (((ZoneCultivateInfo)(this)).InvestigateFlag != 0)
				{
					goto __obf_state_653_13;
				}
				goto IL_0f8c;
			__obf_state_653_58:
				if (((ZoneCultivateInfo)(this)).StartCount != 0)
				{
					goto __obf_state_653_25;
				}
				goto IL_031d;
			__obf_state_653_67:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(200))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).ScheduleStage));
				goto IL_0cf5;
			__obf_state_653_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).ExplosionPointInfo));
				goto IL_07fc;
			__obf_state_653_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)240)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).Difficulty));
				goto IL_0899;
			__obf_state_653_64:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).ScheduleId));
				goto IL_02d5;
			__obf_state_653_43:
				if (((ZoneCultivateInfo)(this)).LiveCharacterCountLimit != 0)
				{
					goto __obf_state_653_11;
				}
				goto IL_0b87;
			__obf_state_653_66:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_653_42:
				if (((ZoneCultivateInfo)(this)).TeamName != 0)
				{
					goto __obf_state_653_9;
				}
				goto IL_0a19;
			__obf_state_653_68:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).HasForceNextStage));
				goto IL_060d;
			__obf_state_653_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).Points));
				goto IL_05e7;
			__obf_state_653_46:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1479648651), (-1479648483)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).CurScriptStartCount));
				goto IL_0a34;
			__obf_state_653_44:
				if (((ZoneCultivateInfo)(this)).RegionId != 0)
				{
					goto __obf_state_653_31;
				}
				goto IL_07d6;
			__obf_state_653_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).HistoryInfo));
				goto IL_0f97;
			__obf_state_653_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).DungeonInfo));
				goto IL_0211;
			__obf_state_653_52:
				if (nightArrangeInfo_ != null)
				{
					goto __obf_state_653_8;
				}
				goto IL_0312;
			__obf_state_653_74:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).BattleOpponentInfo));
				goto IL_0b6c;
			__obf_state_653_51:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).BattleSimpleInfo));
				goto IL_0741;
			__obf_state_653_56:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).RatingInfo));
				goto IL_0fad;
			__obf_state_653_38:
				if (((ZoneCultivateInfo)(this)).Points != 0)
				{
					goto __obf_state_653_24;
				}
				goto IL_05e7;
			__obf_state_653_69:
				if (ratingInfo_ != null)
				{
					goto __obf_state_653_56;
				}
				goto IL_0fad;
			__obf_state_653_63:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).PreviewOpponentMask));
				goto IL_01fb;
			__obf_state_653_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).BattlePlayerInfo));
				goto IL_092a;
			__obf_state_653_75:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-110743789), (-110743613)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).WatchingIpId));
				goto IL_0258;
			__obf_state_653_77:
				if (battleOpponentInfo_ != null)
				{
					goto __obf_state_653_74;
				}
				goto IL_0b6c;
			__obf_state_653_17:
				if (chessCardUpgradeInfo_ != null)
				{
					goto __obf_state_653_3;
				}
				goto IL_072b;
			__obf_state_653_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1155293315), (-1155293091)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).NightHealingIpId));
				goto IL_07f1;
			__obf_state_653_70:
				if (((ZoneCultivateInfo)(this)).SkipConsumePhysical != 0)
				{
					goto __obf_state_653_53;
				}
				goto IL_0a3f;
			__obf_state_653_0:
				if (((ZoneCultivateInfo)(this)).HasForceNextStage != 0)
				{
					goto __obf_state_653_68;
				}
				goto IL_060d;
			__obf_state_653_54:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).ScriptType));
				goto IL_0736;
			__obf_state_653_53:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).SkipConsumePhysical));
				goto IL_0a3f;
			__obf_state_653_45:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).MercenaryChange));
				goto IL_0988;
			__obf_state_653_39:
				if (((ZoneCultivateInfo)(this)).Fans != 0)
				{
					goto __obf_state_653_36;
				}
				goto IL_0e44;
			__obf_state_653_default:
				if (((ZoneCultivateInfo)(this)).ScriptId != 0)
				{
					goto __obf_state_653_76;
				}
				goto IL_099e;
			__obf_state_653_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).RegionId));
				goto IL_07d6;
			__obf_state_653_76:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).ScriptId));
				goto IL_099e;
			__obf_state_653_35:
				if (_unknownFields != null)
				{
					goto __obf_state_653_66;
				}
				return;
			__obf_state_653_12:
				if (historyInfo_ != null)
				{
					goto __obf_state_653_27;
				}
				goto IL_0f97;
			__obf_state_653_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).DayArrangeInfo));
				goto IL_042b;
			__obf_state_653_61:
				((RepeatedField<ZoneCultivateCalendarInfoItem>)(calendarInfoList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCalendarInfoItem>)(_repeated_calendarInfoList_codec));
				if (dayArrangeInfo_ != null)
				{
					goto __obf_state_653_32;
				}
				goto IL_042b;
			__obf_state_653_5:
				if (((ZoneCultivateInfo)(this)).Difficulty != 0)
				{
					goto __obf_state_653_26;
				}
				goto IL_0899;
			__obf_state_653_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).ScoreMatchPassThreshold));
				goto IL_0d16;
			__obf_state_653_14:
				if (battlePlayerInfo_ != null)
				{
					goto __obf_state_653_15;
				}
				goto IL_092a;
			__obf_state_653_49:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).ScheduleType));
				goto IL_01f0;
			__obf_state_653_10:
				if (nightBattleInfo_ != null)
				{
					goto __obf_state_653_16;
				}
				goto IL_0878;
			__obf_state_653_29:
				if (((ZoneCultivateInfo)(this)).NightHealingIpId != 0)
				{
					goto __obf_state_653_34;
				}
				goto IL_07f1;
			__obf_state_653_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(248))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).GuestIpId));
				goto IL_0f3c;
			__obf_state_653_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1094467435), (-1094467299)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).StartCount));
				goto IL_031d;
			__obf_state_653_28:
				if (((ZoneCultivateInfo)(this)).ScheduleType != 0)
				{
					goto __obf_state_653_49;
				}
				goto IL_01f0;
			__obf_state_653_59:
				if (((ZoneCultivateInfo)(this)).PreviewOpponentMask != 0)
				{
					goto __obf_state_653_63;
				}
				goto IL_01fb;
			__obf_state_653_18:
				if (((ZoneCultivateInfo)(this)).ScriptType != 0)
				{
					goto __obf_state_653_54;
				}
				goto IL_0736;
			__obf_state_653_1:
				((RepeatedField<ZoneCultivateCharacterInfo>)(characterList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterInfo>)(_repeated_characterList_codec));
				if (mercenaryChange_ != null)
				{
					goto __obf_state_653_45;
				}
				goto IL_0988;
			__obf_state_653_60:
				if (((ZoneCultivateInfo)(this)).ScheduleId != 0)
				{
					goto __obf_state_653_64;
				}
				goto IL_02d5;
			__obf_state_653_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).StoryInfo));
				goto IL_0d00;
			__obf_state_653_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).NightArrangeInfo));
				goto IL_0312;
			__obf_state_653_6:
				if (((ZoneCultivateInfo)(this)).WatchingIpId != 0)
				{
					goto __obf_state_653_75;
				}
				goto IL_0258;
			__obf_state_653_47:
				if (((ZoneCultivateInfo)(this)).CurScriptStartCount != 0)
				{
					goto __obf_state_653_46;
				}
				goto IL_0a34;
			__obf_state_653_2:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_653_7;
				}
				goto IL_07fc;
			__obf_state_653_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).NightBattleInfo));
				goto IL_0878;
			__obf_state_653_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateInfo)(this)).InquiryInfo));
				goto IL_0968;
			__obf_state_653_73:
				if (((ZoneCultivateInfo)(this)).ScoreMatchPassThreshold != 0)
				{
					goto __obf_state_653_48;
				}
				goto IL_0d16;
			__obf_state_653_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(216))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).InvestigateFlag));
				goto IL_0f8c;
			__obf_state_653_4:
				if (storyInfo_ != null)
				{
					goto __obf_state_653_22;
				}
				goto IL_0d00;
			__obf_state_653_40:
				if (((ZoneCultivateInfo)(this)).ScriptState != 0)
				{
					goto __obf_state_653_50;
				}
				goto IL_0206;
			__obf_state_653_36:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).Fans));
				goto IL_0e44;
			__obf_state_653_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateInfo)(this)).TeamName));
				goto IL_0a19;
			__obf_state_653_62:
				if (((ZoneCultivateInfo)(this)).ScheduleStage != 0)
				{
					goto __obf_state_653_67;
				}
				goto IL_0cf5;
			__obf_state_653_23:
				if (battleSimpleInfo_ != null)
				{
					goto __obf_state_653_51;
				}
				goto IL_0741;
			__obf_state_653_19:
				if (((ZoneCultivateInfo)(this)).MercenaryFlag != 0)
				{
					goto __obf_state_653_55;
				}
				goto IL_0328;
			__obf_state_653_20:
				{
					if (inquiryInfo_ != null)
					{
						goto __obf_state_653_21;
					}
					goto IL_0968;
				}
			IL_060d:
				goto __obf_state_653_47;
			IL_0a19:
				goto __obf_state_653_18;
			IL_0968:
				goto __obf_state_653_12;
			IL_02d5:
				goto __obf_state_653_70;
			IL_0d00:
				goto __obf_state_653_69;
			IL_0899:
				goto __obf_state_653_71;
			IL_07fc:
				goto __obf_state_653_23;
			IL_0cf5:
				goto __obf_state_653_6;
			IL_0f3c:
				goto __obf_state_653_77;
			IL_0878:
				goto __obf_state_653_35;
			IL_01f0:
				goto __obf_state_653_59;
			IL_031d:
				goto __obf_state_653_57;
			IL_0d16:
				goto __obf_state_653_0;
			IL_0e4f:
				goto __obf_state_653_73;
			IL_042b:
				goto __obf_state_653_52;
			IL_0f8c:
				goto __obf_state_653_29;
			IL_0206:
				goto __obf_state_653_58;
			IL_099e:
				goto __obf_state_653_60;
			IL_0e44:
				goto __obf_state_653_38;
			IL_0988:
				goto __obf_state_653_62;
			IL_0736:
				goto __obf_state_653_43;
			IL_0328:
				goto __obf_state_653_5;
			IL_0a3f:
				goto __obf_state_653_44;
			IL_07f1:
				goto __obf_state_653_19;
			IL_072b:
				goto __obf_state_653_10;
			IL_0258:
				goto __obf_state_653_72;
			IL_092a:
				goto __obf_state_653_41;
			IL_01fb:
				goto __obf_state_653_40;
			IL_0b87:
				goto __obf_state_653_39;
			IL_0fad:
				goto __obf_state_653_20;
			IL_0741:
				goto __obf_state_653_4;
			IL_0b6c:
				goto __obf_state_653_14;
			IL_0312:
				goto __obf_state_653_1;
			IL_0f97:
				goto __obf_state_653_17;
			IL_0211:
				goto __obf_state_653_2;
			IL_07d6:
				goto __obf_state_653_42;
			IL_0a34:
				goto __obf_state_653_61;
			IL_05e7:
				goto __obf_state_653_28;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 71;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					if (((ZoneCultivateInfo)(this)).WatchingIpId != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0799;
				case 29:
					if (((ZoneCultivateInfo)(this)).InvestigateFlag != 0)
					{
						num = 55;
						continue;
					}
					goto IL_0de5;
				case 60:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).HistoryInfo))));
					goto IL_0707;
				case 26:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).BattleSimpleInfo));
					goto IL_03bd;
				case 74:
					if (((ZoneCultivateInfo)(this)).ScheduleType != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0732;
				case 13:
					if (((ZoneCultivateInfo)(this)).SkipConsumePhysical != 0)
					{
						num = 67;
						continue;
					}
					goto IL_0e10;
				case 0:
					if (((ZoneCultivateInfo)(this)).ScheduleId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0a70;
				case 22:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivateCharacterInfo>)(characterList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterInfo>)(_repeated_characterList_codec))));
					if (mercenaryChange_ != null)
					{
						num = 42;
						continue;
					}
					goto IL_03e0;
				case 66:
					if (nightBattleInfo_ != null)
					{
						num = 20;
						continue;
					}
					goto IL_0a7b;
				case 76:
					if (battleOpponentInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0b05;
				case 59:
					if (((ZoneCultivateInfo)(this)).LiveCharacterCountLimit != 0)
					{
						num = 35;
						continue;
					}
					goto IL_0932;
				case 11:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).BattlePlayerInfo));
					goto IL_0a03;
				case 49:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).DayArrangeInfo));
					goto IL_0e1b;
				case 16:
					if (historyInfo_ != null)
					{
						num = 60;
						continue;
					}
					goto IL_0707;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).Points));
					goto IL_078e;
				case 63:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).ScheduleStage))));
					goto IL_0c05;
				case 73:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 68:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).TeamName))))));
					goto IL_06b7;
				case 5:
					if (battleSimpleInfo_ != null)
					{
						num = 26;
						continue;
					}
					goto IL_03bd;
				case 20:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).NightBattleInfo))));
					goto IL_0a7b;
				case 6:
					if (((ZoneCultivateInfo)(this)).GuestIpId != 0)
					{
						num = 34;
						continue;
					}
					goto IL_0911;
				case 67:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).SkipConsumePhysical))));
					goto IL_0e10;
				case 56:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).ScoreMatchPassThreshold))));
					goto IL_0c6b;
				case 65:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).DungeonInfo));
					goto IL_0c76;
				case 47:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).StoryInfo));
					goto IL_0458;
				case 51:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).NightArrangeInfo));
					goto IL_059a;
				case 62:
					if (((ZoneCultivateInfo)(this)).Difficulty != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0bc3;
				case 53:
					if (battlePlayerInfo_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_0a03;
				case 32:
					if (explosionPointInfo_ != null)
					{
						num = 52;
						continue;
					}
					goto IL_0e05;
				case 24:
					if (((ZoneCultivateInfo)(this)).MercenaryFlag != 0)
					{
						num = 40;
						continue;
					}
					goto IL_056d;
				case 34:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).GuestIpId));
					goto IL_0911;
				case 48:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).RegionId));
					goto IL_0a0e;
				case 46:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).ScoreMatchCurScore))))));
					goto IL_05e9;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).PreviewOpponentMask));
					goto IL_091c;
				case 57:
					if (((ZoneCultivateInfo)(this)).ScriptState != 0)
					{
						num = 58;
						continue;
					}
					goto IL_073d;
				case 23:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).WatchingIpId))))));
					goto IL_0799;
				case 3:
					if (dungeonInfo_ != null)
					{
						num = 65;
						continue;
					}
					goto IL_0c76;
				case 43:
					if (nightArrangeInfo_ != null)
					{
						num = 51;
						continue;
					}
					goto IL_059a;
				case 7:
					if (inquiryInfo_ != null)
					{
						num = 41;
						continue;
					}
					goto IL_0437;
				case 27:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).ScheduleType));
					goto IL_0732;
				case 38:
					if (((ZoneCultivateInfo)(this)).ScriptType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0562;
				case 41:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).InquiryInfo));
					goto IL_0437;
				case 42:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).MercenaryChange));
					goto IL_03e0;
				case 58:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).ScriptState))));
					goto IL_073d;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).ScriptType));
					goto IL_0562;
				case 4:
					if (((ZoneCultivateInfo)(this)).Fans != 0)
					{
						num = 18;
						continue;
					}
					goto IL_061d;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).ScheduleId));
					goto IL_0a70;
				case 69:
					if (storyInfo_ != null)
					{
						num = 47;
						continue;
					}
					goto IL_0458;
				case 70:
					if (((ZoneCultivateInfo)(this)).RegionId != 0)
					{
						num = 48;
						continue;
					}
					goto IL_0a0e;
				case 61:
					if (((ZoneCultivateInfo)(this)).ScoreMatchPassThreshold != 0)
					{
						num = 56;
						continue;
					}
					goto IL_0c6b;
				case 44:
					if (_unknownFields != null)
					{
						num = 73;
						continue;
					}
					break;
				case 72:
					if (((ZoneCultivateInfo)(this)).ScoreMatchCurScore != 0)
					{
						num = 46;
						continue;
					}
					goto IL_05e9;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateInfo)(this)).ScriptId != 0)
					{
						num = 21;
						continue;
					}
					goto IL_053c;
				case 19:
					num2 += ((RepeatedField<ZoneCultivateCalendarInfoItem>)(calendarInfoList_)).CalculateSize((FieldCodec<ZoneCultivateCalendarInfoItem>)(_repeated_calendarInfoList_codec));
					if (dayArrangeInfo_ != null)
					{
						num = 49;
						continue;
					}
					goto IL_0e1b;
				case 15:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).HasForceNextStage));
					goto IL_0697;
				case 39:
					if (chessCardUpgradeInfo_ != null)
					{
						num = 30;
						continue;
					}
					goto IL_0875;
				case 77:
					if (((ZoneCultivateInfo)(this)).Points != 0)
					{
						num = 8;
						continue;
					}
					goto IL_078e;
				case 28:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).Difficulty))));
					goto IL_0bc3;
				case 64:
					if (((ZoneCultivateInfo)(this)).CurScriptStartCount != 0)
					{
						num = 45;
						continue;
					}
					goto IL_0d33;
				case 52:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).ExplosionPointInfo))));
					goto IL_0e05;
				case 17:
					if (((ZoneCultivateInfo)(this)).PreviewOpponentMask != 0)
					{
						num = 14;
						continue;
					}
					goto IL_091c;
				case 25:
					if (((ZoneCultivateInfo)(this)).ScheduleStage != 0)
					{
						num = 63;
						continue;
					}
					goto IL_0c05;
				case 54:
					if (((ZoneCultivateInfo)(this)).StartCount != 0)
					{
						num = 50;
						continue;
					}
					goto IL_0e26;
				case 45:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).CurScriptStartCount))));
					goto IL_0d33;
				case 33:
					if (((ZoneCultivateInfo)(this)).TeamName != 0)
					{
						num = 68;
						continue;
					}
					goto IL_06b7;
				case 35:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).LiveCharacterCountLimit));
					goto IL_0932;
				case 75:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).NightHealingIpId))));
					goto IL_0968;
				case 36:
					if (ratingInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_08c4;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).BattleOpponentInfo))))));
					goto IL_0b05;
				case 30:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).ChessCardUpgradeInfo))));
					goto IL_0875;
				case 50:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).StartCount))));
					goto IL_0e26;
				case 40:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).MercenaryFlag));
					goto IL_056d;
				case 55:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).InvestigateFlag))));
					goto IL_0de5;
				case 2:
					if (((ZoneCultivateInfo)(this)).HasForceNextStage != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0697;
				case 10:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateInfo)(this)).RatingInfo));
					goto IL_08c4;
				case 21:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).ScriptId));
					goto IL_053c;
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateInfo)(this)).Fans));
					goto IL_061d;
				case 31:
					{
						if (((ZoneCultivateInfo)(this)).NightHealingIpId != 0)
						{
							num = 75;
							continue;
						}
						goto IL_0968;
					}
					IL_078e:
					num = 74;
					continue;
					IL_08c4:
					num = 7;
					continue;
					IL_0968:
					num = 24;
					continue;
					IL_0e26:
					num = 72;
					continue;
					IL_0e1b:
					num = 43;
					continue;
					IL_0a03:
					num = 3;
					continue;
					IL_0d33:
					num = 19;
					continue;
					IL_03bd:
					num = 69;
					continue;
					IL_0875:
					num = 66;
					continue;
					IL_0697:
					num = 64;
					continue;
					IL_0932:
					num = 4;
					continue;
					IL_053c:
					num = 0;
					continue;
					IL_0b05:
					num = 53;
					continue;
					IL_0707:
					num = 39;
					continue;
					IL_0a7b:
					num = 44;
					continue;
					IL_061d:
					num = 77;
					continue;
					IL_0562:
					num = 59;
					continue;
					IL_03e0:
					num = 25;
					continue;
					IL_0437:
					num = 16;
					continue;
					IL_0799:
					num = 29;
					continue;
					IL_0a70:
					num = 13;
					continue;
					IL_073d:
					num = 54;
					continue;
					IL_091c:
					num = 57;
					continue;
					IL_05e9:
					num = 61;
					continue;
					IL_0a0e:
					num = 33;
					continue;
					IL_056d:
					num = 62;
					continue;
					IL_0de5:
					num = 31;
					continue;
					IL_0e05:
					num = 5;
					continue;
					IL_0e10:
					num = 70;
					continue;
					IL_0bc3:
					num = 6;
					continue;
					IL_059a:
					num = 22;
					continue;
					IL_0458:
					num = 36;
					continue;
					IL_0c76:
					num = 32;
					continue;
					IL_0c6b:
					num = 2;
					continue;
					IL_0911:
					num = 76;
					continue;
					IL_0732:
					num = 17;
					continue;
					IL_06b7:
					num = 38;
					continue;
					IL_0c05:
					num = 37;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_654_default;
			__obf_state_654_30:
				if (historyInfo_ == null)
				{
					goto __obf_state_654_34;
				}
				goto IL_0a96;
			__obf_state_654_28:
				((ZoneCultivateInfo)(this)).StoryInfo = (ZoneCultivateStoryInfoMsg)(new ZoneCultivateStoryInfoMsg());
				goto IL_061c;
			__obf_state_654_64:
				if (other.battleOpponentInfo_ != null)
				{
					goto __obf_state_654_99;
				}
				goto IL_0f20;
			__obf_state_654_35:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_654_78;
				}
				goto IL_0c97;
			__obf_state_654_89:
				if (other.storyInfo_ != null)
				{
					goto __obf_state_654_67;
				}
				goto IL_09c5;
			__obf_state_654_29:
				if (other.battleSimpleInfo_ != null)
				{
					goto __obf_state_654_20;
				}
				goto IL_0978;
			__obf_state_654_91:
				if (((ZoneCultivateInfo)(other)).GuestIpId != 0)
				{
					goto __obf_state_654_24;
				}
				goto IL_094c;
			__obf_state_654_68:
				((ZoneCultivateInfo)(this)).MercenaryChange = (ZoneCultivateMercenaryInfo)(new ZoneCultivateMercenaryInfo());
				goto IL_09d0;
			__obf_state_654_50:
				((ZoneCultivateInfo)(this)).BattleSimpleInfo = (ZoneCultivateBattleSimpleInfo)(new ZoneCultivateBattleSimpleInfo());
				goto IL_0ea5;
			__obf_state_654_53:
				((ZoneCultivateDungeonInfo)(((ZoneCultivateInfo)(this)).DungeonInfo)).MergeFrom((ZoneCultivateDungeonInfo)(((ZoneCultivateInfo)(other)).DungeonInfo));
				goto IL_0355;
			__obf_state_654_32:
				if (((ZoneCultivateInfo)(other)).ScoreMatchCurScore != 0)
				{
					goto __obf_state_654_27;
				}
				goto IL_01ca;
			__obf_state_654_98:
				((RepeatedField<ZoneCultivateCalendarInfoItem>)(calendarInfoList_)).Add((IEnumerable<ZoneCultivateCalendarInfoItem>)(other.calendarInfoList_));
				if (other.dayArrangeInfo_ != null)
				{
					goto __obf_state_654_42;
				}
				goto IL_0c62;
			__obf_state_654_3:
				if (mercenaryChange_ == null)
				{
					goto __obf_state_654_68;
				}
				goto IL_09d0;
			__obf_state_654_25:
				((ZoneCultivateNightBattleInfo)(((ZoneCultivateInfo)(this)).NightBattleInfo)).MergeFrom((ZoneCultivateNightBattleInfo)(((ZoneCultivateInfo)(other)).NightBattleInfo));
				goto IL_0d82;
			__obf_state_654_38:
				((ZoneCultivateInfo)(this)).ScriptId = (((ZoneCultivateInfo)(other)).ScriptId);
				goto IL_02c1;
			__obf_state_654_26:
				((ZoneCultivateStoryInfoMsg)(((ZoneCultivateInfo)(this)).StoryInfo)).MergeFrom((ZoneCultivateStoryInfoMsg)(((ZoneCultivateInfo)(other)).StoryInfo));
				goto IL_09c5;
			__obf_state_654_88:
				((ZoneCultivateNightArrangeInfo)(((ZoneCultivateInfo)(this)).NightArrangeInfo)).MergeFrom((ZoneCultivateNightArrangeInfo)(((ZoneCultivateInfo)(other)).NightArrangeInfo));
				goto IL_0c57;
			__obf_state_654_80:
				if (((ZoneCultivateInfo)(other)).Difficulty != 0)
				{
					goto __obf_state_654_100;
				}
				goto IL_0c11;
			__obf_state_654_46:
				if (((ZoneCultivateInfo)(other)).ScriptType != 0)
				{
					goto __obf_state_654_2;
				}
				goto IL_0941;
			__obf_state_654_21:
				((ZoneCultivateInfo)(this)).RegionId = (((ZoneCultivateInfo)(other)).RegionId);
				goto IL_0b3d;
			__obf_state_654_34:
				((ZoneCultivateInfo)(this)).HistoryInfo = (ZoneCultivateHistoryInfo)(new ZoneCultivateHistoryInfo());
				goto IL_0a96;
			__obf_state_654_40:
				((ZoneCultivateInquiryInfo)(((ZoneCultivateInfo)(this)).InquiryInfo)).MergeFrom((ZoneCultivateInquiryInfo)(((ZoneCultivateInfo)(other)).InquiryInfo));
				goto IL_0cb2;
			__obf_state_654_24:
				((ZoneCultivateInfo)(this)).GuestIpId = (((ZoneCultivateInfo)(other)).GuestIpId);
				goto IL_094c;
			__obf_state_654_96:
				if (((ZoneCultivateInfo)(other)).NightHealingIpId != 0)
				{
					goto __obf_state_654_54;
				}
				goto IL_051d;
			__obf_state_654_71:
				((ZoneCultivateBattleSimpleInfo)(((ZoneCultivateInfo)(this)).BattleSimpleInfo)).MergeFrom((ZoneCultivateBattleSimpleInfo)(((ZoneCultivateInfo)(other)).BattleSimpleInfo));
				goto IL_0978;
			__obf_state_654_27:
				((ZoneCultivateInfo)(this)).ScoreMatchCurScore = (((ZoneCultivateInfo)(other)).ScoreMatchCurScore);
				goto IL_01ca;
			__obf_state_654_74:
				((CellBoxTeamInfo)(((ZoneCultivateInfo)(this)).BattleOpponentInfo)).MergeFrom((CellBoxTeamInfo)(((ZoneCultivateInfo)(other)).BattleOpponentInfo));
				goto IL_0f20;
			__obf_state_654_9:
				((ZoneCultivateInfo)(this)).ScriptState = (((ZoneCultivateInfo)(other)).ScriptState);
				goto IL_0611;
			__obf_state_654_79:
				if (other.ratingInfo_ != null)
				{
					goto __obf_state_654_17;
				}
				goto IL_07f5;
			__obf_state_654_93:
				if (inquiryInfo_ == null)
				{
					goto __obf_state_654_56;
				}
				goto IL_05b1;
			__obf_state_654_23:
				((ZoneCultivateChessCardUpgradeInfo)(((ZoneCultivateInfo)(this)).ChessCardUpgradeInfo)).MergeFrom((ZoneCultivateChessCardUpgradeInfo)(((ZoneCultivateInfo)(other)).ChessCardUpgradeInfo));
				goto IL_058e;
			__obf_state_654_22:
				((ZoneCultivateInfo)(this)).WatchingIpId = (((ZoneCultivateInfo)(other)).WatchingIpId);
				goto IL_0277;
			__obf_state_654_57:
				((ZoneCultivateInfo)(this)).InvestigateFlag = (((ZoneCultivateInfo)(other)).InvestigateFlag);
				goto IL_0599;
			__obf_state_654_15:
				((ZoneCultivateInfo)(this)).Points = (((ZoneCultivateInfo)(other)).Points);
				goto IL_075f;
			__obf_state_654_67:
				if (storyInfo_ == null)
				{
					goto __obf_state_654_28;
				}
				goto IL_061c;
			__obf_state_654_102:
				if (other.battlePlayerInfo_ != null)
				{
					goto __obf_state_654_12;
				}
				goto IL_0a75;
			__obf_state_654_6:
				if (((ZoneCultivateInfo)(other)).CurScriptStartCount != 0)
				{
					goto __obf_state_654_59;
				}
				goto IL_0ad7;
			__obf_state_654_8:
				if (((ZoneCultivateInfo)(other)).ScoreMatchPassThreshold != 0)
				{
					goto __obf_state_654_73;
				}
				goto IL_06a1;
			__obf_state_654_13:
				((ZoneCultivateInfo)(this)).DungeonInfo = (ZoneCultivateDungeonInfo)(new ZoneCultivateDungeonInfo());
				goto IL_02cc;
			__obf_state_654_104:
				((ZoneCultivateInfo)(this)).HasForceNextStage = (((ZoneCultivateInfo)(other)).HasForceNextStage);
				goto IL_0acc;
			__obf_state_654_20:
				if (battleSimpleInfo_ == null)
				{
					goto __obf_state_654_50;
				}
				goto IL_0ea5;
			__obf_state_654_51:
				((RepeatedField<ZoneCultivateCharacterInfo>)(characterList_)).Add((IEnumerable<ZoneCultivateCharacterInfo>)(other.characterList_));
				if (other.mercenaryChange_ != null)
				{
					goto __obf_state_654_3;
				}
				goto IL_0888;
			__obf_state_654_101:
				if (((ZoneCultivateInfo)(other)).ScheduleStage != 0)
				{
					goto __obf_state_654_92;
				}
				goto IL_01ea;
			__obf_state_654_87:
				if (other.historyInfo_ != null)
				{
					goto __obf_state_654_30;
				}
				goto IL_026c;
			__obf_state_654_73:
				((ZoneCultivateInfo)(this)).ScoreMatchPassThreshold = (((ZoneCultivateInfo)(other)).ScoreMatchPassThreshold);
				goto IL_06a1;
			__obf_state_654_10:
				((ZoneCultivateHistoryInfo)(((ZoneCultivateInfo)(this)).HistoryInfo)).MergeFrom((ZoneCultivateHistoryInfo)(((ZoneCultivateInfo)(other)).HistoryInfo));
				goto IL_026c;
			__obf_state_654_99:
				if (battleOpponentInfo_ == null)
				{
					goto __obf_state_654_90;
				}
				goto IL_0b32;
			__obf_state_654_4:
				((CellBoxTeamInfo)(((ZoneCultivateInfo)(this)).BattlePlayerInfo)).MergeFrom((CellBoxTeamInfo)(((ZoneCultivateInfo)(other)).BattlePlayerInfo));
				goto IL_0a75;
			__obf_state_654_58:
				if (nightArrangeInfo_ == null)
				{
					goto __obf_state_654_49;
				}
				goto IL_0cd2;
			__obf_state_654_48:
				((ZoneCultivateInfo)(this)).NightBattleInfo = (ZoneCultivateNightBattleInfo)(new ZoneCultivateNightBattleInfo());
				goto IL_0507;
			__obf_state_654_78:
				((ZoneCultivateInfo)(this)).ExplosionPointInfo = (ZoneCultivateExplosionPointInfo)(new ZoneCultivateExplosionPointInfo());
				goto IL_0c97;
			__obf_state_654_62:
				if (((ZoneCultivateInfo)(other)).ScheduleId != 0)
				{
					goto __obf_state_654_47;
				}
				goto IL_07c5;
			__obf_state_654_63:
				if (other.dungeonInfo_ != null)
				{
					goto __obf_state_654_31;
				}
				goto IL_0355;
			__obf_state_654_56:
				((ZoneCultivateInfo)(this)).InquiryInfo = (ZoneCultivateInquiryInfo)(new ZoneCultivateInquiryInfo());
				goto IL_05b1;
			__obf_state_654_16:
				if (other.nightArrangeInfo_ != null)
				{
					goto __obf_state_654_58;
				}
				goto IL_0c57;
			__obf_state_654_0:
				((ZoneCultivateExplosionPointInfo)(((ZoneCultivateInfo)(this)).ExplosionPointInfo)).MergeFrom((ZoneCultivateExplosionPointInfo)(((ZoneCultivateInfo)(other)).ExplosionPointInfo));
				goto IL_0998;
			__obf_state_654_11:
				((ZoneCultivateDayArrangeInfo)(((ZoneCultivateInfo)(this)).DayArrangeInfo)).MergeFrom((ZoneCultivateDayArrangeInfo)(((ZoneCultivateInfo)(other)).DayArrangeInfo));
				goto IL_0c62;
			__obf_state_654_83:
				if (((ZoneCultivateInfo)(other)).InvestigateFlag != 0)
				{
					goto __obf_state_654_57;
				}
				goto IL_0599;
			__obf_state_654_72:
				if (other.inquiryInfo_ != null)
				{
					goto __obf_state_654_93;
				}
				goto IL_0cb2;
			__obf_state_654_65:
				if (((ZoneCultivateInfo)(other)).Fans != 0)
				{
					goto __obf_state_654_44;
				}
				goto IL_0962;
			__obf_state_654_19:
				if (((ZoneCultivateInfo)(other)).StartCount != 0)
				{
					goto __obf_state_654_55;
				}
				goto IL_0632;
			__obf_state_654_44:
				((ZoneCultivateInfo)(this)).Fans = (((ZoneCultivateInfo)(other)).Fans);
				goto IL_0962;
			__obf_state_654_92:
				((ZoneCultivateInfo)(this)).ScheduleStage = (((ZoneCultivateInfo)(other)).ScheduleStage);
				goto IL_01ea;
			__obf_state_654_86:
				if (nightBattleInfo_ == null)
				{
					goto __obf_state_654_48;
				}
				goto IL_0507;
			__obf_state_654_81:
				((ZoneCultivateInfo)(this)).ScheduleType = (((ZoneCultivateInfo)(other)).ScheduleType);
				goto IL_0e1d;
			__obf_state_654_31:
				if (dungeonInfo_ == null)
				{
					goto __obf_state_654_13;
				}
				goto IL_02cc;
			__obf_state_654_52:
				((ZoneCultivateInfo)(this)).ChessCardUpgradeInfo = (ZoneCultivateChessCardUpgradeInfo)(new ZoneCultivateChessCardUpgradeInfo());
				goto IL_07ba;
			__obf_state_654_18:
				((PlayerCultivateScriptRatingMsg)(((ZoneCultivateInfo)(this)).RatingInfo)).MergeFrom((PlayerCultivateScriptRatingMsg)(((ZoneCultivateInfo)(other)).RatingInfo));
				goto IL_07f5;
			__obf_state_654_1:
				((ZoneCultivateInfo)(this)).TeamName = (((ZoneCultivateInfo)(other)).TeamName);
				goto IL_0e28;
			__obf_state_654_47:
				((ZoneCultivateInfo)(this)).ScheduleId = (((ZoneCultivateInfo)(other)).ScheduleId);
				goto IL_07c5;
			__obf_state_654_94:
				((ZoneCultivateInfo)(this)).SkipConsumePhysical = (((ZoneCultivateInfo)(other)).SkipConsumePhysical);
				goto IL_0671;
			__obf_state_654_14:
				((ZoneCultivateInfo)(this)).LiveCharacterCountLimit = (((ZoneCultivateInfo)(other)).LiveCharacterCountLimit);
				goto IL_072f;
			__obf_state_654_55:
				((ZoneCultivateInfo)(this)).StartCount = (((ZoneCultivateInfo)(other)).StartCount);
				goto IL_0632;
			__obf_state_654_84:
				if (((ZoneCultivateInfo)(other)).ScheduleType != 0)
				{
					goto __obf_state_654_81;
				}
				goto IL_0e1d;
			__obf_state_654_54:
				((ZoneCultivateInfo)(this)).NightHealingIpId = (((ZoneCultivateInfo)(other)).NightHealingIpId);
				goto IL_051d;
			__obf_state_654_97:
				((ZoneCultivateInfo)(this)).BattlePlayerInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_0f40;
			__obf_state_654_43:
				((ZoneCultivateInfo)(this)).DayArrangeInfo = (ZoneCultivateDayArrangeInfo)(new ZoneCultivateDayArrangeInfo());
				goto IL_08a9;
			__obf_state_654_42:
				if (dayArrangeInfo_ == null)
				{
					goto __obf_state_654_43;
				}
				goto IL_08a9;
			__obf_state_654_103:
				if (((ZoneCultivateInfo)(other)).HasForceNextStage != 0)
				{
					goto __obf_state_654_104;
				}
				goto IL_0acc;
			__obf_state_654_90:
				((ZoneCultivateInfo)(this)).BattleOpponentInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_0b32;
			__obf_state_654_7:
				if (((ZoneCultivateInfo)(other)).RegionId != 0)
				{
					goto __obf_state_654_21;
				}
				goto IL_0b3d;
			__obf_state_654_49:
				((ZoneCultivateInfo)(this)).NightArrangeInfo = (ZoneCultivateNightArrangeInfo)(new ZoneCultivateNightArrangeInfo());
				goto IL_0cd2;
			__obf_state_654_default:
				if (((ZoneCultivateInfo)(other)).ScriptId != 0)
				{
					goto __obf_state_654_38;
				}
				goto IL_02c1;
			__obf_state_654_17:
				if (ratingInfo_ == null)
				{
					goto __obf_state_654_76;
				}
				goto IL_0d67;
			__obf_state_654_36:
				if (chessCardUpgradeInfo_ == null)
				{
					goto __obf_state_654_52;
				}
				goto IL_07ba;
			__obf_state_654_100:
				((ZoneCultivateInfo)(this)).Difficulty = (((ZoneCultivateInfo)(other)).Difficulty);
				goto IL_0c11;
			__obf_state_654_45:
				if (other.nightBattleInfo_ != null)
				{
					goto __obf_state_654_86;
				}
				goto IL_0d82;
			__obf_state_654_39:
				if (((ZoneCultivateInfo)(other)).PreviewOpponentMask != 0)
				{
					goto __obf_state_654_33;
				}
				goto IL_0724;
			__obf_state_654_5:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_654_35;
				}
				goto IL_0998;
			__obf_state_654_77:
				if (((ZoneCultivateInfo)(other)).SkipConsumePhysical != 0)
				{
					goto __obf_state_654_94;
				}
				goto IL_0671;
			__obf_state_654_33:
				((ZoneCultivateInfo)(this)).PreviewOpponentMask = (((ZoneCultivateInfo)(other)).PreviewOpponentMask);
				goto IL_0724;
			__obf_state_654_66:
				((ZoneCultivateInfo)(this)).MercenaryFlag = (((ZoneCultivateInfo)(other)).MercenaryFlag);
				goto IL_0a11;
			__obf_state_654_95:
				((ZoneCultivateMercenaryInfo)(((ZoneCultivateInfo)(this)).MercenaryChange)).MergeFrom((ZoneCultivateMercenaryInfo)(((ZoneCultivateInfo)(other)).MercenaryChange));
				goto IL_0888;
			__obf_state_654_76:
				((ZoneCultivateInfo)(this)).RatingInfo = (PlayerCultivateScriptRatingMsg)(new PlayerCultivateScriptRatingMsg());
				goto IL_0d67;
			__obf_state_654_41:
				if (((ZoneCultivateInfo)(other)).WatchingIpId != 0)
				{
					goto __obf_state_654_22;
				}
				goto IL_0277;
			__obf_state_654_61:
				if (((ZoneCultivateInfo)(other)).MercenaryFlag != 0)
				{
					goto __obf_state_654_66;
				}
				goto IL_0a11;
			__obf_state_654_75:
				if (((ZoneCultivateInfo)(other)).TeamName != 0)
				{
					goto __obf_state_654_1;
				}
				goto IL_0e28;
			__obf_state_654_70:
				if (other.chessCardUpgradeInfo_ != null)
				{
					goto __obf_state_654_36;
				}
				goto IL_058e;
			__obf_state_654_69:
				if (((ZoneCultivateInfo)(other)).Points != 0)
				{
					goto __obf_state_654_15;
				}
				goto IL_075f;
			__obf_state_654_82:
				if (((ZoneCultivateInfo)(other)).LiveCharacterCountLimit != 0)
				{
					goto __obf_state_654_14;
				}
				goto IL_072f;
			__obf_state_654_12:
				if (battlePlayerInfo_ == null)
				{
					goto __obf_state_654_97;
				}
				goto IL_0f40;
			__obf_state_654_2:
				((ZoneCultivateInfo)(this)).ScriptType = (((ZoneCultivateInfo)(other)).ScriptType);
				goto IL_0941;
			__obf_state_654_59:
				((ZoneCultivateInfo)(this)).CurScriptStartCount = (((ZoneCultivateInfo)(other)).CurScriptStartCount);
				goto IL_0ad7;
			__obf_state_654_85:
				if (((ZoneCultivateInfo)(other)).ScriptState != 0)
				{
					goto __obf_state_654_9;
				}
				goto IL_0611;
			__obf_state_654_60:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0cb2:
				goto __obf_state_654_87;
			IL_0b3d:
				goto __obf_state_654_75;
			IL_0941:
				goto __obf_state_654_82;
			IL_0a11:
				goto __obf_state_654_80;
			IL_0c11:
				goto __obf_state_654_91;
			IL_0724:
				goto __obf_state_654_85;
			IL_0c57:
				goto __obf_state_654_51;
			IL_0d67:
				goto __obf_state_654_18;
			IL_02c1:
				goto __obf_state_654_62;
			IL_0d82:
				goto __obf_state_654_60;
			IL_08a9:
				goto __obf_state_654_11;
			IL_0f40:
				goto __obf_state_654_4;
			IL_072f:
				goto __obf_state_654_65;
			IL_0671:
				goto __obf_state_654_7;
			IL_0e28:
				goto __obf_state_654_46;
			IL_07ba:
				goto __obf_state_654_23;
			IL_0c97:
				goto __obf_state_654_0;
			IL_0e1d:
				goto __obf_state_654_39;
			IL_0632:
				goto __obf_state_654_32;
			IL_0c62:
				goto __obf_state_654_16;
			IL_0962:
				goto __obf_state_654_69;
			IL_0a96:
				goto __obf_state_654_10;
			IL_0998:
				goto __obf_state_654_29;
			IL_01ca:
				goto __obf_state_654_8;
			IL_0355:
				goto __obf_state_654_5;
			IL_07c5:
				goto __obf_state_654_77;
			IL_0507:
				goto __obf_state_654_25;
			IL_0cd2:
				goto __obf_state_654_88;
			IL_0ea5:
				goto __obf_state_654_71;
			IL_0b32:
				goto __obf_state_654_74;
			IL_026c:
				goto __obf_state_654_70;
			IL_09d0:
				goto __obf_state_654_95;
			IL_01ea:
				goto __obf_state_654_41;
			IL_0888:
				goto __obf_state_654_101;
			IL_0f20:
				goto __obf_state_654_102;
			IL_0acc:
				goto __obf_state_654_6;
			IL_02cc:
				goto __obf_state_654_53;
			IL_094c:
				goto __obf_state_654_64;
			IL_06a1:
				goto __obf_state_654_103;
			IL_0ad7:
				goto __obf_state_654_98;
			IL_0a75:
				goto __obf_state_654_63;
			IL_0978:
				goto __obf_state_654_89;
			IL_075f:
				goto __obf_state_654_84;
			IL_0599:
				goto __obf_state_654_96;
			IL_0277:
				goto __obf_state_654_83;
			IL_058e:
				goto __obf_state_654_45;
			IL_05b1:
				goto __obf_state_654_40;
			IL_061c:
				goto __obf_state_654_26;
			IL_07f5:
				goto __obf_state_654_72;
			IL_0611:
				goto __obf_state_654_19;
			IL_09c5:
				goto __obf_state_654_79;
			IL_051d:
				goto __obf_state_654_61;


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
					case 113:
						((ZoneCultivateInfo)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 <= (uint)(128)) ? 67 : 102);
						continue;
					case 10:
						if (num2 != (uint)266)
						{
							goto IL_1150;
						}
						num = 44;
						continue;
					case 8:
						num = ((num2 != (uint)72) ? 66 : 117);
						continue;
					case 47:
						num = ((num2 > (uint)266) ? 79 : 33);
						continue;
					case 22:
						num = ((num2 == (uint)ExprUtility.Multiply((489986707), (2021768048))) ? 60 : 108);
						continue;
					case 34:
						((ZoneCultivateInfo)(this)).GuestIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 78:
						if (inquiryInfo_ == null)
						{
							num = 119;
							continue;
						}
						goto IL_03a4;
					case 11:
						((ZoneCultivateInfo)(this)).ExplosionPointInfo = (ZoneCultivateExplosionPointInfo)(new ZoneCultivateExplosionPointInfo());
						goto IL_0ac9;
					case 123:
						num = ((num2 != (uint)(368)) ? 115 : 113);
						continue;
					case 42:
						((ZoneCultivateInfo)(this)).HistoryInfo = (ZoneCultivateHistoryInfo)(new ZoneCultivateHistoryInfo());
						goto IL_0696;
					case 115:
						num = ((num2 != (uint)(376)) ? 65 : 34);
						continue;
					case 106:
						if (ratingInfo_ == null)
						{
							num = 53;
							continue;
						}
						goto IL_0faa;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 72;
						continue;
					case 112:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).HistoryInfo));
						break;
					case 84:
						if (battleOpponentInfo_ == null)
						{
							num = 40;
							continue;
						}
						goto IL_0cc9;
					case 9:
						num = ((num2 != (uint)ExprUtility.Add((-1954998829), (1954998973))) ? 76 : 59);
						continue;
					case 4:
						if (storyInfo_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_0220;
					case 85:
						if (num2 != (uint)(168))
						{
							goto IL_1150;
						}
						num = 54;
						continue;
					case 32:
						((ZoneCultivateInfo)(this)).NightBattleInfo = (ZoneCultivateNightBattleInfo)(new ZoneCultivateNightBattleInfo());
						goto IL_11fd;
					case 93:
						if (num2 == (uint)(506))
						{
							num = 78;
							continue;
						}
						goto IL_1150;
					case 100:
						((ZoneCultivateInfo)(this)).SkipConsumePhysical = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).NightBattleInfo));
						break;
					case 102:
						num = ((num2 == (uint)ExprUtility.Add((1094467435), (-1094467299))) ? 24 : 9);
						continue;
					case 89:
						((ZoneCultivateInfo)(this)).PreviewOpponentMask = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 37:
						if (nightArrangeInfo_ == null)
						{
							num = 38;
							continue;
						}
						goto IL_0399;
					case 25:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).StoryInfo));
						break;
					case 111:
						((ZoneCultivateInfo)(this)).InvestigateFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 58:
						((ZoneCultivateInfo)(this)).MercenaryChange = (ZoneCultivateMercenaryInfo)(new ZoneCultivateMercenaryInfo());
						goto IL_0cbe;
					case 98:
						if (battlePlayerInfo_ == null)
						{
							num = 88;
							continue;
						}
						goto IL_1208;
					case 77:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).ExplosionPointInfo));
						break;
					case 27:
						((ZoneCultivateInfo)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 79:
						num = ((num2 != (uint)328) ? 22 : 45);
						continue;
					case 30:
						if (nightBattleInfo_ == null)
						{
							num = 32;
							continue;
						}
						goto IL_11fd;
					case 94:
						num = ((num2 == (uint)530) ? 28 : 7);
						continue;
					case 41:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).BattleSimpleInfo));
						break;
					case 33:
						num = ((num2 == (uint)250) ? 50 : 10);
						continue;
					case 7:
						if (num2 != (uint)(538))
						{
							goto IL_1150;
						}
						num = 30;
						continue;
					case 51:
						if (num2 != (uint)(0x654CD93D ^ 1699535063))
						{
							goto IL_1150;
						}
						num = 4;
						continue;
					case 65:
						if (num2 == (uint)(418))
						{
							num = 84;
							continue;
						}
						goto IL_1150;
					case 49:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 61:
						((ZoneCultivateInfo)(this)).NightHealingIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						if (chessCardUpgradeInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_09ff;
					case 91:
						((ZoneCultivateInfo)(this)).HasForceNextStage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						((ZoneCultivateInfo)(this)).DayArrangeInfo = (ZoneCultivateDayArrangeInfo)(new ZoneCultivateDayArrangeInfo());
						goto IL_111f;
					case 48:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).DungeonInfo));
						break;
					case 66:
						if (num2 == (uint)80)
						{
							num = 69;
							continue;
						}
						goto IL_1150;
					default:
						num = ((num2 > (uint)(210)) ? 99 : 3);
						continue;
					case 26:
						if (explosionPointInfo_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_0ac9;
					case 97:
						num = ((num2 == (uint)ExprUtility.Add((-1366739867), (1366740365))) ? 106 : 93);
						continue;
					case 109:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).RatingInfo));
						break;
					case 21:
						if (historyInfo_ == null)
						{
							num = 42;
							continue;
						}
						goto IL_0696;
					case 44:
						if (mercenaryChange_ == null)
						{
							num = 58;
							continue;
						}
						goto IL_0cbe;
					case 107:
						num = ((num2 != (uint)ExprUtility.Multiply((929499133), (259207026))) ? 39 : 98);
						continue;
					case 6:
						((ZoneCultivateInfo)(this)).RegionId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 == (uint)ExprUtility.Add((1014709461), (-1014709267))) ? 71 : 86);
						continue;
					case 117:
						((ZoneCultivateInfo)(this)).ScriptType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((ZoneCultivateInfo)(this)).StoryInfo = (ZoneCultivateStoryInfoMsg)(new ZoneCultivateStoryInfoMsg());
						goto IL_0220;
					case 29:
						((ZoneCultivateInfo)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).BattlePlayerInfo));
						break;
					case 50:
						((RepeatedField<ZoneCultivateCharacterInfo>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterInfo>)(_repeated_characterList_codec));
						break;
					case 118:
						((ZoneCultivateInfo)(this)).DungeonInfo = (ZoneCultivateDungeonInfo)(new ZoneCultivateDungeonInfo());
						goto IL_0821;
					case 54:
						((ZoneCultivateInfo)(this)).CurScriptStartCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 110:
						((ZoneCultivateInfo)(this)).ScriptState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 43:
						num = ((num2 == (uint)8) ? 13 : 19);
						continue;
					case 40:
						((ZoneCultivateInfo)(this)).BattleOpponentInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_0cc9;
					case 13:
						((ZoneCultivateInfo)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 38:
						((ZoneCultivateInfo)(this)).NightArrangeInfo = (ZoneCultivateNightArrangeInfo)(new ZoneCultivateNightArrangeInfo());
						goto IL_0399;
					case 99:
						num = ((num2 > (uint)(418)) ? 0 : 90);
						continue;
					case 56:
						((ZoneCultivateInfo)(this)).TeamName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).InquiryInfo));
						break;
					case 55:
						num = ((num2 <= (uint)(434)) ? 107 : 124);
						continue;
					case 14:
						((ZoneCultivateInfo)(this)).BattleSimpleInfo = (ZoneCultivateBattleSimpleInfo)(new ZoneCultivateBattleSimpleInfo());
						goto IL_0b10;
					case 74:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).NightArrangeInfo));
						break;
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((537900291), (537900387))) ? 120 : 46);
						continue;
					case 101:
						((ZoneCultivateInfo)(this)).ScoreMatchPassThreshold = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 83:
						num = ((num2 != (uint)450) ? 51 : 80);
						continue;
					case 67:
						num = ((num2 == (uint)(120)) ? 89 : 95);
						continue;
					case 76:
						if (num2 != (uint)152)
						{
							goto IL_1150;
						}
						num = 101;
						continue;
					case 119:
						((ZoneCultivateInfo)(this)).InquiryInfo = (ZoneCultivateInquiryInfo)(new ZoneCultivateInquiryInfo());
						goto IL_03a4;
					case 71:
						((RepeatedField<ZoneCultivateCalendarInfoItem>)(calendarInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCalendarInfoItem>)(_repeated_calendarInfoList_codec));
						break;
					case 45:
						((ZoneCultivateInfo)(this)).ScheduleStage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 105:
						num = ((num2 > (uint)ExprUtility.Multiply((-255192403), (-1033403614))) ? 63 : 97);
						continue;
					case 68:
						if (num2 == (uint)(210))
						{
							num = 37;
							continue;
						}
						goto IL_1150;
					case 92:
						num = ((num2 > (uint)64) ? 87 : 104);
						continue;
					case 3:
						num = ((num2 <= (uint)(112)) ? 92 : 103);
						continue;
					case 53:
						((ZoneCultivateInfo)(this)).RatingInfo = (PlayerCultivateScriptRatingMsg)(new PlayerCultivateScriptRatingMsg());
						goto IL_0faa;
					case 96:
						if (dayArrangeInfo_ == null)
						{
							num = 31;
							continue;
						}
						goto IL_111f;
					case 120:
						if (num2 == (uint)(112))
						{
							num = 29;
							continue;
						}
						goto IL_1150;
					case 63:
						num = ((num2 != (uint)(514)) ? 94 : 21);
						continue;
					case 116:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).BattleOpponentInfo));
						break;
					case 0:
						num = ((num2 > (uint)(0x654CD93D ^ 1699535063)) ? 105 : 55);
						continue;
					case 62:
						num = ((num2 != (uint)32) ? 35 : 6);
						continue;
					case 35:
						if (num2 == (uint)64)
						{
							num = 56;
							continue;
						}
						goto IL_1150;
					case 104:
						num = ((num2 > (uint)16) ? 52 : 43);
						continue;
					case 24:
						((ZoneCultivateInfo)(this)).StartCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 86:
						num = ((num2 == (uint)202) ? 96 : 68);
						continue;
					case 122:
						((ZoneCultivateInfo)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 82:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).ChessCardUpgradeInfo));
						break;
					case 64:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).DayArrangeInfo));
						break;
					case 69:
						((ZoneCultivateInfo)(this)).LiveCharacterCountLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 80:
						if (battleSimpleInfo_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_0b10;
					case 87:
						num = ((num2 <= (uint)80) ? 8 : 36);
						continue;
					case 73:
						num = ((num2 <= (uint)360) ? 81 : 123);
						continue;
					case 124:
						num = ((num2 != (uint)(442)) ? 83 : 26);
						continue;
					case 5:
						((ZoneCultivateInfo)(this)).ChessCardUpgradeInfo = (ZoneCultivateChessCardUpgradeInfo)(new ZoneCultivateChessCardUpgradeInfo());
						goto IL_09ff;
					case 39:
						if (num2 == (uint)(434))
						{
							num = 15;
							continue;
						}
						goto IL_1150;
					case 52:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 62 : 100);
						continue;
					case 121:
						num = ((num2 != (uint)160) ? 85 : 91);
						continue;
					case 103:
						num = ((num2 > (uint)152) ? 70 : 16);
						continue;
					case 70:
						num = ((num2 <= (uint)(168)) ? 121 : 20);
						continue;
					case 81:
						num = ((num2 == (uint)352) ? 61 : 114);
						continue;
					case 114:
						if (num2 == (uint)360)
						{
							num = 75;
							continue;
						}
						goto IL_1150;
					case 88:
						((ZoneCultivateInfo)(this)).BattlePlayerInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_1208;
					case 57:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateInfo)(this)).MercenaryChange));
						break;
					case 46:
						((ZoneCultivateInfo)(this)).Points = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 95:
						if (num2 != (uint)(128))
						{
							goto IL_1150;
						}
						num = 110;
						continue;
					case 36:
						num = ((num2 == (uint)(88)) ? 27 : 2);
						continue;
					case 108:
						if (num2 != (uint)(344))
						{
							goto IL_1150;
						}
						num = 111;
						continue;
					case 59:
						((ZoneCultivateInfo)(this)).ScoreMatchCurScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						if (num2 != (uint)16)
						{
							goto IL_1150;
						}
						num = 122;
						continue;
					case 15:
						if (dungeonInfo_ == null)
						{
							num = 118;
							continue;
						}
						goto IL_0821;
					case 60:
						((ZoneCultivateInfo)(this)).WatchingIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 75:
						((ZoneCultivateInfo)(this)).MercenaryFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 90:
						{
							num = ((num2 > (uint)(344)) ? 73 : 47);
							continue;
						}
						IL_0220:
						num = 25;
						continue;
						IL_03a4:
						num = 12;
						continue;
						IL_111f:
						num = 64;
						continue;
						IL_0cc9:
						num = 116;
						continue;
						IL_09ff:
						num = 82;
						continue;
						IL_0faa:
						num = 109;
						continue;
						IL_0696:
						num = 112;
						continue;
						IL_1208:
						num = 18;
						continue;
						IL_0cbe:
						num = 57;
						continue;
						IL_0399:
						num = 74;
						continue;
						IL_0b10:
						num = 41;
						continue;
						IL_1150:
						num = 49;
						continue;
						IL_0821:
						num = 48;
						continue;
						IL_11fd:
						num = 23;
						continue;
						IL_0ac9:
						num = 77;
						continue;
					}
					break;
				}
			}
		}
	}
}
