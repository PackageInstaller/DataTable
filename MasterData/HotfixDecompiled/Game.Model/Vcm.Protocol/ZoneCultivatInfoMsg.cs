namespace Vcm.Protocol
{
	public sealed class ZoneCultivatInfoMsg : IMessage<ZoneCultivatInfoMsg>, IMessage, IEquatable<ZoneCultivatInfoMsg>, IDeepCloneable<ZoneCultivatInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatInfoMsg> _parser = new MessageParser<ZoneCultivatInfoMsg>(() => new ZoneCultivatInfoMsg());

		private UnknownFieldSet _unknownFields;

		private int _hasBits0;

		public const int FansFieldNumber = 1;

		private int fans_;

		public const int PointsFieldNumber = 2;

		private int points_;

		public const int WatchingIpIdFieldNumber = 5;

		private int watchingIpId_;

		public const int NightHealingIpIdFieldNumber = 6;

		private int nightHealingIpId_;

		public const int IsMatchDungeonDefeatFieldNumber = 7;

		private bool isMatchDungeonDefeat_;

		public const int PreviewOpponentMaskFieldNumber = 8;

		private int previewOpponentMask_;

		public const int CmdIdFieldNumber = 9;

		private int cmdId_;

		public const int CharacterInfoFieldNumber = 11;

		private ZoneCultivateNotifyCharacterInfoMsg characterInfo_;

		public const int CompetitionInfoFieldNumber = 12;

		private ZoneCultivateNotifyCompetitionInfo competitionInfo_;

		public const int OpponentTeamInfoFieldNumber = 13;

		private CellBoxTeamInfo opponentTeamInfo_;

		public const int PlayerTeamInfoFieldNumber = 14;

		private CellBoxTeamInfo playerTeamInfo_;

		public const int RatingInfoFieldNumber = 15;

		private PlayerCultivateScriptRatingMsg ratingInfo_;

		public const int DungeonInfoFieldNumber = 16;

		private ZoneCultivateDungeonInfo dungeonInfo_;

		public const int StoryInfoFieldNumber = 17;

		private ZoneCultivateNotifyStoryInfo storyInfo_;

		public const int SexplosionPointInfoFieldNumber = 18;

		private ZoneCultivateExplosionPointInfo sexplosionPointInfo_;

		public const int MercenaryChangeInfoFieldNumber = 21;

		private ZoneCultivateMercenaryInfo mercenaryChangeInfo_;

		public const int AssistEffectChangeInfoFieldNumber = 22;

		private ZoneCultivateAssistEffectChangeInfo assistEffectChangeInfo_;

		public const int InquiryInfoFieldNumber = 23;

		private ZoneCultivateInquiryInfo inquiryInfo_;

		public const int AwardNotifyFieldNumber = 25;

		private AwardNotify awardNotify_;

		public const int StoryRecordFieldInfoFieldNumber = 26;

		private ZoneCultivateStoryRecordFieldInfo storyRecordFieldInfo_;

		public const int GuestIpIdFieldNumber = 27;

		private int guestIpId_;

		public const int DayArrangeInfoFieldNumber = 28;

		private ZoneCultivateDayArrangeInfo dayArrangeInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int Fans
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return fans_;
					case 0:
						return 0;
					}
					num = (((_hasBits0 & ExprUtility.Xor((-2097817526), (-2097817525))) != 0) ? 1 : 0);
				}
			}
			set
			{
				_hasBits0 |= 1;
				fans_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasFans => (uint)ExprUtility.And((_hasBits0), (1)) > (uint)(0);

		[DebuggerNonUserCode]
		public int Points
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return points_;
					case 2:
						return 0;
					}
					num = (((_hasBits0 & 2) == 0) ? 2 : 0);
				}
			}
			set
			{
				_hasBits0 |= 2;
				points_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasPoints => (uint)(_hasBits0 & 2) > (uint)ExprUtility.Multiply((-1691519837), (0));

		[DebuggerNonUserCode]
		public int WatchingIpId
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return watchingIpId_;
					case 2:
						return 0;
					}
					num = (((_hasBits0 & ExprUtility.Add((2018297415), (-2018297411))) == 0) ? 2 : 0);
				}
			}
			set
			{
				_hasBits0 |= ExprUtility.Add((2018297415), (-2018297411));
				watchingIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasWatchingIpId => (uint)ExprUtility.And((_hasBits0), (ExprUtility.Add((2018297415), (-2018297411)))) > (uint)(0);

		[DebuggerNonUserCode]
		public int NightHealingIpId
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return nightHealingIpId_;
					case 0:
						return 0;
					}
					num = (((_hasBits0 & 8) == 0) ? 0 : 1);
				}
			}
			set
			{
				_hasBits0 |= 8;
				nightHealingIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasNightHealingIpId => (uint)(_hasBits0 & 8) > (uint)(0);

		[DebuggerNonUserCode]
		public bool IsMatchDungeonDefeat
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return isMatchDungeonDefeat_;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((ExprUtility.And((_hasBits0), (16)) != 0) ? 1 : 2);
				}
			}
			set
			{
				_hasBits0 = ExprUtility.Or((_hasBits0), (16));
				isMatchDungeonDefeat_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasIsMatchDungeonDefeat => (uint)ExprUtility.And((_hasBits0), (16)) > (uint)(0);

		[DebuggerNonUserCode]
		public int PreviewOpponentMask
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return previewOpponentMask_;
					case 1:
						return 0;
					}
					num = ((ExprUtility.And((_hasBits0), (32)) != 0) ? 0 : 1);
				}
			}
			set
			{
				_hasBits0 = ExprUtility.Or((_hasBits0), (32));
				previewOpponentMask_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasPreviewOpponentMask => (uint)(_hasBits0 & 32) > (uint)ExprUtility.Multiply((-1691519837), (0));

		[DebuggerNonUserCode]
		public int CmdId
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return cmdId_;
					case 0:
						return 0;
					}
					num = (((_hasBits0 & 64) != 0) ? 2 : 0);
				}
			}
			set
			{
				_hasBits0 |= 64;
				cmdId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasCmdId => (uint)ExprUtility.And((_hasBits0), (64)) > (uint)(0);

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCharacterInfoMsg CharacterInfo
		{
			get
			{
				return characterInfo_;
			}
			set
			{
				characterInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCompetitionInfo CompetitionInfo
		{
			get
			{
				return competitionInfo_;
			}
			set
			{
				competitionInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo OpponentTeamInfo
		{
			get
			{
				return opponentTeamInfo_;
			}
			set
			{
				opponentTeamInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo PlayerTeamInfo
		{
			get
			{
				return playerTeamInfo_;
			}
			set
			{
				playerTeamInfo_ = value;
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
		public ZoneCultivateNotifyStoryInfo StoryInfo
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
		public ZoneCultivateExplosionPointInfo SexplosionPointInfo
		{
			get
			{
				return sexplosionPointInfo_;
			}
			set
			{
				sexplosionPointInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateMercenaryInfo MercenaryChangeInfo
		{
			get
			{
				return mercenaryChangeInfo_;
			}
			set
			{
				mercenaryChangeInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateAssistEffectChangeInfo AssistEffectChangeInfo
		{
			get
			{
				return assistEffectChangeInfo_;
			}
			set
			{
				assistEffectChangeInfo_ = value;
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
		public AwardNotify AwardNotify
		{
			get
			{
				return awardNotify_;
			}
			set
			{
				awardNotify_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryRecordFieldInfo StoryRecordFieldInfo
		{
			get
			{
				return storyRecordFieldInfo_;
			}
			set
			{
				storyRecordFieldInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GuestIpId
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return guestIpId_;
					case 1:
						return 0;
					}
					num = (((_hasBits0 & (128)) == 0) ? 1 : 2);
				}
			}
			set
			{
				_hasBits0 = ExprUtility.Or((_hasBits0), (128));
				guestIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasGuestIpId => (uint)(_hasBits0 & (128)) > (uint)(0);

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
		public ZoneCultivatInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatInfoMsg(ZoneCultivatInfoMsg other)
		{
			int num = 20;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg37 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg31 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg25 = default;
			object obj16 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg16 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg21 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg23 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg19 = default;
			object obj12 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg32 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg34 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg35 = default;
			object obj22 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg14 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg18 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg20 = default;
			object obj13 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg9 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg27 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg42 = default;
			object obj28 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg38 = default;
			object obj24 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg11 = default;
			object obj7 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg39 = default;
			object obj25 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg7 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg5 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg33 = default;
			object obj21 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg29 = default;
			object obj19 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg3 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg22 = default;
			object obj14 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg17 = default;
			object obj11 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg10 = default;
			object obj6 = default;
			ZoneCultivatInfoMsg zoneCultivatInfoMsg = default;
			object obj = default;
			while (true)
			{
				ZoneCultivatInfoMsg zoneCultivatInfoMsg36;
				object obj23;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg30;
				object obj20;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg24;
				object obj15;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg41;
				object obj27;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg40;
				object obj26;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg28;
				object obj18;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg13;
				object obj9;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg12;
				object obj8;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg8;
				object obj5;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg26;
				object obj17;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg15;
				object obj10;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg4;
				object obj3;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg2;
				object obj2;
				ZoneCultivatInfoMsg zoneCultivatInfoMsg6;
				object obj4;
				switch (num)
				{
				case 9:
					zoneCultivatInfoMsg36 = zoneCultivatInfoMsg37;
					obj23 = null;
					goto IL_04d9;
				case 14:
					zoneCultivatInfoMsg30 = zoneCultivatInfoMsg31;
					obj20 = ((ZoneCultivateNotifyStoryInfo)(other.storyInfo_)).Clone();
					goto IL_0554;
				case 39:
					zoneCultivatInfoMsg25.competitionInfo_ = (ZoneCultivateNotifyCompetitionInfo)obj16;
					if (other.opponentTeamInfo_ == null)
					{
						zoneCultivatInfoMsg16 = this;
						num = 13;
					}
					else
					{
						zoneCultivatInfoMsg16 = this;
						num = 35;
					}
					continue;
				case 1:
					zoneCultivatInfoMsg24 = zoneCultivatInfoMsg21;
					obj15 = null;
					goto IL_05cf;
				case 33:
					zoneCultivatInfoMsg41 = zoneCultivatInfoMsg23;
					obj27 = ((ZoneCultivateNotifyCompetitionInfo)(other.competitionInfo_)).Clone();
					goto IL_0487;
				case 4:
					zoneCultivatInfoMsg19.ratingInfo_ = (PlayerCultivateScriptRatingMsg)obj12;
					if (other.dungeonInfo_ == null)
					{
						zoneCultivatInfoMsg32 = this;
						num = 11;
					}
					else
					{
						zoneCultivatInfoMsg32 = this;
						num = 18;
					}
					continue;
				case 6:
					zoneCultivatInfoMsg40 = zoneCultivatInfoMsg34;
					obj26 = null;
					goto IL_0621;
				case 3:
					zoneCultivatInfoMsg35.playerTeamInfo_ = (CellBoxTeamInfo)obj22;
					if (other.ratingInfo_ == null)
					{
						zoneCultivatInfoMsg14 = this;
						num = 28;
					}
					else
					{
						zoneCultivatInfoMsg14 = this;
						num = 34;
					}
					continue;
				case 10:
					zoneCultivatInfoMsg28 = zoneCultivatInfoMsg18;
					obj18 = ((ZoneCultivateMercenaryInfo)(other.mercenaryChangeInfo_)).Clone();
					goto IL_05a6;
				case 21:
					zoneCultivatInfoMsg30 = zoneCultivatInfoMsg31;
					obj20 = null;
					goto IL_0554;
				case 32:
					zoneCultivatInfoMsg20.mercenaryChangeInfo_ = (ZoneCultivateMercenaryInfo)obj13;
					if (other.assistEffectChangeInfo_ == null)
					{
						zoneCultivatInfoMsg21 = this;
						num = 1;
					}
					else
					{
						zoneCultivatInfoMsg21 = this;
						num = 2;
					}
					continue;
				case 28:
					zoneCultivatInfoMsg13 = zoneCultivatInfoMsg14;
					obj9 = null;
					goto IL_0502;
				case 18:
					zoneCultivatInfoMsg12 = zoneCultivatInfoMsg32;
					obj8 = ((ZoneCultivateDungeonInfo)(other.dungeonInfo_)).Clone();
					goto IL_052b;
				case 25:
					zoneCultivatInfoMsg8 = zoneCultivatInfoMsg9;
					obj5 = ((ZoneCultivateInquiryInfo)(other.inquiryInfo_)).Clone();
					goto IL_05f8;
				case 22:
					zoneCultivatInfoMsg36 = zoneCultivatInfoMsg37;
					obj23 = ((CellBoxTeamInfo)(other.playerTeamInfo_)).Clone();
					goto IL_04d9;
				case 2:
					zoneCultivatInfoMsg24 = zoneCultivatInfoMsg21;
					obj15 = ((ZoneCultivateAssistEffectChangeInfo)(other.assistEffectChangeInfo_)).Clone();
					goto IL_05cf;
				case 15:
					zoneCultivatInfoMsg40 = zoneCultivatInfoMsg34;
					obj26 = ((AwardNotify)(other.awardNotify_)).Clone();
					goto IL_0621;
				case 8:
					zoneCultivatInfoMsg26 = zoneCultivatInfoMsg27;
					obj17 = ((ZoneCultivateDayArrangeInfo)(other.dayArrangeInfo_)).Clone();
					goto IL_0673;
				case 0:
					zoneCultivatInfoMsg42.opponentTeamInfo_ = (CellBoxTeamInfo)obj28;
					if (other.playerTeamInfo_ == null)
					{
						zoneCultivatInfoMsg37 = this;
						num = 9;
					}
					else
					{
						zoneCultivatInfoMsg37 = this;
						num = 22;
					}
					continue;
				case 13:
					zoneCultivatInfoMsg15 = zoneCultivatInfoMsg16;
					obj10 = null;
					goto IL_04b0;
				case 34:
					zoneCultivatInfoMsg13 = zoneCultivatInfoMsg14;
					obj9 = ((PlayerCultivateScriptRatingMsg)(other.ratingInfo_)).Clone();
					goto IL_0502;
				case 7:
					zoneCultivatInfoMsg38.storyRecordFieldInfo_ = (ZoneCultivateStoryRecordFieldInfo)obj24;
					guestIpId_ = other.guestIpId_;
					if (other.dayArrangeInfo_ == null)
					{
						zoneCultivatInfoMsg27 = this;
						num = 30;
					}
					else
					{
						zoneCultivatInfoMsg27 = this;
						num = 8;
					}
					continue;
				case 19:
					zoneCultivatInfoMsg11.dungeonInfo_ = (ZoneCultivateDungeonInfo)obj7;
					if (other.storyInfo_ == null)
					{
						zoneCultivatInfoMsg31 = this;
						num = 21;
					}
					else
					{
						zoneCultivatInfoMsg31 = this;
						num = 14;
					}
					continue;
				case 31:
					zoneCultivatInfoMsg41 = zoneCultivatInfoMsg23;
					obj27 = null;
					goto IL_0487;
				case 38:
					zoneCultivatInfoMsg39.storyInfo_ = (ZoneCultivateNotifyStoryInfo)obj25;
					if (other.sexplosionPointInfo_ == null)
					{
						zoneCultivatInfoMsg7 = this;
						num = 17;
					}
					else
					{
						zoneCultivatInfoMsg7 = this;
						num = 40;
					}
					continue;
				case 42:
					zoneCultivatInfoMsg4 = zoneCultivatInfoMsg5;
					obj3 = ((ZoneCultivateStoryRecordFieldInfo)(other.storyRecordFieldInfo_)).Clone();
					goto IL_064a;
				case 27:
					zoneCultivatInfoMsg33.inquiryInfo_ = (ZoneCultivateInquiryInfo)obj21;
					if (other.awardNotify_ == null)
					{
						zoneCultivatInfoMsg34 = this;
						num = 6;
					}
					else
					{
						zoneCultivatInfoMsg34 = this;
						num = 15;
					}
					continue;
				case 11:
					zoneCultivatInfoMsg12 = zoneCultivatInfoMsg32;
					obj8 = null;
					goto IL_052b;
				case 16:
					zoneCultivatInfoMsg29.awardNotify_ = (AwardNotify)obj19;
					if (other.storyRecordFieldInfo_ == null)
					{
						zoneCultivatInfoMsg5 = this;
						num = 41;
					}
					else
					{
						zoneCultivatInfoMsg5 = this;
						num = 42;
					}
					continue;
				case 36:
					zoneCultivatInfoMsg28 = zoneCultivatInfoMsg18;
					obj18 = null;
					goto IL_05a6;
				case 30:
					zoneCultivatInfoMsg26 = zoneCultivatInfoMsg27;
					obj17 = null;
					goto IL_0673;
				case 5:
					zoneCultivatInfoMsg2 = zoneCultivatInfoMsg3;
					obj2 = ((ZoneCultivateNotifyCharacterInfoMsg)(other.characterInfo_)).Clone();
					goto IL_0460;
				case 37:
					zoneCultivatInfoMsg22.characterInfo_ = (ZoneCultivateNotifyCharacterInfoMsg)obj14;
					if (other.competitionInfo_ == null)
					{
						zoneCultivatInfoMsg23 = this;
						num = 31;
					}
					else
					{
						zoneCultivatInfoMsg23 = this;
						num = 33;
					}
					continue;
				case 17:
					zoneCultivatInfoMsg6 = zoneCultivatInfoMsg7;
					obj4 = null;
					goto IL_057d;
				case 12:
					zoneCultivatInfoMsg17.sexplosionPointInfo_ = (ZoneCultivateExplosionPointInfo)obj11;
					if (other.mercenaryChangeInfo_ == null)
					{
						zoneCultivatInfoMsg18 = this;
						num = 36;
					}
					else
					{
						zoneCultivatInfoMsg18 = this;
						num = 10;
					}
					continue;
				case 35:
					zoneCultivatInfoMsg15 = zoneCultivatInfoMsg16;
					obj10 = ((CellBoxTeamInfo)(other.opponentTeamInfo_)).Clone();
					goto IL_04b0;
				case 26:
					zoneCultivatInfoMsg10.assistEffectChangeInfo_ = (ZoneCultivateAssistEffectChangeInfo)obj6;
					if (other.inquiryInfo_ == null)
					{
						zoneCultivatInfoMsg9 = this;
						num = 23;
					}
					else
					{
						zoneCultivatInfoMsg9 = this;
						num = 25;
					}
					continue;
				case 23:
					zoneCultivatInfoMsg8 = zoneCultivatInfoMsg9;
					obj5 = null;
					goto IL_05f8;
				case 40:
					zoneCultivatInfoMsg6 = zoneCultivatInfoMsg7;
					obj4 = ((ZoneCultivateExplosionPointInfo)(other.sexplosionPointInfo_)).Clone();
					goto IL_057d;
				case 41:
					zoneCultivatInfoMsg4 = zoneCultivatInfoMsg5;
					obj3 = null;
					goto IL_064a;
				case 29:
					zoneCultivatInfoMsg2 = zoneCultivatInfoMsg3;
					obj2 = null;
					goto IL_0460;
				case 24:
					{
						zoneCultivatInfoMsg.dayArrangeInfo_ = (ZoneCultivateDayArrangeInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_052b:
					obj7 = obj8;
					zoneCultivatInfoMsg11 = zoneCultivatInfoMsg12;
					num = 19;
					continue;
					IL_0502:
					obj12 = obj9;
					zoneCultivatInfoMsg19 = zoneCultivatInfoMsg13;
					num = 4;
					continue;
					IL_057d:
					obj11 = obj4;
					zoneCultivatInfoMsg17 = zoneCultivatInfoMsg6;
					num = 12;
					continue;
					IL_05cf:
					obj6 = obj15;
					zoneCultivatInfoMsg10 = zoneCultivatInfoMsg24;
					num = 26;
					continue;
					IL_0460:
					obj14 = obj2;
					zoneCultivatInfoMsg22 = zoneCultivatInfoMsg2;
					num = 37;
					continue;
					IL_05a6:
					obj13 = obj18;
					zoneCultivatInfoMsg20 = zoneCultivatInfoMsg28;
					num = 32;
					continue;
					IL_04d9:
					obj22 = obj23;
					zoneCultivatInfoMsg35 = zoneCultivatInfoMsg36;
					num = 3;
					continue;
					IL_064a:
					obj24 = obj3;
					zoneCultivatInfoMsg38 = zoneCultivatInfoMsg4;
					num = 7;
					continue;
					IL_0621:
					obj19 = obj26;
					zoneCultivatInfoMsg29 = zoneCultivatInfoMsg40;
					num = 16;
					continue;
					IL_0554:
					obj25 = obj20;
					zoneCultivatInfoMsg39 = zoneCultivatInfoMsg30;
					num = 38;
					continue;
					IL_04b0:
					obj28 = obj10;
					zoneCultivatInfoMsg42 = zoneCultivatInfoMsg15;
					num = 0;
					continue;
					IL_0487:
					obj16 = obj27;
					zoneCultivatInfoMsg25 = zoneCultivatInfoMsg41;
					num = 39;
					continue;
					IL_0673:
					obj = obj17;
					zoneCultivatInfoMsg = zoneCultivatInfoMsg26;
					num = 24;
					continue;
					IL_05f8:
					obj21 = obj5;
					zoneCultivatInfoMsg33 = zoneCultivatInfoMsg8;
					num = 27;
					continue;
				}
				this..ctor();
				_hasBits0 = other._hasBits0;
				fans_ = other.fans_;
				points_ = other.points_;
				watchingIpId_ = other.watchingIpId_;
				nightHealingIpId_ = other.nightHealingIpId_;
				isMatchDungeonDefeat_ = other.isMatchDungeonDefeat_;
				previewOpponentMask_ = other.previewOpponentMask_;
				cmdId_ = other.cmdId_;
				if (other.characterInfo_ == null)
				{
					zoneCultivatInfoMsg3 = this;
					num = 29;
				}
				else
				{
					zoneCultivatInfoMsg3 = this;
					num = 5;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatInfoMsg Clone()
		{
			return new ZoneCultivatInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public void ClearFans()
		{
			_hasBits0 &= -2;
		}

		[DebuggerNonUserCode]
		public void ClearPoints()
		{
			_hasBits0 &= -3;
		}

		[DebuggerNonUserCode]
		public void ClearWatchingIpId()
		{
			_hasBits0 &= 0xF4B0474 ^ -256574577;
		}

		[DebuggerNonUserCode]
		public void ClearNightHealingIpId()
		{
			_hasBits0 = ExprUtility.And((_hasBits0), (-1440105776 ^ 0x55D64527));
		}

		[DebuggerNonUserCode]
		public void ClearIsMatchDungeonDefeat()
		{
			_hasBits0 &= -17;
		}

		[DebuggerNonUserCode]
		public void ClearPreviewOpponentMask()
		{
			_hasBits0 = ExprUtility.And((_hasBits0), (-33));
		}

		[DebuggerNonUserCode]
		public void ClearCmdId()
		{
			_hasBits0 &= -65;
		}

		[DebuggerNonUserCode]
		public void ClearGuestIpId()
		{
			_hasBits0 &= -129;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatInfoMsg)(this)).Equals((ZoneCultivatInfoMsg)(other as ZoneCultivatInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatInfoMsg other)
		{
			int num = ((other == null) ? 0 : 36);
			while (true)
			{
				switch (num)
				{
				case 28:
					num = ((((ZoneCultivatInfoMsg)(this)).GuestIpId != ((ZoneCultivatInfoMsg)(other)).GuestIpId) ? 39 : 27);
					break;
				case 46:
					return (byte)(0) != 0;
				case 25:
					return (byte)(0) != 0;
				case 27:
					num = (object.Equals(((ZoneCultivatInfoMsg)(this)).DayArrangeInfo, ((ZoneCultivatInfoMsg)(other)).DayArrangeInfo) ? 40 : 1);
					break;
				case 29:
					return (byte)(0) != 0;
				case 47:
					num = ((!object.Equals(((ZoneCultivatInfoMsg)(this)).MercenaryChangeInfo, ((ZoneCultivatInfoMsg)(other)).MercenaryChangeInfo)) ? 5 : 2);
					break;
				case 8:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 13:
					num = ((((ZoneCultivatInfoMsg)(this)).Points == ((ZoneCultivatInfoMsg)(other)).Points) ? 32 : 43);
					break;
				case 20:
					num = ((!object.Equals(((ZoneCultivatInfoMsg)(this)).StoryRecordFieldInfo, ((ZoneCultivatInfoMsg)(other)).StoryRecordFieldInfo)) ? 33 : 28);
					break;
				case 18:
					return (byte)(1) != 0;
				case 24:
					num = (object.Equals(((ZoneCultivatInfoMsg)(this)).OpponentTeamInfo, ((ZoneCultivatInfoMsg)(other)).OpponentTeamInfo) ? 4 : 6);
					break;
				case 2:
					num = (object.Equals(((ZoneCultivatInfoMsg)(this)).AssistEffectChangeInfo, ((ZoneCultivatInfoMsg)(other)).AssistEffectChangeInfo) ? 7 : 22);
					break;
				case 7:
					num = ((!object.Equals(((ZoneCultivatInfoMsg)(this)).InquiryInfo, ((ZoneCultivatInfoMsg)(other)).InquiryInfo)) ? 25 : 41);
					break;
				case 14:
					num = ((((ZoneCultivatInfoMsg)(this)).CmdId != ((ZoneCultivatInfoMsg)(other)).CmdId) ? 11 : 44);
					break;
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 44:
					num = ((!object.Equals(((ZoneCultivatInfoMsg)(this)).CharacterInfo, ((ZoneCultivatInfoMsg)(other)).CharacterInfo)) ? 9 : 12);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((ZoneCultivatInfoMsg)(this)).PlayerTeamInfo, ((ZoneCultivatInfoMsg)(other)).PlayerTeamInfo) ? 16 : 30);
					break;
				case 32:
					num = ((((ZoneCultivatInfoMsg)(this)).WatchingIpId != ((ZoneCultivatInfoMsg)(other)).WatchingIpId) ? 29 : 38);
					break;
				case 6:
					return (byte)(0) != 0;
				case 36:
					num = ((other == this) ? 18 : 31);
					break;
				case 17:
					return (byte)(0) != 0;
				case 45:
					num = (object.Equals(((ZoneCultivatInfoMsg)(this)).StoryInfo, ((ZoneCultivatInfoMsg)(other)).StoryInfo) ? 26 : 37);
					break;
				case 30:
					return (byte)(0) != 0;
				case 38:
					num = ((((ZoneCultivatInfoMsg)(this)).NightHealingIpId != ((ZoneCultivatInfoMsg)(other)).NightHealingIpId) ? 19 : 21);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 39:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = (object.Equals(((ZoneCultivatInfoMsg)(this)).DungeonInfo, ((ZoneCultivatInfoMsg)(other)).DungeonInfo) ? 45 : 46);
					break;
				case 34:
					num = ((((ZoneCultivatInfoMsg)(this)).PreviewOpponentMask == ((ZoneCultivatInfoMsg)(other)).PreviewOpponentMask) ? 14 : 3);
					break;
				case 11:
					return (byte)(0) != 0;
				case 21:
					num = ((((ZoneCultivatInfoMsg)(this)).IsMatchDungeonDefeat != ((ZoneCultivatInfoMsg)(other)).IsMatchDungeonDefeat) ? 8 : 34);
					break;
				case 16:
					num = ((!object.Equals(((ZoneCultivatInfoMsg)(this)).RatingInfo, ((ZoneCultivatInfoMsg)(other)).RatingInfo)) ? 15 : 10);
					break;
				case 31:
					num = ((((ZoneCultivatInfoMsg)(this)).Fans != ((ZoneCultivatInfoMsg)(other)).Fans) ? 17 : 13);
					break;
				case 12:
					num = ((!object.Equals(((ZoneCultivatInfoMsg)(this)).CompetitionInfo, ((ZoneCultivatInfoMsg)(other)).CompetitionInfo)) ? 42 : 24);
					break;
				case 42:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				case 33:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 43:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 35:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 37:
					return (byte)(0) != 0;
				case 26:
					num = ((!object.Equals(((ZoneCultivatInfoMsg)(this)).SexplosionPointInfo, ((ZoneCultivatInfoMsg)(other)).SexplosionPointInfo)) ? 35 : 47);
					break;
				case 19:
					return (byte)(0) != 0;
				case 41:
					num = ((!object.Equals(((ZoneCultivatInfoMsg)(this)).AwardNotify, ((ZoneCultivatInfoMsg)(other)).AwardNotify)) ? 23 : 20);
					break;
				case 40:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 32;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 31:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).IsMatchDungeonDefeat.GetHashCode();
					goto IL_014d;
				case 45:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).Points.GetHashCode();
					goto IL_03be;
				case 16:
					if (dayArrangeInfo_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_050b;
				case 19:
					if (assistEffectChangeInfo_ != null)
					{
						num = 44;
						continue;
					}
					goto IL_0521;
				case 13:
					if (characterInfo_ != null)
					{
						num = 34;
						continue;
					}
					goto IL_0537;
				case 9:
					if (sexplosionPointInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_02f8;
				case 44:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).AssistEffectChangeInfo.GetHashCode();
					goto IL_0521;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatInfoMsg)(this)).WatchingIpId.GetHashCode()));
					goto IL_05e0;
				case 5:
					if (storyRecordFieldInfo_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_0180;
				case 8:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).SexplosionPointInfo.GetHashCode();
					goto IL_02f8;
				case 23:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatInfoMsg)(this)).AwardNotify.GetHashCode()));
					goto IL_0132;
				case 28:
					if (mercenaryChangeInfo_ != null)
					{
						num = 29;
						continue;
					}
					goto IL_022d;
				case 27:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).DungeonInfo.GetHashCode();
					goto IL_06b2;
				case 29:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).MercenaryChangeInfo.GetHashCode();
					goto IL_022d;
				case 15:
					if (((ZoneCultivatInfoMsg)(this)).HasCmdId)
					{
						num = 11;
						continue;
					}
					goto IL_057e;
				case 38:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).GuestIpId.GetHashCode();
					goto IL_0422;
				case 25:
					if (((ZoneCultivatInfoMsg)(this)).HasGuestIpId)
					{
						num = 38;
						continue;
					}
					goto IL_0422;
				case 26:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatInfoMsg)(this)).Fans.GetHashCode()));
					goto IL_0127;
				case 39:
					if (playerTeamInfo_ != null)
					{
						num = 37;
						continue;
					}
					goto IL_03c9;
				case 12:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).StoryRecordFieldInfo.GetHashCode();
					goto IL_0180;
				case 4:
					if (_unknownFields != null)
					{
						num = 26;
						continue;
					}
					break;
				case 14:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).DayArrangeInfo.GetHashCode();
					goto IL_050b;
				case 6:
					if (((ZoneCultivatInfoMsg)(this)).HasWatchingIpId)
					{
						num = 0;
						continue;
					}
					goto IL_05e0;
				case 22:
					if (((ZoneCultivatInfoMsg)(this)).HasIsMatchDungeonDefeat)
					{
						num = 31;
						continue;
					}
					goto IL_014d;
				case 7:
					if (((ZoneCultivatInfoMsg)(this)).HasPoints)
					{
						num = 45;
						continue;
					}
					goto IL_03be;
				case 20:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).StoryInfo.GetHashCode();
					goto IL_01fd;
				case 2:
					if (((ZoneCultivatInfoMsg)(this)).HasPreviewOpponentMask)
					{
						num = 21;
						continue;
					}
					goto IL_04cb;
				default:
					num2 = 1;
					if (((ZoneCultivatInfoMsg)(this)).HasFans)
					{
						num = 1;
						continue;
					}
					goto IL_0127;
				case 34:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).CharacterInfo.GetHashCode();
					goto IL_0537;
				case 10:
					if (inquiryInfo_ != null)
					{
						num = 40;
						continue;
					}
					goto IL_0573;
				case 36:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatInfoMsg)(this)).OpponentTeamInfo.GetHashCode()));
					goto IL_026a;
				case 11:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).CmdId.GetHashCode();
					goto IL_057e;
				case 43:
					if (opponentTeamInfo_ != null)
					{
						num = 36;
						continue;
					}
					goto IL_026a;
				case 41:
					if (ratingInfo_ != null)
					{
						num = 24;
						continue;
					}
					goto IL_0516;
				case 3:
					if (competitionInfo_ != null)
					{
						num = 17;
						continue;
					}
					goto IL_02a6;
				case 21:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).PreviewOpponentMask.GetHashCode();
					goto IL_04cb;
				case 17:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).CompetitionInfo.GetHashCode();
					goto IL_02a6;
				case 18:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatInfoMsg)(this)).NightHealingIpId.GetHashCode()));
					goto IL_029b;
				case 40:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatInfoMsg)(this)).InquiryInfo.GetHashCode()));
					goto IL_0573;
				case 35:
					if (dungeonInfo_ != null)
					{
						num = 27;
						continue;
					}
					goto IL_06b2;
				case 24:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).RatingInfo.GetHashCode();
					goto IL_0516;
				case 33:
					if (((ZoneCultivatInfoMsg)(this)).HasNightHealingIpId)
					{
						num = 18;
						continue;
					}
					goto IL_029b;
				case 37:
					num2 ^= ((ZoneCultivatInfoMsg)(this)).PlayerTeamInfo.GetHashCode();
					goto IL_03c9;
				case 30:
					if (awardNotify_ != null)
					{
						num = 23;
						continue;
					}
					goto IL_0132;
				case 42:
					{
						if (storyInfo_ != null)
						{
							num = 20;
							continue;
						}
						goto IL_01fd;
					}
					IL_050b:
					num = 4;
					continue;
					IL_0180:
					num = 25;
					continue;
					IL_029b:
					num = 22;
					continue;
					IL_02a6:
					num = 43;
					continue;
					IL_05e0:
					num = 33;
					continue;
					IL_0516:
					num = 35;
					continue;
					IL_026a:
					num = 39;
					continue;
					IL_0573:
					num = 30;
					continue;
					IL_02f8:
					num = 28;
					continue;
					IL_04cb:
					num = 15;
					continue;
					IL_01fd:
					num = 9;
					continue;
					IL_03be:
					num = 6;
					continue;
					IL_0537:
					num = 3;
					continue;
					IL_03c9:
					num = 41;
					continue;
					IL_0127:
					num = 7;
					continue;
					IL_0521:
					num = 10;
					continue;
					IL_0422:
					num = 16;
					continue;
					IL_057e:
					num = 13;
					continue;
					IL_06b2:
					num = 42;
					continue;
					IL_014d:
					num = 2;
					continue;
					IL_022d:
					num = 19;
					continue;
					IL_0132:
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
						goto __obf_state_517_default;
			__obf_state_517_17:
				if (dungeonInfo_ != null)
				{
					goto __obf_state_517_31;
				}
				goto IL_0534;
			__obf_state_517_22:
				if (inquiryInfo_ != null)
				{
					goto __obf_state_517_7;
				}
				goto IL_0683;
			__obf_state_517_14:
				if (((ZoneCultivatInfoMsg)(this)).HasPoints)
				{
					goto __obf_state_517_8;
				}
				goto IL_06c5;
			__obf_state_517_20:
				if (((ZoneCultivatInfoMsg)(this)).HasGuestIpId)
				{
					goto __obf_state_517_32;
				}
				goto IL_04d4;
			__obf_state_517_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((44239451), (-44239235)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatInfoMsg)(this)).GuestIpId));
				goto IL_04d4;
			__obf_state_517_36:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatInfoMsg)(this)).CmdId));
				goto IL_0182;
			__obf_state_517_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(226))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).DayArrangeInfo));
				goto IL_0699;
			__obf_state_517_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).StoryRecordFieldInfo));
				goto IL_08f2;
			__obf_state_517_6:
				if (((ZoneCultivatInfoMsg)(this)).HasNightHealingIpId)
				{
					goto __obf_state_517_34;
				}
				goto IL_0356;
			__obf_state_517_43:
				if (dayArrangeInfo_ != null)
				{
					goto __obf_state_517_11;
				}
				goto IL_0699;
			__obf_state_517_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).AssistEffectChangeInfo));
				goto IL_08c4;
			__obf_state_517_15:
				if (storyInfo_ != null)
				{
					goto __obf_state_517_21;
				}
				goto IL_0621;
			__obf_state_517_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).DungeonInfo));
				goto IL_0534;
			__obf_state_517_39:
				if (playerTeamInfo_ != null)
				{
					goto __obf_state_517_23;
				}
				goto IL_071b;
			__obf_state_517_40:
				if (((ZoneCultivatInfoMsg)(this)).HasPreviewOpponentMask)
				{
					goto __obf_state_517_42;
				}
				goto IL_011e;
			__obf_state_517_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((399458781), (399458647)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).StoryInfo));
				goto IL_0621;
			__obf_state_517_38:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivatInfoMsg)(this)).IsMatchDungeonDefeat ? ((byte)1) : ((byte)0))) != 0);
				goto IL_04ef;
			__obf_state_517_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).PlayerTeamInfo));
				goto IL_071b;
			__obf_state_517_26:
				if (assistEffectChangeInfo_ != null)
				{
					goto __obf_state_517_0;
				}
				goto IL_08c4;
			__obf_state_517_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).MercenaryChangeInfo));
				goto IL_0575;
			__obf_state_517_18:
				if (opponentTeamInfo_ != null)
				{
					goto __obf_state_517_9;
				}
				goto IL_0238;
			__obf_state_517_37:
				if (_unknownFields != null)
				{
					goto __obf_state_517_27;
				}
				return;
			__obf_state_517_44:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).CharacterInfo));
				goto IL_026e;
			__obf_state_517_28:
				if (competitionInfo_ != null)
				{
					goto __obf_state_517_1;
				}
				goto IL_0361;
			__obf_state_517_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatInfoMsg)(this)).NightHealingIpId));
				goto IL_0356;
			__obf_state_517_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).AwardNotify));
				goto IL_07d7;
			__obf_state_517_19:
				if (((ZoneCultivatInfoMsg)(this)).HasIsMatchDungeonDefeat)
				{
					goto __obf_state_517_38;
				}
				goto IL_04ef;
			__obf_state_517_25:
				if (characterInfo_ != null)
				{
					goto __obf_state_517_44;
				}
				goto IL_026e;
			__obf_state_517_default:
				if (((ZoneCultivatInfoMsg)(this)).HasFans)
				{
					goto __obf_state_517_45;
				}
				goto IL_034b;
			__obf_state_517_3:
				if (storyRecordFieldInfo_ != null)
				{
					goto __obf_state_517_35;
				}
				goto IL_08f2;
			__obf_state_517_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).RatingInfo));
				goto IL_0642;
			__obf_state_517_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).OpponentTeamInfo));
				goto IL_0238;
			__obf_state_517_42:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatInfoMsg)(this)).PreviewOpponentMask));
				goto IL_011e;
			__obf_state_517_2:
				if (sexplosionPointInfo_ != null)
				{
					goto __obf_state_517_16;
				}
				goto IL_02f4;
			__obf_state_517_13:
				if (mercenaryChangeInfo_ != null)
				{
					goto __obf_state_517_12;
				}
				goto IL_0575;
			__obf_state_517_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).CompetitionInfo));
				goto IL_0361;
			__obf_state_517_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).SexplosionPointInfo));
				goto IL_02f4;
			__obf_state_517_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).InquiryInfo));
				goto IL_0683;
			__obf_state_517_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatInfoMsg)(this)).Points));
				goto IL_06c5;
			__obf_state_517_41:
				if (((ZoneCultivatInfoMsg)(this)).HasCmdId)
				{
					goto __obf_state_517_36;
				}
				goto IL_0182;
			__obf_state_517_33:
				if (((ZoneCultivatInfoMsg)(this)).HasWatchingIpId)
				{
					goto __obf_state_517_29;
				}
				goto IL_06a4;
			__obf_state_517_45:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatInfoMsg)(this)).Fans));
				goto IL_034b;
			__obf_state_517_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatInfoMsg)(this)).WatchingIpId));
				goto IL_06a4;
			__obf_state_517_4:
				if (ratingInfo_ != null)
				{
					goto __obf_state_517_30;
				}
				goto IL_0642;
			__obf_state_517_27:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_517_24:
				{
					if (awardNotify_ != null)
					{
						goto __obf_state_517_10;
					}
					goto IL_07d7;
				}
			IL_0534:
				goto __obf_state_517_15;
			IL_06a4:
				goto __obf_state_517_6;
			IL_0356:
				goto __obf_state_517_19;
			IL_08f2:
				goto __obf_state_517_20;
			IL_02f4:
				goto __obf_state_517_13;
			IL_0642:
				goto __obf_state_517_17;
			IL_0699:
				goto __obf_state_517_37;
			IL_034b:
				goto __obf_state_517_14;
			IL_0182:
				goto __obf_state_517_25;
			IL_07d7:
				goto __obf_state_517_3;
			IL_0361:
				goto __obf_state_517_18;
			IL_026e:
				goto __obf_state_517_28;
			IL_0683:
				goto __obf_state_517_24;
			IL_0238:
				goto __obf_state_517_39;
			IL_0575:
				goto __obf_state_517_26;
			IL_04d4:
				goto __obf_state_517_43;
			IL_04ef:
				goto __obf_state_517_40;
			IL_011e:
				goto __obf_state_517_41;
			IL_071b:
				goto __obf_state_517_4;
			IL_06c5:
				goto __obf_state_517_33;
			IL_0621:
				goto __obf_state_517_2;
			IL_08c4:
				goto __obf_state_517_22;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 39;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (playerTeamInfo_ != null)
					{
						num = 31;
						continue;
					}
					goto IL_072e;
				case 34:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).RatingInfo));
					goto IL_03b1;
				case 42:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).OpponentTeamInfo));
					goto IL_0643;
				case 29:
					if (((ZoneCultivatInfoMsg)(this)).HasGuestIpId)
					{
						num = 32;
						continue;
					}
					goto IL_025d;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).CharacterInfo))));
					goto IL_06e5;
				case 28:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivatInfoMsg)(this)).Fans))))));
					goto IL_06da;
				case 37:
					if (dayArrangeInfo_ != null)
					{
						num = 45;
						continue;
					}
					goto IL_076c;
				case 38:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 8:
					if (awardNotify_ != null)
					{
						num = 40;
						continue;
					}
					goto IL_0814;
				case 21:
					if (inquiryInfo_ != null)
					{
						num = 19;
						continue;
					}
					goto IL_052d;
				case 11:
					if (dungeonInfo_ != null)
					{
						num = 27;
						continue;
					}
					goto IL_05cd;
				case 18:
					if (mercenaryChangeInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_07ce;
				case 16:
					if (((ZoneCultivatInfoMsg)(this)).HasIsMatchDungeonDefeat)
					{
						num = 23;
						continue;
					}
					goto IL_04c8;
				case 40:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).AwardNotify));
					goto IL_0814;
				case 27:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).DungeonInfo));
					goto IL_05cd;
				case 2:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).StoryInfo))));
					goto IL_0123;
				case 4:
					if (((ZoneCultivatInfoMsg)(this)).HasPoints)
					{
						num = 30;
						continue;
					}
					goto IL_0491;
				case 31:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).PlayerTeamInfo));
					goto IL_072e;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).CompetitionInfo))));
					goto IL_0102;
				case 25:
					if (characterInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_06e5;
				case 24:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).AssistEffectChangeInfo))));
					goto IL_03a6;
				case 30:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivatInfoMsg)(this)).Points))));
					goto IL_0491;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatInfoMsg)(this)).PreviewOpponentMask))));
					goto IL_02fa;
				case 36:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).SexplosionPointInfo))))));
					goto IL_07fe;
				default:
					num2 = 0;
					if (((ZoneCultivatInfoMsg)(this)).HasFans)
					{
						num = 28;
						continue;
					}
					goto IL_06da;
				case 43:
					if (((ZoneCultivatInfoMsg)(this)).HasNightHealingIpId)
					{
						num = 22;
						continue;
					}
					goto IL_0809;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivatInfoMsg)(this)).CmdId))));
					goto IL_02c3;
				case 35:
					if (competitionInfo_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_0102;
				case 13:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).MercenaryChangeInfo));
					goto IL_07ce;
				case 19:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).InquiryInfo))));
					goto IL_052d;
				case 44:
					if (opponentTeamInfo_ != null)
					{
						num = 42;
						continue;
					}
					goto IL_0643;
				case 45:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).DayArrangeInfo))));
					goto IL_076c;
				case 22:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatInfoMsg)(this)).NightHealingIpId));
					goto IL_0809;
				case 17:
					if (sexplosionPointInfo_ != null)
					{
						num = 36;
						continue;
					}
					goto IL_07fe;
				case 32:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivatInfoMsg)(this)).GuestIpId));
					goto IL_025d;
				case 3:
					if (_unknownFields != null)
					{
						num = 38;
						continue;
					}
					break;
				case 7:
					if (assistEffectChangeInfo_ != null)
					{
						num = 24;
						continue;
					}
					goto IL_03a6;
				case 1:
					if (ratingInfo_ != null)
					{
						num = 34;
						continue;
					}
					goto IL_03b1;
				case 26:
					if (((ZoneCultivatInfoMsg)(this)).HasCmdId)
					{
						num = 5;
						continue;
					}
					goto IL_02c3;
				case 15:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatInfoMsg)(this)).StoryRecordFieldInfo))));
					goto IL_0739;
				case 9:
					if (((ZoneCultivatInfoMsg)(this)).HasWatchingIpId)
					{
						num = 20;
						continue;
					}
					goto IL_0787;
				case 23:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_04c8;
				case 33:
					if (storyInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0123;
				case 20:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatInfoMsg)(this)).WatchingIpId));
					goto IL_0787;
				case 0:
					if (((ZoneCultivatInfoMsg)(this)).HasPreviewOpponentMask)
					{
						num = 12;
						continue;
					}
					goto IL_02fa;
				case 41:
					{
						if (storyRecordFieldInfo_ != null)
						{
							num = 15;
							continue;
						}
						goto IL_0739;
					}
					IL_052d:
					num = 8;
					continue;
					IL_03b1:
					num = 11;
					continue;
					IL_0787:
					num = 43;
					continue;
					IL_0739:
					num = 29;
					continue;
					IL_0814:
					num = 41;
					continue;
					IL_076c:
					num = 3;
					continue;
					IL_06da:
					num = 4;
					continue;
					IL_02c3:
					num = 25;
					continue;
					IL_0809:
					num = 16;
					continue;
					IL_06e5:
					num = 35;
					continue;
					IL_07fe:
					num = 18;
					continue;
					IL_02fa:
					num = 26;
					continue;
					IL_03a6:
					num = 21;
					continue;
					IL_0102:
					num = 44;
					continue;
					IL_072e:
					num = 1;
					continue;
					IL_0491:
					num = 9;
					continue;
					IL_0123:
					num = 17;
					continue;
					IL_025d:
					num = 37;
					continue;
					IL_04c8:
					num = 0;
					continue;
					IL_07ce:
					num = 7;
					continue;
					IL_0643:
					num = 6;
					continue;
					IL_05cd:
					num = 33;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_518_default;
			__obf_state_518_51:
				((PlayerCultivateScriptRatingMsg)(((ZoneCultivatInfoMsg)(this)).RatingInfo)).MergeFrom((PlayerCultivateScriptRatingMsg)(((ZoneCultivatInfoMsg)(other)).RatingInfo));
				goto IL_091d;
			__obf_state_518_40:
				((ZoneCultivateStoryRecordFieldInfo)(((ZoneCultivatInfoMsg)(this)).StoryRecordFieldInfo)).MergeFrom((ZoneCultivateStoryRecordFieldInfo)(((ZoneCultivatInfoMsg)(other)).StoryRecordFieldInfo));
				goto IL_0244;
			__obf_state_518_11:
				((ZoneCultivatInfoMsg)(this)).OpponentTeamInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_079f;
			__obf_state_518_13:
				((ZoneCultivatInfoMsg)(this)).Points = (((ZoneCultivatInfoMsg)(other)).Points);
				goto IL_01af;
			__obf_state_518_72:
				if (ratingInfo_ == null)
				{
					goto __obf_state_518_9;
				}
				goto IL_058e;
			__obf_state_518_2:
				if (other.storyRecordFieldInfo_ != null)
				{
					goto __obf_state_518_47;
				}
				goto IL_0244;
			__obf_state_518_19:
				if (other.ratingInfo_ != null)
				{
					goto __obf_state_518_72;
				}
				goto IL_091d;
			__obf_state_518_41:
				((ZoneCultivatInfoMsg)(this)).AssistEffectChangeInfo = (ZoneCultivateAssistEffectChangeInfo)(new ZoneCultivateAssistEffectChangeInfo());
				goto IL_0933;
			__obf_state_518_12:
				if (((ZoneCultivatInfoMsg)(other)).HasCmdId)
				{
					goto __obf_state_518_60;
				}
				goto IL_0928;
			__obf_state_518_0:
				((ZoneCultivateNotifyCharacterInfoMsg)(((ZoneCultivatInfoMsg)(this)).CharacterInfo)).MergeFrom((ZoneCultivateNotifyCharacterInfoMsg)(((ZoneCultivatInfoMsg)(other)).CharacterInfo));
				goto IL_05d4;
			__obf_state_518_69:
				((ZoneCultivateDungeonInfo)(((ZoneCultivatInfoMsg)(this)).DungeonInfo)).MergeFrom((ZoneCultivateDungeonInfo)(((ZoneCultivatInfoMsg)(other)).DungeonInfo));
				goto IL_04fa;
			__obf_state_518_45:
				((ZoneCultivatInfoMsg)(this)).CompetitionInfo = (ZoneCultivateNotifyCompetitionInfo)(new ZoneCultivateNotifyCompetitionInfo());
				goto IL_054a;
			__obf_state_518_61:
				((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(this)).OpponentTeamInfo)).MergeFrom((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(other)).OpponentTeamInfo));
				goto IL_0480;
			__obf_state_518_67:
				((ZoneCultivatInfoMsg)(this)).GuestIpId = (((ZoneCultivatInfoMsg)(other)).GuestIpId);
				goto IL_03ee;
			__obf_state_518_35:
				if (other.assistEffectChangeInfo_ != null)
				{
					goto __obf_state_518_48;
				}
				goto IL_09ea;
			__obf_state_518_63:
				if (other.mercenaryChangeInfo_ != null)
				{
					goto __obf_state_518_10;
				}
				goto IL_048b;
			__obf_state_518_21:
				((ZoneCultivateMercenaryInfo)(((ZoneCultivatInfoMsg)(this)).MercenaryChangeInfo)).MergeFrom((ZoneCultivateMercenaryInfo)(((ZoneCultivatInfoMsg)(other)).MercenaryChangeInfo));
				goto IL_048b;
			__obf_state_518_18:
				((ZoneCultivateAssistEffectChangeInfo)(((ZoneCultivatInfoMsg)(this)).AssistEffectChangeInfo)).MergeFrom((ZoneCultivateAssistEffectChangeInfo)(((ZoneCultivatInfoMsg)(other)).AssistEffectChangeInfo));
				goto IL_09ea;
			__obf_state_518_7:
				((ZoneCultivateNotifyCompetitionInfo)(((ZoneCultivatInfoMsg)(this)).CompetitionInfo)).MergeFrom((ZoneCultivateNotifyCompetitionInfo)(((ZoneCultivatInfoMsg)(other)).CompetitionInfo));
				goto IL_0aa0;
			__obf_state_518_30:
				((ZoneCultivatInfoMsg)(this)).CharacterInfo = (ZoneCultivateNotifyCharacterInfoMsg)(new ZoneCultivateNotifyCharacterInfoMsg());
				goto IL_0555;
			__obf_state_518_64:
				((ZoneCultivatInfoMsg)(this)).MercenaryChangeInfo = (ZoneCultivateMercenaryInfo)(new ZoneCultivateMercenaryInfo());
				goto IL_05a9;
			__obf_state_518_6:
				((ZoneCultivatInfoMsg)(this)).InquiryInfo = (ZoneCultivateInquiryInfo)(new ZoneCultivateInquiryInfo());
				goto IL_0223;
			__obf_state_518_24:
				if (other.sexplosionPointInfo_ != null)
				{
					goto __obf_state_518_5;
				}
				goto IL_040e;
			__obf_state_518_65:
				((AwardNotify)(((ZoneCultivatInfoMsg)(this)).AwardNotify)).MergeFrom((AwardNotify)(((ZoneCultivatInfoMsg)(other)).AwardNotify));
				goto IL_034e;
			__obf_state_518_57:
				((ZoneCultivatInfoMsg)(this)).DayArrangeInfo = (ZoneCultivateDayArrangeInfo)(new ZoneCultivateDayArrangeInfo());
				goto IL_02e8;
			__obf_state_518_22:
				if (other.storyInfo_ != null)
				{
					goto __obf_state_518_36;
				}
				goto IL_0184;
			__obf_state_518_3:
				((ZoneCultivatInfoMsg)(this)).DungeonInfo = (ZoneCultivateDungeonInfo)(new ZoneCultivateDungeonInfo());
				goto IL_05b4;
			__obf_state_518_1:
				if (characterInfo_ == null)
				{
					goto __obf_state_518_30;
				}
				goto IL_0555;
			__obf_state_518_37:
				((ZoneCultivatInfoMsg)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
				goto IL_05f7;
			__obf_state_518_68:
				if (opponentTeamInfo_ == null)
				{
					goto __obf_state_518_11;
				}
				goto IL_079f;
			__obf_state_518_49:
				if (other.inquiryInfo_ != null)
				{
					goto __obf_state_518_32;
				}
				goto IL_09df;
			__obf_state_518_56:
				if (((ZoneCultivatInfoMsg)(other)).HasIsMatchDungeonDefeat)
				{
					goto __obf_state_518_28;
				}
				goto IL_04d0;
			__obf_state_518_48:
				if (assistEffectChangeInfo_ == null)
				{
					goto __obf_state_518_41;
				}
				goto IL_0933;
			__obf_state_518_47:
				if (storyRecordFieldInfo_ == null)
				{
					goto __obf_state_518_25;
				}
				goto IL_099e;
			__obf_state_518_43:
				if (((ZoneCultivatInfoMsg)(other)).HasPreviewOpponentMask)
				{
					goto __obf_state_518_16;
				}
				goto IL_08dd;
			__obf_state_518_4:
				if (awardNotify_ == null)
				{
					goto __obf_state_518_37;
				}
				goto IL_05f7;
			__obf_state_518_52:
				((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(this)).PlayerTeamInfo)).MergeFrom((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(other)).PlayerTeamInfo));
				goto IL_0743;
			__obf_state_518_46:
				((ZoneCultivateDayArrangeInfo)(((ZoneCultivatInfoMsg)(this)).DayArrangeInfo)).MergeFrom((ZoneCultivateDayArrangeInfo)(((ZoneCultivatInfoMsg)(other)).DayArrangeInfo));
				goto IL_0679;
			__obf_state_518_38:
				((ZoneCultivateExplosionPointInfo)(((ZoneCultivatInfoMsg)(this)).SexplosionPointInfo)).MergeFrom((ZoneCultivateExplosionPointInfo)(((ZoneCultivatInfoMsg)(other)).SexplosionPointInfo));
				goto IL_040e;
			__obf_state_518_20:
				if (other.opponentTeamInfo_ != null)
				{
					goto __obf_state_518_68;
				}
				goto IL_0480;
			__obf_state_518_5:
				if (sexplosionPointInfo_ == null)
				{
					goto __obf_state_518_42;
				}
				goto IL_0878;
			__obf_state_518_34:
				if (other.competitionInfo_ != null)
				{
					goto __obf_state_518_53;
				}
				goto IL_0aa0;
			__obf_state_518_50:
				if (other.dayArrangeInfo_ != null)
				{
					goto __obf_state_518_54;
				}
				goto IL_0679;
			__obf_state_518_27:
				((ZoneCultivateNotifyStoryInfo)(((ZoneCultivatInfoMsg)(this)).StoryInfo)).MergeFrom((ZoneCultivateNotifyStoryInfo)(((ZoneCultivatInfoMsg)(other)).StoryInfo));
				goto IL_0184;
			__obf_state_518_8:
				((ZoneCultivatInfoMsg)(this)).Fans = (((ZoneCultivatInfoMsg)(other)).Fans);
				goto IL_0827;
			__obf_state_518_29:
				if (other.dungeonInfo_ != null)
				{
					goto __obf_state_518_66;
				}
				goto IL_04fa;
			__obf_state_518_58:
				if (((ZoneCultivatInfoMsg)(other)).HasWatchingIpId)
				{
					goto __obf_state_518_44;
				}
				goto IL_05df;
			__obf_state_518_53:
				if (competitionInfo_ == null)
				{
					goto __obf_state_518_45;
				}
				goto IL_054a;
			__obf_state_518_28:
				((ZoneCultivatInfoMsg)(this)).IsMatchDungeonDefeat = ((((ZoneCultivatInfoMsg)(other)).IsMatchDungeonDefeat ? ((byte)1) : ((byte)0))) != 0;
				goto IL_04d0;
			__obf_state_518_32:
				if (inquiryInfo_ == null)
				{
					goto __obf_state_518_6;
				}
				goto IL_0223;
			__obf_state_518_31:
				((ZoneCultivatInfoMsg)(this)).StoryInfo = (ZoneCultivateNotifyStoryInfo)(new ZoneCultivateNotifyStoryInfo());
				goto IL_0a7a;
			__obf_state_518_60:
				((ZoneCultivatInfoMsg)(this)).CmdId = (((ZoneCultivatInfoMsg)(other)).CmdId);
				goto IL_0928;
			__obf_state_518_59:
				if (((ZoneCultivatInfoMsg)(other)).HasPoints)
				{
					goto __obf_state_518_13;
				}
				goto IL_01af;
			__obf_state_518_42:
				((ZoneCultivatInfoMsg)(this)).SexplosionPointInfo = (ZoneCultivateExplosionPointInfo)(new ZoneCultivateExplosionPointInfo());
				goto IL_0878;
			__obf_state_518_16:
				((ZoneCultivatInfoMsg)(this)).PreviewOpponentMask = (((ZoneCultivatInfoMsg)(other)).PreviewOpponentMask);
				goto IL_08dd;
			__obf_state_518_23:
				if (playerTeamInfo_ == null)
				{
					goto __obf_state_518_71;
				}
				goto IL_0200;
			__obf_state_518_default:
				if (((ZoneCultivatInfoMsg)(other)).HasFans)
				{
					goto __obf_state_518_8;
				}
				goto IL_0827;
			__obf_state_518_15:
				((ZoneCultivateInquiryInfo)(((ZoneCultivatInfoMsg)(this)).InquiryInfo)).MergeFrom((ZoneCultivateInquiryInfo)(((ZoneCultivatInfoMsg)(other)).InquiryInfo));
				goto IL_09df;
			__obf_state_518_54:
				if (dayArrangeInfo_ == null)
				{
					goto __obf_state_518_57;
				}
				goto IL_02e8;
			__obf_state_518_26:
				if (other.characterInfo_ != null)
				{
					goto __obf_state_518_1;
				}
				goto IL_05d4;
			__obf_state_518_71:
				((ZoneCultivatInfoMsg)(this)).PlayerTeamInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_0200;
			__obf_state_518_66:
				if (dungeonInfo_ == null)
				{
					goto __obf_state_518_3;
				}
				goto IL_05b4;
			__obf_state_518_36:
				if (storyInfo_ == null)
				{
					goto __obf_state_518_31;
				}
				goto IL_0a7a;
			__obf_state_518_70:
				if (other.awardNotify_ != null)
				{
					goto __obf_state_518_4;
				}
				goto IL_034e;
			__obf_state_518_17:
				((ZoneCultivatInfoMsg)(this)).NightHealingIpId = (((ZoneCultivatInfoMsg)(other)).NightHealingIpId);
				goto IL_0774;
			__obf_state_518_10:
				if (mercenaryChangeInfo_ == null)
				{
					goto __obf_state_518_64;
				}
				goto IL_05a9;
			__obf_state_518_44:
				((ZoneCultivatInfoMsg)(this)).WatchingIpId = (((ZoneCultivatInfoMsg)(other)).WatchingIpId);
				goto IL_05df;
			__obf_state_518_55:
				if (((ZoneCultivatInfoMsg)(other)).HasNightHealingIpId)
				{
					goto __obf_state_518_17;
				}
				goto IL_0774;
			__obf_state_518_25:
				((ZoneCultivatInfoMsg)(this)).StoryRecordFieldInfo = (ZoneCultivateStoryRecordFieldInfo)(new ZoneCultivateStoryRecordFieldInfo());
				goto IL_099e;
			__obf_state_518_9:
				((ZoneCultivatInfoMsg)(this)).RatingInfo = (PlayerCultivateScriptRatingMsg)(new PlayerCultivateScriptRatingMsg());
				goto IL_058e;
			__obf_state_518_14:
				if (((ZoneCultivatInfoMsg)(other)).HasGuestIpId)
				{
					goto __obf_state_518_67;
				}
				goto IL_03ee;
			__obf_state_518_62:
				if (other.playerTeamInfo_ != null)
				{
					goto __obf_state_518_23;
				}
				goto IL_0743;
			__obf_state_518_39:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_048b:
				goto __obf_state_518_35;
			IL_0774:
				goto __obf_state_518_56;
			IL_079f:
				goto __obf_state_518_61;
			IL_09ea:
				goto __obf_state_518_49;
			IL_03ee:
				goto __obf_state_518_50;
			IL_0480:
				goto __obf_state_518_62;
			IL_0200:
				goto __obf_state_518_52;
			IL_054a:
				goto __obf_state_518_7;
			IL_0a7a:
				goto __obf_state_518_27;
			IL_04fa:
				goto __obf_state_518_22;
			IL_05df:
				goto __obf_state_518_55;
			IL_05d4:
				goto __obf_state_518_34;
			IL_0827:
				goto __obf_state_518_59;
			IL_0928:
				goto __obf_state_518_26;
			IL_0878:
				goto __obf_state_518_38;
			IL_0679:
				goto __obf_state_518_39;
			IL_0743:
				goto __obf_state_518_19;
			IL_0933:
				goto __obf_state_518_18;
			IL_08dd:
				goto __obf_state_518_12;
			IL_0244:
				goto __obf_state_518_14;
			IL_099e:
				goto __obf_state_518_40;
			IL_04d0:
				goto __obf_state_518_43;
			IL_09df:
				goto __obf_state_518_70;
			IL_091d:
				goto __obf_state_518_29;
			IL_05f7:
				goto __obf_state_518_65;
			IL_058e:
				goto __obf_state_518_51;
			IL_05b4:
				goto __obf_state_518_69;
			IL_0184:
				goto __obf_state_518_24;
			IL_02e8:
				goto __obf_state_518_46;
			IL_034e:
				goto __obf_state_518_2;
			IL_01af:
				goto __obf_state_518_58;
			IL_040e:
				goto __obf_state_518_63;
			IL_0223:
				goto __obf_state_518_15;
			IL_05a9:
				goto __obf_state_518_21;
			IL_0555:
				goto __obf_state_518_0;
			IL_0aa0:
				goto __obf_state_518_20;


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
				int num = 54;
				while (true)
				{
					switch (num)
					{
					case 48:
						((ZoneCultivatInfoMsg)(this)).CmdId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 43:
						((ZoneCultivatInfoMsg)(this)).DungeonInfo = (ZoneCultivateDungeonInfo)(new ZoneCultivateDungeonInfo());
						goto IL_0325;
					case 62:
						if (dungeonInfo_ == null)
						{
							num = 43;
							continue;
						}
						goto IL_0325;
					case 19:
						if (num2 != (uint)56)
						{
							goto IL_0a3b;
						}
						num = 56;
						continue;
					case 22:
						num = ((num2 != (uint)(122)) ? 40 : 2);
						continue;
					case 34:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).StoryInfo));
						break;
					case 73:
						if (storyInfo_ == null)
						{
							num = 31;
							continue;
						}
						goto IL_09a6;
					case 21:
						if (assistEffectChangeInfo_ == null)
						{
							num = 30;
							continue;
						}
						goto IL_03b8;
					case 9:
						num = ((num2 == (uint)8) ? 13 : 32);
						continue;
					case 53:
						((ZoneCultivatInfoMsg)(this)).OpponentTeamInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_023a;
					case 55:
						num = ((num2 > (uint)170) ? 69 : 29);
						continue;
					case 60:
						if (num2 != (uint)(114))
						{
							goto IL_0a3b;
						}
						num = 4;
						continue;
					case 56:
						((ZoneCultivatInfoMsg)(this)).IsMatchDungeonDefeat = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 23:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).MercenaryChangeInfo));
						break;
					case 37:
						if (inquiryInfo_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_0b7a;
					case 66:
						num = ((num2 <= (uint)90) ? 11 : 80);
						continue;
					case 17:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).CharacterInfo));
						break;
					case 24:
						if (awardNotify_ == null)
						{
							num = 20;
							continue;
						}
						goto IL_03ad;
					case 63:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).RatingInfo));
						break;
					case 67:
						num = ((num2 <= (uint)16) ? 9 : 27);
						continue;
					case 64:
						((ZoneCultivatInfoMsg)(this)).DayArrangeInfo = (ZoneCultivateDayArrangeInfo)(new ZoneCultivateDayArrangeInfo());
						goto IL_083d;
					case 11:
						num = ((num2 != (uint)64) ? 18 : 77);
						continue;
					case 59:
						if (num2 != (uint)170)
						{
							goto IL_0a3b;
						}
						num = 25;
						continue;
					case 33:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).PlayerTeamInfo));
						break;
					case 0:
						num = ((num2 != (uint)106) ? 60 : 42);
						continue;
					case 1:
						num = ((num2 != (uint)186) ? 74 : 37);
						continue;
					case 39:
						num = ((num2 == (uint)(0x17CF41DD ^ 399458647)) ? 73 : 38);
						continue;
					case 68:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).DungeonInfo));
						break;
					case 35:
						if (num2 == (uint)90)
						{
							num = 41;
							continue;
						}
						goto IL_0a3b;
					case 41:
						if (characterInfo_ == null)
						{
							num = 16;
							continue;
						}
						goto IL_04d9;
					case 45:
						((ZoneCultivatInfoMsg)(this)).MercenaryChangeInfo = (ZoneCultivateMercenaryInfo)(new ZoneCultivateMercenaryInfo());
						goto IL_075d;
					case 61:
						num = ((num2 == (uint)(210)) ? 70 : 50);
						continue;
					case 44:
						((ZoneCultivatInfoMsg)(this)).NightHealingIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (competitionInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0a94;
					case 18:
						num = ((num2 != (uint)72) ? 35 : 48);
						continue;
					case 69:
						num = ((num2 <= (uint)202) ? 51 : 61);
						continue;
					case 50:
						num = ((num2 == (uint)(216)) ? 76 : 47);
						continue;
					case 2:
						if (ratingInfo_ == null)
						{
							num = 71;
							continue;
						}
						goto IL_0807;
					case 31:
						((ZoneCultivatInfoMsg)(this)).StoryInfo = (ZoneCultivateNotifyStoryInfo)(new ZoneCultivateNotifyStoryInfo());
						goto IL_09a6;
					case 65:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).SexplosionPointInfo));
						break;
					case 49:
						if (dayArrangeInfo_ == null)
						{
							num = 64;
							continue;
						}
						goto IL_083d;
					case 57:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 26:
						if (sexplosionPointInfo_ == null)
						{
							num = 36;
							continue;
						}
						goto IL_0527;
					case 36:
						((ZoneCultivatInfoMsg)(this)).SexplosionPointInfo = (ZoneCultivateExplosionPointInfo)(new ZoneCultivateExplosionPointInfo());
						goto IL_0527;
					case 6:
						((ZoneCultivatInfoMsg)(this)).PlayerTeamInfo = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_09d2;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).InquiryInfo));
						break;
					case 75:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).DayArrangeInfo));
						break;
					case 46:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).StoryRecordFieldInfo));
						break;
					case 20:
						((ZoneCultivatInfoMsg)(this)).AwardNotify = (AwardNotify)(new AwardNotify());
						goto IL_03ad;
					case 72:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 19 : 44);
						continue;
					case 58:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).CompetitionInfo));
						break;
					case 79:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).AssistEffectChangeInfo));
						break;
					case 47:
						if (num2 != (uint)ExprUtility.Add((460106741), (-460106515)))
						{
							goto IL_0a3b;
						}
						num = 49;
						continue;
					case 51:
						num = ((num2 == (uint)(178)) ? 21 : 1);
						continue;
					case 70:
						if (storyRecordFieldInfo_ == null)
						{
							num = 15;
							continue;
						}
						goto IL_0165;
					case 27:
						num = ((num2 == (uint)(40)) ? 10 : 72);
						continue;
					case 80:
						num = ((num2 == (uint)98) ? 8 : 0);
						continue;
					case 10:
						((ZoneCultivatInfoMsg)(this)).WatchingIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 38:
						num = ((num2 == (uint)ExprUtility.Add((1493720069), (-1493719923))) ? 26 : 59);
						continue;
					default:
						num = ((num2 <= (uint)(114)) ? 7 : 55);
						continue;
					case 74:
						if (num2 == (uint)202)
						{
							num = 24;
							continue;
						}
						goto IL_0a3b;
					case 15:
						((ZoneCultivatInfoMsg)(this)).StoryRecordFieldInfo = (ZoneCultivateStoryRecordFieldInfo)(new ZoneCultivateStoryRecordFieldInfo());
						goto IL_0165;
					case 13:
						((ZoneCultivatInfoMsg)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneCultivatInfoMsg)(this)).CompetitionInfo = (ZoneCultivateNotifyCompetitionInfo)(new ZoneCultivateNotifyCompetitionInfo());
						goto IL_0a94;
					case 30:
						((ZoneCultivatInfoMsg)(this)).AssistEffectChangeInfo = (ZoneCultivateAssistEffectChangeInfo)(new ZoneCultivateAssistEffectChangeInfo());
						goto IL_03b8;
					case 40:
						if (num2 == (uint)ExprUtility.Multiply((-846042475), (-2037088262)))
						{
							num = 62;
							continue;
						}
						goto IL_0a3b;
					case 16:
						((ZoneCultivatInfoMsg)(this)).CharacterInfo = (ZoneCultivateNotifyCharacterInfoMsg)(new ZoneCultivateNotifyCharacterInfoMsg());
						goto IL_04d9;
					case 29:
						num = ((num2 > (uint)ExprUtility.Multiply((-846042475), (-2037088262))) ? 39 : 22);
						continue;
					case 7:
						num = ((num2 <= (uint)56) ? 67 : 66);
						continue;
					case 14:
						((ZoneCultivatInfoMsg)(this)).InquiryInfo = (ZoneCultivateInquiryInfo)(new ZoneCultivateInquiryInfo());
						goto IL_0b7a;
					case 52:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).OpponentTeamInfo));
						break;
					case 78:
						((ZoneCultivatInfoMsg)(this)).Points = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatInfoMsg)(this)).AwardNotify));
						break;
					case 42:
						if (opponentTeamInfo_ == null)
						{
							num = 53;
							continue;
						}
						goto IL_023a;
					case 4:
						if (playerTeamInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_09d2;
					case 76:
						((ZoneCultivatInfoMsg)(this)).GuestIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 71:
						((ZoneCultivatInfoMsg)(this)).RatingInfo = (PlayerCultivateScriptRatingMsg)(new PlayerCultivateScriptRatingMsg());
						goto IL_0807;
					case 25:
						if (mercenaryChangeInfo_ == null)
						{
							num = 45;
							continue;
						}
						goto IL_075d;
					case 54:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 28;
							continue;
						}
						return;
					case 77:
						((ZoneCultivatInfoMsg)(this)).PreviewOpponentMask = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						{
							if (num2 != (uint)16)
							{
								goto IL_0a3b;
							}
							num = 78;
							continue;
						}
						IL_04d9:
						num = 17;
						continue;
						IL_023a:
						num = 52;
						continue;
						IL_0a3b:
						num = 57;
						continue;
						IL_0165:
						num = 46;
						continue;
						IL_083d:
						num = 75;
						continue;
						IL_0325:
						num = 68;
						continue;
						IL_03b8:
						num = 79;
						continue;
						IL_09d2:
						num = 33;
						continue;
						IL_0527:
						num = 65;
						continue;
						IL_03ad:
						num = 12;
						continue;
						IL_0807:
						num = 63;
						continue;
						IL_09a6:
						num = 34;
						continue;
						IL_0b7a:
						num = 5;
						continue;
						IL_0a94:
						num = 58;
						continue;
						IL_075d:
						num = 23;
						continue;
					}
					break;
				}
			}
		}
	}
}
