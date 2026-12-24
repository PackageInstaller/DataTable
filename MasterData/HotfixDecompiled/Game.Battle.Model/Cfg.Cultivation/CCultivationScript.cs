namespace Cfg.Cultivation
{
	public sealed class CCultivationScript : IMessage<CCultivationScript>, IMessage, IEquatable<CCultivationScript>, IDeepCloneable<CCultivationScript>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationScript> _parser = new MessageParser<CCultivationScript>(() => new CCultivationScript());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int TypeFieldNumber = 2;

		private EScriptType type_;

		public const int CompetitionTypeFieldNumber = 3;

		private ECompetitionType competitionType_;

		public const int NameFieldNumber = 4;

		private int name_;

		public const int DescFieldNumber = 5;

		private int desc_;

		public const int VisiableFieldNumber = 6;

		private int visiable_;

		public const int OrderFieldNumber = 7;

		private int order_;

		public const int DurationFieldNumber = 8;

		private int duration_;

		public const int BoardFieldNumber = 9;

		private static readonly FieldCodec<int> _repeated_board_codec = FieldCodec.ForInt32(((uint)ExprUtility.Xor((568831901), (568831959))));

		private readonly RepeatedField<int> board_ = new RepeatedField<int>();

		public const int UnlockBoardFieldNumber = 10;

		private static readonly FieldCodec<int> _repeated_unlockBoard_codec = FieldCodec.ForInt32(((uint)82));

		private readonly RepeatedField<int> unlockBoard_ = new RepeatedField<int>();

		public const int AllowChessCardFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_allowChessCard_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> allowChessCard_ = new RepeatedField<int>();

		public const int UnlockChessCardFieldNumber = 12;

		private static readonly FieldCodec<int> _repeated_unlockChessCard_codec = FieldCodec.ForInt32(((uint)98));

		private readonly RepeatedField<int> unlockChessCard_ = new RepeatedField<int>();

		public const int CommonOverPressureLogicIDFieldNumber = 13;

		private static readonly FieldCodec<int> _repeated_commonOverPressureLogicID_codec = FieldCodec.ForInt32(((uint)106));

		private readonly RepeatedField<int> commonOverPressureLogicID_ = new RepeatedField<int>();

		public const int StoryStartLogicIDFieldNumber = 14;

		private int storyStartLogicID_;

		public const int BanLogicIDFieldNumber = 15;

		private int banLogicID_;

		public const int CostItemIDFieldNumber = 16;

		private int costItemID_;

		public const int PowerCostFieldNumber = 17;

		private int powerCost_;

		public const int FlavorStoryTextFieldNumber = 18;

		private int flavorStoryText_;

		public const int RetryTimeFieldNumber = 19;

		private int retryTime_;

		public const int TaskLogicTypeFieldNumber = 20;

		private int taskLogicType_;

		public const int ScriptUnlockTaskListFieldNumber = 21;

		private static readonly FieldCodec<ScriptUnlockTask> _repeated_scriptUnlockTaskList_codec = FieldCodec.ForMessage(((uint)170), (MessageParser<Cfg.Cultivation.ScriptUnlockTask>)(Cfg.Cultivation.ScriptUnlockTask.Parser));

		private readonly RepeatedField<ScriptUnlockTask> scriptUnlockTaskList_ = new RepeatedField<ScriptUnlockTask>();

		public const int ScriptUnlockTaskIDFieldNumber = 22;

		private int scriptUnlockTaskID_;

		public const int AchievementListFieldNumber = 23;

		private static readonly FieldCodec<int> _repeated_achievementList_codec = FieldCodec.ForInt32(((uint)186));

		private readonly RepeatedField<int> achievementList_ = new RepeatedField<int>();

		public const int ScriptResultListFieldNumber = 24;

		private static readonly FieldCodec<ScriptResultCfg> _repeated_scriptResultList_codec = FieldCodec.ForMessage(((uint)(194)), (MessageParser<Cfg.Cultivation.ScriptResultCfg>)(Cfg.Cultivation.ScriptResultCfg.Parser));

		private readonly RepeatedField<ScriptResultCfg> scriptResultList_ = new RepeatedField<ScriptResultCfg>();

		public const int ScriptSettleWinImageListFieldNumber = 25;

		private static readonly FieldCodec<StoryScriptSettleWinCfg> _repeated_scriptSettleWinImageList_codec = FieldCodec.ForMessage(((uint)202), (MessageParser<Cfg.Cultivation.StoryScriptSettleWinCfg>)(Cfg.Cultivation.StoryScriptSettleWinCfg.Parser));

		private readonly RepeatedField<StoryScriptSettleWinCfg> scriptSettleWinImageList_ = new RepeatedField<StoryScriptSettleWinCfg>();

		public const int ScriptSettleLoseImageFieldNumber = 26;

		private string scriptSettleLoseImage_ = "";

		public const int InviteLogicIDFieldNumber = 27;

		private int inviteLogicID_;

		public const int SpecialOverPressureLogicIDFieldNumber = 28;

		private int specialOverPressureLogicID_;

		public const int ScriptCardPicFieldNumber = 29;

		private string scriptCardPic_ = "";

		public const int TeamPresetIDFieldNumber = 30;

		private int teamPresetID_;

		public const int GrandSlamDanceScoreFieldNumber = 31;

		private int grandSlamDanceScore_;

		public const int GrandSlamDanceSameLeaderCntFieldNumber = 32;

		private int grandSlamDanceSameLeaderCnt_;

		public const int PromotionFailLogicIDFieldNumber = 33;

		private int promotionFailLogicID_;

		public const int InvestigationPlotCompletedNumFieldNumber = 34;

		private int investigationPlotCompletedNum_;

		public const int GrandSlamDanceSameTeamCntFieldNumber = 35;

		private int grandSlamDanceSameTeamCnt_;

		public const int MemoryCardScriptIDFieldNumber = 36;

		private static readonly FieldCodec<int> _repeated_memoryCardScriptID_codec = FieldCodec.ForInt32(((uint)(290)));

		private readonly RepeatedField<int> memoryCardScriptID_ = new RepeatedField<int>();

		public const int MaxMemoryCardNumFieldNumber = 37;

		private int maxMemoryCardNum_;

		public const int ScriptCommissionUnlockTaskListFieldNumber = 38;

		private static readonly FieldCodec<ScriptUnlockTask> _repeated_scriptCommissionUnlockTaskList_codec = FieldCodec.ForMessage(((uint)(306)), (MessageParser<Cfg.Cultivation.ScriptUnlockTask>)(Cfg.Cultivation.ScriptUnlockTask.Parser));

		private readonly RepeatedField<ScriptUnlockTask> scriptCommissionUnlockTaskList_ = new RepeatedField<ScriptUnlockTask>();

		public const int BaseLiveCharacterCountLimitFieldNumber = 42;

		private int baseLiveCharacterCountLimit_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[37];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationScript.Descriptor;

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
		public EScriptType Type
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
		public ECompetitionType CompetitionType
		{
			get
			{
				return competitionType_;
			}
			set
			{
				competitionType_ = value;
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
		public int Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Visiable
		{
			get
			{
				return visiable_;
			}
			set
			{
				visiable_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Order
		{
			get
			{
				return order_;
			}
			set
			{
				order_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Duration
		{
			get
			{
				return duration_;
			}
			set
			{
				duration_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> Board => board_;

		[DebuggerNonUserCode]
		public RepeatedField<int> UnlockBoard => unlockBoard_;

		[DebuggerNonUserCode]
		public RepeatedField<int> AllowChessCard => allowChessCard_;

		[DebuggerNonUserCode]
		public RepeatedField<int> UnlockChessCard => unlockChessCard_;

		[DebuggerNonUserCode]
		public RepeatedField<int> CommonOverPressureLogicID => commonOverPressureLogicID_;

		[DebuggerNonUserCode]
		public int StoryStartLogicID
		{
			get
			{
				return storyStartLogicID_;
			}
			set
			{
				storyStartLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BanLogicID
		{
			get
			{
				return banLogicID_;
			}
			set
			{
				banLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CostItemID
		{
			get
			{
				return costItemID_;
			}
			set
			{
				costItemID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PowerCost
		{
			get
			{
				return powerCost_;
			}
			set
			{
				powerCost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FlavorStoryText
		{
			get
			{
				return flavorStoryText_;
			}
			set
			{
				flavorStoryText_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RetryTime
		{
			get
			{
				return retryTime_;
			}
			set
			{
				retryTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TaskLogicType
		{
			get
			{
				return taskLogicType_;
			}
			set
			{
				taskLogicType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ScriptUnlockTask> ScriptUnlockTaskList => scriptUnlockTaskList_;

		[DebuggerNonUserCode]
		public int ScriptUnlockTaskID
		{
			get
			{
				return scriptUnlockTaskID_;
			}
			set
			{
				scriptUnlockTaskID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> AchievementList => achievementList_;

		[DebuggerNonUserCode]
		public RepeatedField<ScriptResultCfg> ScriptResultList => scriptResultList_;

		[DebuggerNonUserCode]
		public RepeatedField<StoryScriptSettleWinCfg> ScriptSettleWinImageList => scriptSettleWinImageList_;

		[DebuggerNonUserCode]
		public string ScriptSettleLoseImage
		{
			get
			{
				return scriptSettleLoseImage_;
			}
			set
			{
				scriptSettleLoseImage_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int InviteLogicID
		{
			get
			{
				return inviteLogicID_;
			}
			set
			{
				inviteLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SpecialOverPressureLogicID
		{
			get
			{
				return specialOverPressureLogicID_;
			}
			set
			{
				specialOverPressureLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string ScriptCardPic
		{
			get
			{
				return scriptCardPic_;
			}
			set
			{
				scriptCardPic_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int TeamPresetID
		{
			get
			{
				return teamPresetID_;
			}
			set
			{
				teamPresetID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GrandSlamDanceScore
		{
			get
			{
				return grandSlamDanceScore_;
			}
			set
			{
				grandSlamDanceScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GrandSlamDanceSameLeaderCnt
		{
			get
			{
				return grandSlamDanceSameLeaderCnt_;
			}
			set
			{
				grandSlamDanceSameLeaderCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PromotionFailLogicID
		{
			get
			{
				return promotionFailLogicID_;
			}
			set
			{
				promotionFailLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InvestigationPlotCompletedNum
		{
			get
			{
				return investigationPlotCompletedNum_;
			}
			set
			{
				investigationPlotCompletedNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GrandSlamDanceSameTeamCnt
		{
			get
			{
				return grandSlamDanceSameTeamCnt_;
			}
			set
			{
				grandSlamDanceSameTeamCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> MemoryCardScriptID => memoryCardScriptID_;

		[DebuggerNonUserCode]
		public int MaxMemoryCardNum
		{
			get
			{
				return maxMemoryCardNum_;
			}
			set
			{
				maxMemoryCardNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ScriptUnlockTask> ScriptCommissionUnlockTaskList => scriptCommissionUnlockTaskList_;

		[DebuggerNonUserCode]
		public int BaseLiveCharacterCountLimit
		{
			get
			{
				return baseLiveCharacterCountLimit_;
			}
			set
			{
				baseLiveCharacterCountLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationScript()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationScript(CCultivationScript other)
			: this()
		{
			iD_ = other.iD_;
			type_ = other.type_;
			competitionType_ = other.competitionType_;
			name_ = other.name_;
			desc_ = other.desc_;
			visiable_ = other.visiable_;
			order_ = other.order_;
			duration_ = other.duration_;
			board_ = ((RepeatedField<int>)(other.board_)).Clone();
			unlockBoard_ = ((RepeatedField<int>)(other.unlockBoard_)).Clone();
			allowChessCard_ = ((RepeatedField<int>)(other.allowChessCard_)).Clone();
			unlockChessCard_ = ((RepeatedField<int>)(other.unlockChessCard_)).Clone();
			commonOverPressureLogicID_ = ((RepeatedField<int>)(other.commonOverPressureLogicID_)).Clone();
			storyStartLogicID_ = other.storyStartLogicID_;
			banLogicID_ = other.banLogicID_;
			costItemID_ = other.costItemID_;
			powerCost_ = other.powerCost_;
			flavorStoryText_ = other.flavorStoryText_;
			retryTime_ = other.retryTime_;
			taskLogicType_ = other.taskLogicType_;
			scriptUnlockTaskList_ = ((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(other.scriptUnlockTaskList_)).Clone();
			scriptUnlockTaskID_ = other.scriptUnlockTaskID_;
			achievementList_ = ((RepeatedField<int>)(other.achievementList_)).Clone();
			scriptResultList_ = ((RepeatedField<Cfg.Cultivation.ScriptResultCfg>)(other.scriptResultList_)).Clone();
			scriptSettleWinImageList_ = ((RepeatedField<Cfg.Cultivation.StoryScriptSettleWinCfg>)(other.scriptSettleWinImageList_)).Clone();
			scriptSettleLoseImage_ = other.scriptSettleLoseImage_;
			inviteLogicID_ = other.inviteLogicID_;
			specialOverPressureLogicID_ = other.specialOverPressureLogicID_;
			scriptCardPic_ = other.scriptCardPic_;
			teamPresetID_ = other.teamPresetID_;
			grandSlamDanceScore_ = other.grandSlamDanceScore_;
			grandSlamDanceSameLeaderCnt_ = other.grandSlamDanceSameLeaderCnt_;
			promotionFailLogicID_ = other.promotionFailLogicID_;
			investigationPlotCompletedNum_ = other.investigationPlotCompletedNum_;
			grandSlamDanceSameTeamCnt_ = other.grandSlamDanceSameTeamCnt_;
			memoryCardScriptID_ = ((RepeatedField<int>)(other.memoryCardScriptID_)).Clone();
			maxMemoryCardNum_ = other.maxMemoryCardNum_;
			scriptCommissionUnlockTaskList_ = ((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(other.scriptCommissionUnlockTaskList_)).Clone();
			baseLiveCharacterCountLimit_ = other.baseLiveCharacterCountLimit_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationScript Clone()
		{
			return new CCultivationScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationScript)(this)).Equals((Cfg.Cultivation.CCultivationScript)(other as CCultivationScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationScript other)
		{
			int num = ((other != null) ? 20 : 74);
			while (true)
			{
				switch (num)
				{
				case 25:
					return (byte)(0) != 0;
				case 50:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
					num = ((!(((Cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage != ((Cfg.Cultivation.CCultivationScript)(other)).ScriptSettleLoseImage)) ? 1 : 24);
					break;
				case 70:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).RetryTime == ((Cfg.Cultivation.CCultivationScript)(other)).RetryTime) ? 17 : 58);
					break;
				case 6:
					return (byte)(0) != 0;
				case 53:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 81:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 30:
					return (byte)(0) != 0;
				case 42:
					return (byte)(0) != 0;
				case 55:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 60:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 57:
					num = ((!((RepeatedField<Cfg.Cultivation.ScriptResultCfg>)(scriptResultList_)).Equals((RepeatedField<Cfg.Cultivation.ScriptResultCfg>)(other.scriptResultList_))) ? 34 : 9);
					break;
				case 9:
					num = ((!((RepeatedField<Cfg.Cultivation.StoryScriptSettleWinCfg>)(scriptSettleWinImageList_)).Equals((RepeatedField<Cfg.Cultivation.StoryScriptSettleWinCfg>)(other.scriptSettleWinImageList_))) ? 33 : 26);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 28:
					num = (((RepeatedField<int>)(board_)).Equals((RepeatedField<int>)(other.board_)) ? 27 : 12);
					break;
				case 17:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).TaskLogicType != ((Cfg.Cultivation.CCultivationScript)(other)).TaskLogicType) ? 55 : 47);
					break;
				case 22:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).TeamPresetID != ((Cfg.Cultivation.CCultivationScript)(other)).TeamPresetID) ? 31 : 52);
					break;
				case 2:
					return (byte)(0) != 0;
				case 46:
					return (byte)(0) != 0;
				case 80:
					num = ((!((RepeatedField<int>)(memoryCardScriptID_)).Equals((RepeatedField<int>)(other.memoryCardScriptID_))) ? 23 : 39);
					break;
				case 33:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 41:
					return (byte)(1) != 0;
				case 73:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 43:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).Type == ((Cfg.Cultivation.CCultivationScript)(other)).Type) ? 15 : 38);
					break;
				case 0:
					return (byte)(0) != 0;
				case 63:
					num = (((RepeatedField<int>)(allowChessCard_)).Equals((RepeatedField<int>)(other.allowChessCard_)) ? 40 : 60);
					break;
				case 59:
					return (byte)(0) != 0;
				case 65:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).Name != ((Cfg.Cultivation.CCultivationScript)(other)).Name) ? 0 : 61);
					break;
				case 69:
					return (byte)(0) != 0;
				case 31:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).Visiable != ((Cfg.Cultivation.CCultivationScript)(other)).Visiable) ? 6 : 13);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).CostItemID != ((Cfg.Cultivation.CCultivationScript)(other)).CostItemID) ? 50 : 67);
					break;
				case 32:
					return (byte)(0) != 0;
				case 38:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).CompetitionType != ((Cfg.Cultivation.CCultivationScript)(other)).CompetitionType) ? 42 : 65);
					break;
				case 45:
					return (byte)(0) != 0;
				case 47:
					num = (((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(scriptUnlockTaskList_)).Equals((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(other.scriptUnlockTaskList_)) ? 19 : 54);
					break;
				case 14:
					return (byte)(0) != 0;
				case 58:
					return (byte)(0) != 0;
				case 27:
					num = ((!((RepeatedField<int>)(unlockBoard_)).Equals((RepeatedField<int>)(other.unlockBoard_))) ? 59 : 63);
					break;
				case 62:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = (((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(scriptCommissionUnlockTaskList_)).Equals((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(other.scriptCommissionUnlockTaskList_)) ? 77 : 14);
					break;
				case 13:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).Order == ((Cfg.Cultivation.CCultivationScript)(other)).Order) ? 64 : 35);
					break;
				case 23:
					return (byte)(0) != 0;
				case 19:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID != ((Cfg.Cultivation.CCultivationScript)(other)).ScriptUnlockTaskID) ? 8 : 75);
					break;
				case 5:
					return (byte)(0) != 0;
				case 72:
					return (byte)(0) != 0;
				case 44:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).BanLogicID == ((Cfg.Cultivation.CCultivationScript)(other)).BanLogicID) ? 4 : 5);
					break;
				case 64:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).Duration != ((Cfg.Cultivation.CCultivationScript)(other)).Duration) ? 72 : 28);
					break;
				case 48:
					return (byte)(0) != 0;
				case 77:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).BaseLiveCharacterCountLimit == ((Cfg.Cultivation.CCultivationScript)(other)).BaseLiveCharacterCountLimit) ? 29 : 25);
					break;
				case 34:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					num = ((other == this) ? 41 : 36);
					break;
				case 49:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt != ((Cfg.Cultivation.CCultivationScript)(other)).GrandSlamDanceSameTeamCnt) ? 71 : 80);
					break;
				case 51:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 36:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).ID == ((Cfg.Cultivation.CCultivationScript)(other)).ID) ? 43 : 81);
					break;
				case 76:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).InvestigationPlotCompletedNum == ((Cfg.Cultivation.CCultivationScript)(other)).InvestigationPlotCompletedNum) ? 49 : 48);
					break;
				case 75:
					num = (((RepeatedField<int>)(achievementList_)).Equals((RepeatedField<int>)(other.achievementList_)) ? 57 : 30);
					break;
				case 52:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceScore != ((Cfg.Cultivation.CCultivationScript)(other)).GrandSlamDanceScore) ? 46 : 78);
					break;
				case 39:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum == ((Cfg.Cultivation.CCultivationScript)(other)).MaxMemoryCardNum) ? 16 : 32);
					break;
				case 61:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).Desc != ((Cfg.Cultivation.CCultivationScript)(other)).Desc) ? 56 : 7);
					break;
				case 67:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).PowerCost != ((Cfg.Cultivation.CCultivationScript)(other)).PowerCost) ? 51 : 37);
					break;
				case 35:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).InviteLogicID == ((Cfg.Cultivation.CCultivationScript)(other)).InviteLogicID) ? 3 : 2);
					break;
				case 71:
					return (byte)(0) != 0;
				case 40:
					num = (((RepeatedField<int>)(unlockChessCard_)).Equals((RepeatedField<int>)(other.unlockChessCard_)) ? 21 : 73);
					break;
				case 3:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).SpecialOverPressureLogicID == ((Cfg.Cultivation.CCultivationScript)(other)).SpecialOverPressureLogicID) ? 68 : 62);
					break;
				case 37:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText == ((Cfg.Cultivation.CCultivationScript)(other)).FlavorStoryText) ? 70 : 53);
					break;
				case 21:
					num = ((!((RepeatedField<int>)(commonOverPressureLogicID_)).Equals((RepeatedField<int>)(other.commonOverPressureLogicID_))) ? 45 : 18);
					break;
				case 56:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 79:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).PromotionFailLogicID == ((Cfg.Cultivation.CCultivationScript)(other)).PromotionFailLogicID) ? 76 : 69);
					break;
				case 18:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).StoryStartLogicID != ((Cfg.Cultivation.CCultivationScript)(other)).StoryStartLogicID) ? 66 : 44);
					break;
				case 68:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic != ((Cfg.Cultivation.CCultivationScript)(other)).ScriptCardPic) ? 11 : 22);
					break;
				case 78:
					num = ((((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt != ((Cfg.Cultivation.CCultivationScript)(other)).GrandSlamDanceSameLeaderCnt) ? 10 : 79);
					break;
				case 66:
					return (byte)(0) != 0;
				case 54:
					return (byte)(0) != 0;
				case 29:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 53:
					if (((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt != 0)
					{
						num = 45;
						continue;
					}
					goto IL_061a;
				case 30:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Order != 0)
					{
						num = 56;
						continue;
					}
					goto IL_0668;
				case 31:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).Duration.GetHashCode();
					goto IL_013d;
				case 36:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).InvestigationPlotCompletedNum.GetHashCode();
					goto IL_06dd;
				case 39:
					num2 = ExprUtility.Xor((num2), (achievementList_.GetHashCode()));
					num2 ^= scriptResultList_.GetHashCode();
					num2 ^= scriptSettleWinImageList_.GetHashCode();
					if (((Cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage.Length != 0)
					{
						num = 34;
						continue;
					}
					goto IL_04f7;
				case 26:
					if (((Cfg.Cultivation.CCultivationScript)(this)).InviteLogicID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0194;
				case 38:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 25:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).TeamPresetID.GetHashCode();
					goto IL_0110;
				case 47:
					if (((Cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText != 0)
					{
						num = 41;
						continue;
					}
					goto IL_0674;
				case 29:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Type != EScriptType.Cultivation)
					{
						num = 35;
						continue;
					}
					goto IL_08d5;
				case 0:
					if (((Cfg.Cultivation.CCultivationScript)(this)).RetryTime != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0223;
				case 21:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Desc != 0)
					{
						num = 2;
						continue;
					}
					goto IL_07c1;
				case 35:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).Type.GetHashCode();
					goto IL_08d5;
				case 8:
					num2 ^= memoryCardScriptID_.GetHashCode();
					if (((Cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum != 0)
					{
						num = 40;
						continue;
					}
					goto IL_060e;
				case 5:
					num2 = ExprUtility.Xor((num2), (board_.GetHashCode()));
					num2 ^= unlockBoard_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (allowChessCard_.GetHashCode()));
					num2 ^= unlockChessCard_.GetHashCode();
					num2 ^= commonOverPressureLogicID_.GetHashCode();
					if (((Cfg.Cultivation.CCultivationScript)(this)).StoryStartLogicID != 0)
					{
						num = 43;
						continue;
					}
					goto IL_04d6;
				case 41:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText.GetHashCode()));
					goto IL_0674;
				case 22:
					if (((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceScore != 0)
					{
						num = 1;
						continue;
					}
					goto IL_098c;
				case 7:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).TaskLogicType.GetHashCode();
					goto IL_0217;
				case 51:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic.GetHashCode()));
					goto IL_01ff;
				case 52:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).CostItemID.GetHashCode();
					goto IL_02d2;
				case 13:
					if (((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0896;
				case 23:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Duration != 0)
					{
						num = 31;
						continue;
					}
					goto IL_013d;
				case 1:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceScore.GetHashCode();
					goto IL_098c;
				case 43:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScript)(this)).StoryStartLogicID.GetHashCode()));
					goto IL_04d6;
				case 32:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).BanLogicID.GetHashCode();
					goto IL_07d9;
				case 12:
					if (((Cfg.Cultivation.CCultivationScript)(this)).TaskLogicType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0217;
				case 9:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).ID.GetHashCode();
					goto IL_09b3;
				case 46:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).SpecialOverPressureLogicID.GetHashCode();
					goto IL_0923;
				case 28:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Visiable != 0)
					{
						num = 27;
						continue;
					}
					goto IL_090b;
				case 40:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum.GetHashCode()));
					goto IL_060e;
				case 16:
					if (((Cfg.Cultivation.CCultivationScript)(this)).CompetitionType != ECompetitionType.Street)
					{
						num = 50;
						continue;
					}
					goto IL_07cd;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CCultivationScript)(this)).ID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_09b3;
				case 10:
					if (((Cfg.Cultivation.CCultivationScript)(this)).TeamPresetID != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0110;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScript)(this)).PowerCost.GetHashCode()));
					goto IL_0188;
				case 54:
					if (((Cfg.Cultivation.CCultivationScript)(this)).CostItemID != 0)
					{
						num = 52;
						continue;
					}
					goto IL_02d2;
				case 20:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).BaseLiveCharacterCountLimit.GetHashCode();
					goto IL_051e;
				case 34:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage.GetHashCode();
					goto IL_04f7;
				case 55:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScript)(this)).PromotionFailLogicID.GetHashCode()));
					goto IL_09e5;
				case 27:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).Visiable.GetHashCode();
					goto IL_090b;
				case 57:
					if (((Cfg.Cultivation.CCultivationScript)(this)).InvestigationPlotCompletedNum != 0)
					{
						num = 36;
						continue;
					}
					goto IL_06dd;
				case 33:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID.GetHashCode();
					goto IL_06a1;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScript)(this)).Desc.GetHashCode()));
					goto IL_07c1;
				case 42:
					if (((Cfg.Cultivation.CCultivationScript)(this)).BanLogicID != 0)
					{
						num = 32;
						continue;
					}
					goto IL_07d9;
				case 37:
					num2 ^= scriptUnlockTaskList_.GetHashCode();
					if (((Cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID != 0)
					{
						num = 33;
						continue;
					}
					goto IL_06a1;
				case 14:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 18:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).Name.GetHashCode();
					goto IL_03c8;
				case 24:
					if (((Cfg.Cultivation.CCultivationScript)(this)).PromotionFailLogicID != 0)
					{
						num = 55;
						continue;
					}
					goto IL_09e5;
				case 56:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationScript)(this)).Order.GetHashCode()));
					goto IL_0668;
				case 48:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Name != 0)
					{
						num = 18;
						continue;
					}
					goto IL_03c8;
				case 11:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).RetryTime.GetHashCode();
					goto IL_0223;
				case 3:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt.GetHashCode();
					goto IL_0896;
				case 44:
					if (((Cfg.Cultivation.CCultivationScript)(this)).SpecialOverPressureLogicID != 0)
					{
						num = 46;
						continue;
					}
					goto IL_0923;
				case 45:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt.GetHashCode();
					goto IL_061a;
				case 50:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).CompetitionType.GetHashCode();
					goto IL_07cd;
				case 49:
					if (((Cfg.Cultivation.CCultivationScript)(this)).PowerCost != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0188;
				case 17:
					num2 ^= ((Cfg.Cultivation.CCultivationScript)(this)).InviteLogicID.GetHashCode();
					goto IL_0194;
				case 6:
					if (((Cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic.Length != 0)
					{
						num = 51;
						continue;
					}
					goto IL_01ff;
				case 19:
					{
						num2 ^= scriptCommissionUnlockTaskList_.GetHashCode();
						if (((Cfg.Cultivation.CCultivationScript)(this)).BaseLiveCharacterCountLimit != 0)
						{
							num = 20;
							continue;
						}
						goto IL_051e;
					}
					IL_0223:
					num = 12;
					continue;
					IL_013d:
					num = 5;
					continue;
					IL_08d5:
					num = 16;
					continue;
					IL_03c8:
					num = 21;
					continue;
					IL_06a1:
					num = 39;
					continue;
					IL_0674:
					num = 0;
					continue;
					IL_09e5:
					num = 57;
					continue;
					IL_051e:
					num = 38;
					continue;
					IL_0188:
					num = 47;
					continue;
					IL_0110:
					num = 22;
					continue;
					IL_061a:
					num = 8;
					continue;
					IL_07cd:
					num = 48;
					continue;
					IL_090b:
					num = 30;
					continue;
					IL_0923:
					num = 6;
					continue;
					IL_09b3:
					num = 29;
					continue;
					IL_0668:
					num = 23;
					continue;
					IL_07d9:
					num = 54;
					continue;
					IL_0194:
					num = 44;
					continue;
					IL_0896:
					num = 24;
					continue;
					IL_02d2:
					num = 49;
					continue;
					IL_01ff:
					num = 10;
					continue;
					IL_0217:
					num = 37;
					continue;
					IL_098c:
					num = 13;
					continue;
					IL_04f7:
					num = 26;
					continue;
					IL_04d6:
					num = 42;
					continue;
					IL_060e:
					num = 19;
					continue;
					IL_06dd:
					num = 53;
					continue;
					IL_07c1:
					num = 28;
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
						goto __obf_state_975_default;
			__obf_state_975_40:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt));
				goto IL_0b75;
			__obf_state_975_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1479648651), (-1479648483)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum));
				goto IL_010f;
			__obf_state_975_default:
				if (((Cfg.Cultivation.CCultivationScript)(this)).ID != 0)
				{
					goto __obf_state_975_54;
				}
				goto IL_07ae;
			__obf_state_975_28:
				if (((Cfg.Cultivation.CCultivationScript)(this)).TaskLogicType != 0)
				{
					goto __obf_state_975_34;
				}
				goto IL_03c0;
			__obf_state_975_21:
				if (((Cfg.Cultivation.CCultivationScript)(this)).CostItemID != 0)
				{
					goto __obf_state_975_1;
				}
				goto IL_05ed;
			__obf_state_975_57:
				if (((Cfg.Cultivation.CCultivationScript)(this)).Name != 0)
				{
					goto __obf_state_975_11;
				}
				goto IL_01fb;
			__obf_state_975_6:
				if (((Cfg.Cultivation.CCultivationScript)(this)).RetryTime != 0)
				{
					goto __obf_state_975_56;
				}
				goto IL_0be1;
			__obf_state_975_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(144))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).InvestigationPlotCompletedNum));
				goto IL_08d2;
			__obf_state_975_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).TaskLogicType));
				goto IL_03c0;
			__obf_state_975_7:
				if (((Cfg.Cultivation.CCultivationScript)(this)).TeamPresetID != 0)
				{
					goto __obf_state_975_4;
				}
				goto IL_025c;
			__obf_state_975_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).Visiable));
				goto IL_099d;
			__obf_state_975_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic));
				goto IL_0b96;
			__obf_state_975_37:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-110743789), (-110743613)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).BaseLiveCharacterCountLimit));
				goto IL_0a3d;
			__obf_state_975_20:
				if (((Cfg.Cultivation.CCultivationScript)(this)).PromotionFailLogicID != 0)
				{
					goto __obf_state_975_55;
				}
				goto IL_05f8;
			__obf_state_975_47:
				((RepeatedField<int>)(memoryCardScriptID_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_memoryCardScriptID_codec));
				if (((Cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum != 0)
				{
					goto __obf_state_975_29;
				}
				goto IL_010f;
			__obf_state_975_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).Duration));
				goto IL_0711;
			__obf_state_975_36:
				((RepeatedField<int>)(board_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_board_codec));
				((RepeatedField<int>)(unlockBoard_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_unlockBoard_codec));
				((RepeatedField<int>)(allowChessCard_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_allowChessCard_codec));
				((RepeatedField<int>)(unlockChessCard_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_unlockChessCard_codec));
				((RepeatedField<int>)(commonOverPressureLogicID_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_commonOverPressureLogicID_codec));
				if (((Cfg.Cultivation.CCultivationScript)(this)).StoryStartLogicID != 0)
				{
					goto __obf_state_975_43;
				}
				goto IL_0abe;
			__obf_state_975_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).BanLogicID));
				goto IL_054b;
			__obf_state_975_27:
				if (((Cfg.Cultivation.CCultivationScript)(this)).InvestigationPlotCompletedNum != 0)
				{
					goto __obf_state_975_26;
				}
				goto IL_08d2;
			__obf_state_975_50:
				if (((Cfg.Cultivation.CCultivationScript)(this)).InviteLogicID != 0)
				{
					goto __obf_state_975_41;
				}
				goto IL_0939;
			__obf_state_975_43:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).StoryStartLogicID));
				goto IL_0abe;
			__obf_state_975_53:
				if (((Cfg.Cultivation.CCultivationScript)(this)).SpecialOverPressureLogicID != 0)
				{
					goto __obf_state_975_24;
				}
				goto IL_0ac9;
			__obf_state_975_2:
				((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(scriptUnlockTaskList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.ScriptUnlockTask>)(_repeated_scriptUnlockTaskList_codec));
				if (((Cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID != 0)
				{
					goto __obf_state_975_31;
				}
				goto IL_07a3;
			__obf_state_975_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).Name));
				goto IL_01fb;
			__obf_state_975_51:
				if (_unknownFields != null)
				{
					goto __obf_state_975_14;
				}
				return;
			__obf_state_975_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CCultivationScript)(this)).CompetitionType));
				goto IL_0919;
			__obf_state_975_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).PowerCost));
				goto IL_0857;
			__obf_state_975_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1057169443), (1866974592)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).CostItemID));
				goto IL_05ed;
			__obf_state_975_44:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).Order));
				goto IL_04fa;
			__obf_state_975_14:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_975_23:
				if (((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceScore != 0)
				{
					goto __obf_state_975_33;
				}
				goto IL_011a;
			__obf_state_975_41:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(216))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).InviteLogicID));
				goto IL_0939;
			__obf_state_975_38:
				if (((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt != 0)
				{
					goto __obf_state_975_10;
				}
				goto IL_0992;
			__obf_state_975_46:
				((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(scriptCommissionUnlockTaskList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.ScriptUnlockTask>)(_repeated_scriptCommissionUnlockTaskList_codec));
				if (((Cfg.Cultivation.CCultivationScript)(this)).BaseLiveCharacterCountLimit != 0)
				{
					goto __obf_state_975_37;
				}
				goto IL_0a3d;
			__obf_state_975_22:
				if (((Cfg.Cultivation.CCultivationScript)(this)).BanLogicID != 0)
				{
					goto __obf_state_975_48;
				}
				goto IL_054b;
			__obf_state_975_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt));
				goto IL_0992;
			__obf_state_975_42:
				if (((Cfg.Cultivation.CCultivationScript)(this)).PowerCost != 0)
				{
					goto __obf_state_975_9;
				}
				goto IL_0857;
			__obf_state_975_55:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).PromotionFailLogicID));
				goto IL_05f8;
			__obf_state_975_18:
				if (((Cfg.Cultivation.CCultivationScript)(this)).Visiable != 0)
				{
					goto __obf_state_975_32;
				}
				goto IL_099d;
			__obf_state_975_16:
				if (((Cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic.Length != 0)
				{
					goto __obf_state_975_15;
				}
				goto IL_0b96;
			__obf_state_975_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(144))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText));
				goto IL_0680;
			__obf_state_975_19:
				if (((Cfg.Cultivation.CCultivationScript)(this)).Desc != 0)
				{
					goto __obf_state_975_17;
				}
				goto IL_0c77;
			__obf_state_975_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1155293315), (-1155293091)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).SpecialOverPressureLogicID));
				goto IL_0ac9;
			__obf_state_975_45:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1880000955), (1940949930)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage));
				goto IL_02b3;
			__obf_state_975_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).Desc));
				goto IL_0c77;
			__obf_state_975_56:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).RetryTime));
				goto IL_0be1;
			__obf_state_975_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CCultivationScript)(this)).Type));
				goto IL_0561;
			__obf_state_975_52:
				if (((Cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText != 0)
				{
					goto __obf_state_975_0;
				}
				goto IL_0680;
			__obf_state_975_49:
				((RepeatedField<int>)(achievementList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_achievementList_codec));
				((RepeatedField<Cfg.Cultivation.ScriptResultCfg>)(scriptResultList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.ScriptResultCfg>)(_repeated_scriptResultList_codec));
				((RepeatedField<Cfg.Cultivation.StoryScriptSettleWinCfg>)(scriptSettleWinImageList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.StoryScriptSettleWinCfg>)(_repeated_scriptSettleWinImageList_codec));
				if (((Cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage.Length != 0)
				{
					goto __obf_state_975_45;
				}
				goto IL_02b3;
			__obf_state_975_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((429175163), (-429174915)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceScore));
				goto IL_011a;
			__obf_state_975_30:
				if (((Cfg.Cultivation.CCultivationScript)(this)).Order != 0)
				{
					goto __obf_state_975_44;
				}
				goto IL_04fa;
			__obf_state_975_5:
				if (((Cfg.Cultivation.CCultivationScript)(this)).CompetitionType != ECompetitionType.Street)
				{
					goto __obf_state_975_25;
				}
				goto IL_0919;
			__obf_state_975_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID));
				goto IL_07a3;
			__obf_state_975_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)240)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).TeamPresetID));
				goto IL_025c;
			__obf_state_975_12:
				if (((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt != 0)
				{
					goto __obf_state_975_40;
				}
				goto IL_0b75;
			__obf_state_975_8:
				if (((Cfg.Cultivation.CCultivationScript)(this)).Type != EScriptType.Cultivation)
				{
					goto __obf_state_975_13;
				}
				goto IL_0561;
			__obf_state_975_54:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationScript)(this)).ID));
				goto IL_07ae;
			__obf_state_975_3:
				{
					if (((Cfg.Cultivation.CCultivationScript)(this)).Duration != 0)
					{
						goto __obf_state_975_35;
					}
					goto IL_0711;
				}
			IL_0b96:
				goto __obf_state_975_7;
			IL_099d:
				goto __obf_state_975_30;
			IL_0b75:
				goto __obf_state_975_47;
			IL_025c:
				goto __obf_state_975_23;
			IL_0561:
				goto __obf_state_975_5;
			IL_02b3:
				goto __obf_state_975_50;
			IL_0c77:
				goto __obf_state_975_18;
			IL_0680:
				goto __obf_state_975_6;
			IL_08d2:
				goto __obf_state_975_12;
			IL_07ae:
				goto __obf_state_975_8;
			IL_0be1:
				goto __obf_state_975_28;
			IL_0992:
				goto __obf_state_975_20;
			IL_011a:
				goto __obf_state_975_38;
			IL_04fa:
				goto __obf_state_975_3;
			IL_0857:
				goto __obf_state_975_52;
			IL_0919:
				goto __obf_state_975_57;
			IL_01fb:
				goto __obf_state_975_19;
			IL_07a3:
				goto __obf_state_975_49;
			IL_010f:
				goto __obf_state_975_46;
			IL_0ac9:
				goto __obf_state_975_16;
			IL_05ed:
				goto __obf_state_975_42;
			IL_0939:
				goto __obf_state_975_53;
			IL_054b:
				goto __obf_state_975_21;
			IL_0abe:
				goto __obf_state_975_22;
			IL_0711:
				goto __obf_state_975_36;
			IL_03c0:
				goto __obf_state_975_2;
			IL_05f8:
				goto __obf_state_975_27;
			IL_0a3d:
				goto __obf_state_975_51;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (_unknownFields != null)
					{
						num = 52;
						continue;
					}
					break;
				case 32:
					if (((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceScore != 0)
					{
						num = 45;
						continue;
					}
					goto IL_03dc;
				case 41:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText));
					goto IL_0635;
				case 28:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Order != 0)
					{
						num = 43;
						continue;
					}
					goto IL_023d;
				case 15:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).TaskLogicType))));
					goto IL_027a;
				case 33:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).Visiable))));
					goto IL_0362;
				case 9:
					if (((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt != 0)
					{
						num = 40;
						continue;
					}
					goto IL_079a;
				case 54:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Name != 0)
					{
						num = 35;
						continue;
					}
					goto IL_0640;
				case 50:
					if (((Cfg.Cultivation.CCultivationScript)(this)).SpecialOverPressureLogicID != 0)
					{
						num = 46;
						continue;
					}
					goto IL_0215;
				case 35:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).Name))));
					goto IL_0640;
				case 20:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).BanLogicID));
					goto IL_0b95;
				case 3:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Type != EScriptType.Cultivation)
					{
						num = 6;
						continue;
					}
					goto IL_0682;
				case 17:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).StoryStartLogicID));
					goto IL_064b;
				case 39:
					num2 += ((RepeatedField<int>)(memoryCardScriptID_)).CalculateSize((FieldCodec<int>)(_repeated_memoryCardScriptID_codec));
					if (((Cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0866;
				case 29:
					if (((Cfg.Cultivation.CCultivationScript)(this)).CompetitionType != ECompetitionType.Street)
					{
						num = 38;
						continue;
					}
					goto IL_00f9;
				case 11:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).TeamPresetID));
					goto IL_0b30;
				case 52:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 26:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Visiable != 0)
					{
						num = 33;
						continue;
					}
					goto IL_0362;
				case 48:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).BaseLiveCharacterCountLimit))));
					goto IL_0157;
				case 49:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Desc != 0)
					{
						num = 34;
						continue;
					}
					goto IL_020a;
				case 40:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt));
					goto IL_079a;
				case 27:
					if (((Cfg.Cultivation.CCultivationScript)(this)).InvestigationPlotCompletedNum != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0220;
				case 31:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage))));
					goto IL_07db;
				case 23:
					if (((Cfg.Cultivation.CCultivationScript)(this)).BanLogicID != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0b95;
				case 30:
					if (((Cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic.Length != 0)
					{
						num = 42;
						continue;
					}
					goto IL_02b7;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CCultivationScript)(this)).ID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_038e;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CCultivationScript)(this)).Type));
					goto IL_0682;
				case 25:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).RetryTime))))));
					goto IL_09d5;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).ID));
					goto IL_038e;
				case 38:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CCultivationScript)(this)).CompetitionType))))));
					goto IL_00f9;
				case 45:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceScore))));
					goto IL_03dc;
				case 13:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(achievementList_)).CalculateSize((FieldCodec<int>)(_repeated_achievementList_codec))));
					num2 += ((RepeatedField<Cfg.Cultivation.ScriptResultCfg>)(scriptResultList_)).CalculateSize((FieldCodec<Cfg.Cultivation.ScriptResultCfg>)(_repeated_scriptResultList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.StoryScriptSettleWinCfg>)(scriptSettleWinImageList_)).CalculateSize((FieldCodec<Cfg.Cultivation.StoryScriptSettleWinCfg>)(_repeated_scriptSettleWinImageList_codec))));
					if (((Cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage.Length != 0)
					{
						num = 31;
						continue;
					}
					goto IL_07db;
				case 56:
					if (((Cfg.Cultivation.CCultivationScript)(this)).Duration != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0a54;
				case 5:
					if (((Cfg.Cultivation.CCultivationScript)(this)).PowerCost != 0)
					{
						num = 51;
						continue;
					}
					goto IL_0a15;
				case 0:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).CostItemID));
					goto IL_0af9;
				case 22:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum));
					goto IL_0866;
				case 8:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(scriptCommissionUnlockTaskList_)).CalculateSize((FieldCodec<Cfg.Cultivation.ScriptUnlockTask>)(_repeated_scriptCommissionUnlockTaskList_codec))));
					if (((Cfg.Cultivation.CCultivationScript)(this)).BaseLiveCharacterCountLimit != 0)
					{
						num = 48;
						continue;
					}
					goto IL_0157;
				case 53:
					if (((Cfg.Cultivation.CCultivationScript)(this)).RetryTime != 0)
					{
						num = 25;
						continue;
					}
					goto IL_09d5;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).Duration))));
					goto IL_0a54;
				case 42:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic));
					goto IL_02b7;
				case 7:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).InvestigationPlotCompletedNum))));
					goto IL_0220;
				case 19:
					if (((Cfg.Cultivation.CCultivationScript)(this)).PromotionFailLogicID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_02cd;
				case 47:
					if (((Cfg.Cultivation.CCultivationScript)(this)).TaskLogicType != 0)
					{
						num = 15;
						continue;
					}
					goto IL_027a;
				case 16:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).PromotionFailLogicID))));
					goto IL_02cd;
				case 51:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).PowerCost))));
					goto IL_0a15;
				case 57:
					if (((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0378;
				case 37:
					num2 += ((RepeatedField<int>)(board_)).CalculateSize((FieldCodec<int>)(_repeated_board_codec));
					num2 += ((RepeatedField<int>)(unlockBoard_)).CalculateSize((FieldCodec<int>)(_repeated_unlockBoard_codec));
					num2 += ((RepeatedField<int>)(allowChessCard_)).CalculateSize((FieldCodec<int>)(_repeated_allowChessCard_codec));
					num2 += ((RepeatedField<int>)(unlockChessCard_)).CalculateSize((FieldCodec<int>)(_repeated_unlockChessCard_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(commonOverPressureLogicID_)).CalculateSize((FieldCodec<int>)(_repeated_commonOverPressureLogicID_codec))));
					if (((Cfg.Cultivation.CCultivationScript)(this)).StoryStartLogicID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_064b;
				case 46:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).SpecialOverPressureLogicID))))));
					goto IL_0215;
				case 43:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).Order));
					goto IL_023d;
				case 55:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).InviteLogicID))))));
					goto IL_043e;
				case 44:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID))));
					goto IL_036d;
				case 21:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt));
					goto IL_0378;
				case 34:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationScript)(this)).Desc))));
					goto IL_020a;
				case 24:
					if (((Cfg.Cultivation.CCultivationScript)(this)).CostItemID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0af9;
				case 1:
					if (((Cfg.Cultivation.CCultivationScript)(this)).TeamPresetID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0b30;
				case 36:
					num2 += ((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(scriptUnlockTaskList_)).CalculateSize((FieldCodec<Cfg.Cultivation.ScriptUnlockTask>)(_repeated_scriptUnlockTaskList_codec));
					if (((Cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID != 0)
					{
						num = 44;
						continue;
					}
					goto IL_036d;
				case 18:
					if (((Cfg.Cultivation.CCultivationScript)(this)).InviteLogicID != 0)
					{
						num = 55;
						continue;
					}
					goto IL_043e;
				case 2:
					{
						if (((Cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText != 0)
						{
							num = 41;
							continue;
						}
						goto IL_0635;
					}
					IL_0682:
					num = 29;
					continue;
					IL_0b95:
					num = 24;
					continue;
					IL_036d:
					num = 13;
					continue;
					IL_043e:
					num = 50;
					continue;
					IL_0378:
					num = 39;
					continue;
					IL_0635:
					num = 53;
					continue;
					IL_0215:
					num = 30;
					continue;
					IL_02cd:
					num = 27;
					continue;
					IL_0af9:
					num = 5;
					continue;
					IL_0640:
					num = 49;
					continue;
					IL_0a15:
					num = 2;
					continue;
					IL_0a54:
					num = 37;
					continue;
					IL_09d5:
					num = 47;
					continue;
					IL_079a:
					num = 19;
					continue;
					IL_038e:
					num = 3;
					continue;
					IL_02b7:
					num = 1;
					continue;
					IL_0362:
					num = 28;
					continue;
					IL_07db:
					num = 18;
					continue;
					IL_0220:
					num = 57;
					continue;
					IL_027a:
					num = 36;
					continue;
					IL_020a:
					num = 26;
					continue;
					IL_0157:
					num = 14;
					continue;
					IL_0b30:
					num = 32;
					continue;
					IL_03dc:
					num = 9;
					continue;
					IL_00f9:
					num = 54;
					continue;
					IL_023d:
					num = 56;
					continue;
					IL_0866:
					num = 8;
					continue;
					IL_064b:
					num = 23;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_976_default;
			__obf_state_976_56:
				if (((Cfg.Cultivation.CCultivationScript)(other)).CostItemID != 0)
				{
					goto __obf_state_976_7;
				}
				goto IL_0630;
			__obf_state_976_2:
				if (((Cfg.Cultivation.CCultivationScript)(other)).FlavorStoryText != 0)
				{
					goto __obf_state_976_23;
				}
				goto IL_07bc;
			__obf_state_976_53:
				((Cfg.Cultivation.CCultivationScript)(this)).Order = (((Cfg.Cultivation.CCultivationScript)(other)).Order);
				goto IL_0915;
			__obf_state_976_41:
				((Cfg.Cultivation.CCultivationScript)(this)).Name = (((Cfg.Cultivation.CCultivationScript)(other)).Name);
				goto IL_0826;
			__obf_state_976_42:
				((Cfg.Cultivation.CCultivationScript)(this)).ID = (((Cfg.Cultivation.CCultivationScript)(other)).ID);
				goto IL_017b;
			__obf_state_976_33:
				if (((Cfg.Cultivation.CCultivationScript)(other)).ScriptCardPic.Length != 0)
				{
					goto __obf_state_976_22;
				}
				goto IL_0165;
			__obf_state_976_0:
				((Cfg.Cultivation.CCultivationScript)(this)).SpecialOverPressureLogicID = (((Cfg.Cultivation.CCultivationScript)(other)).SpecialOverPressureLogicID);
				goto IL_06ea;
			__obf_state_976_10:
				if (((Cfg.Cultivation.CCultivationScript)(other)).InvestigationPlotCompletedNum != 0)
				{
					goto __obf_state_976_54;
				}
				goto IL_08d9;
			__obf_state_976_21:
				if (((Cfg.Cultivation.CCultivationScript)(other)).Visiable != 0)
				{
					goto __obf_state_976_1;
				}
				goto IL_05b9;
			__obf_state_976_30:
				if (((Cfg.Cultivation.CCultivationScript)(other)).PowerCost != 0)
				{
					goto __obf_state_976_12;
				}
				goto IL_0408;
			__obf_state_976_52:
				if (((Cfg.Cultivation.CCultivationScript)(other)).TaskLogicType != 0)
				{
					goto __obf_state_976_9;
				}
				goto IL_0516;
			__obf_state_976_48:
				if (((Cfg.Cultivation.CCultivationScript)(other)).PromotionFailLogicID != 0)
				{
					goto __obf_state_976_25;
				}
				goto IL_0521;
			__obf_state_976_19:
				((RepeatedField<int>)(board_)).Add((IEnumerable<int>)(other.board_));
				((RepeatedField<int>)(unlockBoard_)).Add((IEnumerable<int>)(other.unlockBoard_));
				((RepeatedField<int>)(allowChessCard_)).Add((IEnumerable<int>)(other.allowChessCard_));
				((RepeatedField<int>)(unlockChessCard_)).Add((IEnumerable<int>)(other.unlockChessCard_));
				((RepeatedField<int>)(commonOverPressureLogicID_)).Add((IEnumerable<int>)(other.commonOverPressureLogicID_));
				if (((Cfg.Cultivation.CCultivationScript)(other)).StoryStartLogicID != 0)
				{
					goto __obf_state_976_16;
				}
				goto IL_0382;
			__obf_state_976_50:
				if (((Cfg.Cultivation.CCultivationScript)(other)).CompetitionType != ECompetitionType.Street)
				{
					goto __obf_state_976_31;
				}
				goto IL_03a2;
			__obf_state_976_20:
				((Cfg.Cultivation.CCultivationScript)(this)).RetryTime = (((Cfg.Cultivation.CCultivationScript)(other)).RetryTime);
				goto IL_052c;
			__obf_state_976_22:
				((Cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic = (string)(((Cfg.Cultivation.CCultivationScript)(other)).ScriptCardPic);
				goto IL_0165;
			__obf_state_976_23:
				((Cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText = (((Cfg.Cultivation.CCultivationScript)(other)).FlavorStoryText);
				goto IL_07bc;
			__obf_state_976_17:
				if (((Cfg.Cultivation.CCultivationScript)(other)).Name != 0)
				{
					goto __obf_state_976_41;
				}
				goto IL_0826;
			__obf_state_976_default:
				if (((Cfg.Cultivation.CCultivationScript)(other)).ID != 0)
				{
					goto __obf_state_976_42;
				}
				goto IL_017b;
			__obf_state_976_37:
				if (((Cfg.Cultivation.CCultivationScript)(other)).GrandSlamDanceSameTeamCnt != 0)
				{
					goto __obf_state_976_14;
				}
				goto IL_0170;
			__obf_state_976_25:
				((Cfg.Cultivation.CCultivationScript)(this)).PromotionFailLogicID = (((Cfg.Cultivation.CCultivationScript)(other)).PromotionFailLogicID);
				goto IL_0521;
			__obf_state_976_36:
				if (((Cfg.Cultivation.CCultivationScript)(other)).SpecialOverPressureLogicID != 0)
				{
					goto __obf_state_976_0;
				}
				goto IL_06ea;
			__obf_state_976_3:
				if (((Cfg.Cultivation.CCultivationScript)(other)).Duration != 0)
				{
					goto __obf_state_976_44;
				}
				goto IL_025a;
			__obf_state_976_26:
				if (((Cfg.Cultivation.CCultivationScript)(other)).RetryTime != 0)
				{
					goto __obf_state_976_20;
				}
				goto IL_052c;
			__obf_state_976_51:
				if (((Cfg.Cultivation.CCultivationScript)(other)).Type != EScriptType.Cultivation)
				{
					goto __obf_state_976_4;
				}
				goto IL_05ae;
			__obf_state_976_44:
				((Cfg.Cultivation.CCultivationScript)(this)).Duration = (((Cfg.Cultivation.CCultivationScript)(other)).Duration);
				goto IL_025a;
			__obf_state_976_38:
				((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(scriptCommissionUnlockTaskList_)).Add((IEnumerable<Cfg.Cultivation.ScriptUnlockTask>)(other.scriptCommissionUnlockTaskList_));
				if (((Cfg.Cultivation.CCultivationScript)(other)).BaseLiveCharacterCountLimit != 0)
				{
					goto __obf_state_976_45;
				}
				goto IL_0210;
			__obf_state_976_4:
				((Cfg.Cultivation.CCultivationScript)(this)).Type = (Cfg.Cultivation.EScriptType)((int)((Cfg.Cultivation.CCultivationScript)(other)).Type);
				goto IL_05ae;
			__obf_state_976_16:
				((Cfg.Cultivation.CCultivationScript)(this)).StoryStartLogicID = (((Cfg.Cultivation.CCultivationScript)(other)).StoryStartLogicID);
				goto IL_0382;
			__obf_state_976_32:
				if (((Cfg.Cultivation.CCultivationScript)(other)).Order != 0)
				{
					goto __obf_state_976_53;
				}
				goto IL_0915;
			__obf_state_976_24:
				((Cfg.Cultivation.CCultivationScript)(this)).InviteLogicID = (((Cfg.Cultivation.CCultivationScript)(other)).InviteLogicID);
				goto IL_05df;
			__obf_state_976_35:
				((RepeatedField<int>)(achievementList_)).Add((IEnumerable<int>)(other.achievementList_));
				((RepeatedField<Cfg.Cultivation.ScriptResultCfg>)(scriptResultList_)).Add((IEnumerable<Cfg.Cultivation.ScriptResultCfg>)(other.scriptResultList_));
				((RepeatedField<Cfg.Cultivation.StoryScriptSettleWinCfg>)(scriptSettleWinImageList_)).Add((IEnumerable<Cfg.Cultivation.StoryScriptSettleWinCfg>)(other.scriptSettleWinImageList_));
				if (((Cfg.Cultivation.CCultivationScript)(other)).ScriptSettleLoseImage.Length != 0)
				{
					goto __obf_state_976_49;
				}
				goto IL_096c;
			__obf_state_976_49:
				((Cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage = (string)(((Cfg.Cultivation.CCultivationScript)(other)).ScriptSettleLoseImage);
				goto IL_096c;
			__obf_state_976_8:
				((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt = (((Cfg.Cultivation.CCultivationScript)(other)).GrandSlamDanceSameLeaderCnt);
				goto IL_01f0;
			__obf_state_976_47:
				if (((Cfg.Cultivation.CCultivationScript)(other)).GrandSlamDanceSameLeaderCnt != 0)
				{
					goto __obf_state_976_8;
				}
				goto IL_01f0;
			__obf_state_976_18:
				((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(scriptUnlockTaskList_)).Add((IEnumerable<Cfg.Cultivation.ScriptUnlockTask>)(other.scriptUnlockTaskList_));
				if (((Cfg.Cultivation.CCultivationScript)(other)).ScriptUnlockTaskID != 0)
				{
					goto __obf_state_976_46;
				}
				goto IL_090a;
			__obf_state_976_27:
				((RepeatedField<int>)(memoryCardScriptID_)).Add((IEnumerable<int>)(other.memoryCardScriptID_));
				if (((Cfg.Cultivation.CCultivationScript)(other)).MaxMemoryCardNum != 0)
				{
					goto __obf_state_976_34;
				}
				goto IL_0936;
			__obf_state_976_11:
				((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceScore = (((Cfg.Cultivation.CCultivationScript)(other)).GrandSlamDanceScore);
				goto IL_0351;
			__obf_state_976_29:
				if (((Cfg.Cultivation.CCultivationScript)(other)).TeamPresetID != 0)
				{
					goto __obf_state_976_40;
				}
				goto IL_07c7;
			__obf_state_976_12:
				((Cfg.Cultivation.CCultivationScript)(this)).PowerCost = (((Cfg.Cultivation.CCultivationScript)(other)).PowerCost);
				goto IL_0408;
			__obf_state_976_46:
				((Cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID = (((Cfg.Cultivation.CCultivationScript)(other)).ScriptUnlockTaskID);
				goto IL_090a;
			__obf_state_976_14:
				((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt = (((Cfg.Cultivation.CCultivationScript)(other)).GrandSlamDanceSameTeamCnt);
				goto IL_0170;
			__obf_state_976_34:
				((Cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum = (((Cfg.Cultivation.CCultivationScript)(other)).MaxMemoryCardNum);
				goto IL_0936;
			__obf_state_976_39:
				((Cfg.Cultivation.CCultivationScript)(this)).BanLogicID = (((Cfg.Cultivation.CCultivationScript)(other)).BanLogicID);
				goto IL_045a;
			__obf_state_976_40:
				((Cfg.Cultivation.CCultivationScript)(this)).TeamPresetID = (((Cfg.Cultivation.CCultivationScript)(other)).TeamPresetID);
				goto IL_07c7;
			__obf_state_976_28:
				if (((Cfg.Cultivation.CCultivationScript)(other)).Desc != 0)
				{
					goto __obf_state_976_43;
				}
				goto IL_0691;
			__obf_state_976_55:
				if (((Cfg.Cultivation.CCultivationScript)(other)).GrandSlamDanceScore != 0)
				{
					goto __obf_state_976_11;
				}
				goto IL_0351;
			__obf_state_976_13:
				if (((Cfg.Cultivation.CCultivationScript)(other)).BanLogicID != 0)
				{
					goto __obf_state_976_39;
				}
				goto IL_045a;
			__obf_state_976_54:
				((Cfg.Cultivation.CCultivationScript)(this)).InvestigationPlotCompletedNum = (((Cfg.Cultivation.CCultivationScript)(other)).InvestigationPlotCompletedNum);
				goto IL_08d9;
			__obf_state_976_31:
				((Cfg.Cultivation.CCultivationScript)(this)).CompetitionType = (Cfg.Cultivation.ECompetitionType)((int)((Cfg.Cultivation.CCultivationScript)(other)).CompetitionType);
				goto IL_03a2;
			__obf_state_976_45:
				((Cfg.Cultivation.CCultivationScript)(this)).BaseLiveCharacterCountLimit = (((Cfg.Cultivation.CCultivationScript)(other)).BaseLiveCharacterCountLimit);
				goto IL_0210;
			__obf_state_976_9:
				((Cfg.Cultivation.CCultivationScript)(this)).TaskLogicType = (((Cfg.Cultivation.CCultivationScript)(other)).TaskLogicType);
				goto IL_0516;
			__obf_state_976_1:
				((Cfg.Cultivation.CCultivationScript)(this)).Visiable = (((Cfg.Cultivation.CCultivationScript)(other)).Visiable);
				goto IL_05b9;
			__obf_state_976_7:
				((Cfg.Cultivation.CCultivationScript)(this)).CostItemID = (((Cfg.Cultivation.CCultivationScript)(other)).CostItemID);
				goto IL_0630;
			__obf_state_976_15:
				if (((Cfg.Cultivation.CCultivationScript)(other)).InviteLogicID != 0)
				{
					goto __obf_state_976_24;
				}
				goto IL_05df;
			__obf_state_976_43:
				((Cfg.Cultivation.CCultivationScript)(this)).Desc = (((Cfg.Cultivation.CCultivationScript)(other)).Desc);
				goto IL_0691;
			__obf_state_976_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0915:
				goto __obf_state_976_3;
			IL_0516:
				goto __obf_state_976_18;
			IL_0691:
				goto __obf_state_976_21;
			IL_045a:
				goto __obf_state_976_56;
			IL_0408:
				goto __obf_state_976_2;
			IL_07c7:
				goto __obf_state_976_55;
			IL_0351:
				goto __obf_state_976_47;
			IL_0936:
				goto __obf_state_976_38;
			IL_0630:
				goto __obf_state_976_30;
			IL_090a:
				goto __obf_state_976_35;
			IL_05b9:
				goto __obf_state_976_32;
			IL_01f0:
				goto __obf_state_976_48;
			IL_096c:
				goto __obf_state_976_15;
			IL_05df:
				goto __obf_state_976_36;
			IL_07bc:
				goto __obf_state_976_26;
			IL_08d9:
				goto __obf_state_976_37;
			IL_0210:
				goto __obf_state_976_6;
			IL_05ae:
				goto __obf_state_976_50;
			IL_06ea:
				goto __obf_state_976_33;
			IL_025a:
				goto __obf_state_976_19;
			IL_0165:
				goto __obf_state_976_29;
			IL_0170:
				goto __obf_state_976_27;
			IL_017b:
				goto __obf_state_976_51;
			IL_052c:
				goto __obf_state_976_52;
			IL_03a2:
				goto __obf_state_976_17;
			IL_0826:
				goto __obf_state_976_28;
			IL_0382:
				goto __obf_state_976_13;
			IL_0521:
				goto __obf_state_976_10;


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
				int num = 53;
				while (true)
				{
					switch (num)
					{
					case 41:
						num = ((num2 == (uint)280) ? 81 : 15);
						continue;
					case 32:
						if (num2 != (uint)ExprUtility.Add((-1954998829), (1954998973)))
						{
							goto IL_0a5a;
						}
						num = 27;
						continue;
					case 101:
						num = ((num2 > (uint)64) ? 4 : 2);
						continue;
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_0a5a;
						}
						num = 50;
						continue;
					case 74:
						num = ((num2 <= (uint)104) ? 93 : 91);
						continue;
					case 66:
						num = ((num2 != (uint)(256)) ? 64 : 88);
						continue;
					case 28:
						((Cfg.Cultivation.CCultivationScript)(this)).CostItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 91:
						num = ((num2 > (uint)(120)) ? 62 : 42);
						continue;
					case 27:
						((Cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if (num2 != (uint)ExprUtility.Add((-1161479485), (1161479773)))
						{
							num = 40;
							continue;
						}
						goto IL_0ea3;
					case 56:
						num = ((num2 != (uint)296) ? 45 : 44);
						continue;
					case 30:
						((Cfg.Cultivation.CCultivationScript)(this)).TeamPresetID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 94:
						((Cfg.Cultivation.CCultivationScript)(this)).Desc = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 81:
						((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 82:
						num = ((num2 != (uint)152) ? 86 : 79);
						continue;
					case 55:
						((Cfg.Cultivation.CCultivationScript)(this)).Order = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 77:
						if (num2 != (uint)(40))
						{
							goto IL_0a5a;
						}
						num = 94;
						continue;
					case 53:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 95;
						continue;
					case 85:
						num = ((num2 != (uint)(112)) ? 100 : 54);
						continue;
					case 73:
						((Cfg.Cultivation.CCultivationScript)(this)).Duration = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((Cfg.Cultivation.CCultivationScript)(this)).Visiable = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 58 : 14);
						continue;
					case 88:
						((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						((Cfg.Cultivation.CCultivationScript)(this)).SpecialOverPressureLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 38:
						if (num2 == (uint)184)
						{
							goto IL_02a1;
						}
						goto IL_0a5a;
					case 89:
						num = ((num2 <= (uint)(40)) ? 60 : 101);
						continue;
					case 16:
						num = ((num2 == (uint)240) ? 30 : 9);
						continue;
					case 54:
						((Cfg.Cultivation.CCultivationScript)(this)).StoryStartLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 78:
						if (num2 != (uint)90)
						{
							goto IL_0a5a;
						}
						goto IL_0efc;
					case 26:
						((RepeatedField<int>)(commonOverPressureLogicID_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_commonOverPressureLogicID_codec));
						break;
					case 22:
						if (num2 != (uint)(88))
						{
							num = 78;
							continue;
						}
						goto IL_0efc;
					case 37:
						num = ((num2 != (uint)8) ? 6 : 23);
						continue;
					case 44:
						((Cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)72)
						{
							num = 48;
							continue;
						}
						goto IL_0219;
					case 10:
						((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(scriptUnlockTaskList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.ScriptUnlockTask>)(_repeated_scriptUnlockTaskList_codec));
						break;
					case 90:
						num = ((num2 > (uint)80) ? 74 : 89);
						continue;
					case 19:
						((Cfg.Cultivation.CCultivationScript)(this)).InviteLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 45:
						num = ((num2 != (uint)(306)) ? 46 : 52);
						continue;
					case 48:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							num = 18;
							continue;
						}
						goto IL_0219;
					case 20:
						num = ((num2 == (uint)(210)) ? 70 : 57);
						continue;
					case 76:
						num = ((num2 <= (uint)ExprUtility.Multiply((1230273845), (1555962586))) ? 41 : 56);
						continue;
					case 100:
						if (num2 != (uint)(120))
						{
							goto IL_0a5a;
						}
						num = 97;
						continue;
					case 5:
						((RepeatedField<int>)(achievementList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_achievementList_codec));
						break;
					case 84:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 69:
						if (num2 != (uint)186)
						{
							num = 65;
							continue;
						}
						goto IL_02a1;
					case 49:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 34 : 99);
						continue;
					case 87:
						num = ((num2 == (uint)(136)) ? 59 : 32);
						continue;
					case 33:
						((RepeatedField<int>)(board_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_board_codec));
						break;
					default:
						num = ((num2 > (uint)ExprUtility.Add((-1954998829), (1954998973))) ? 47 : 90);
						continue;
					case 50:
						((Cfg.Cultivation.CCultivationScript)(this)).Type = (Cfg.Cultivation.EScriptType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 60:
						num = ((num2 > (uint)16) ? 49 : 37);
						continue;
					case 23:
						((Cfg.Cultivation.CCultivationScript)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 80:
						((Cfg.Cultivation.CCultivationScript)(this)).BaseLiveCharacterCountLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 71:
						num = ((num2 == (uint)234) ? 8 : 16);
						continue;
					case 40:
						if (num2 != (uint)(290))
						{
							goto IL_0a5a;
						}
						goto IL_0ea3;
					case 67:
						if (num2 != (uint)82)
						{
							num = 22;
							continue;
						}
						goto IL_0e30;
					case 70:
						((Cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 24:
						((RepeatedField<Cfg.Cultivation.StoryScriptSettleWinCfg>)(scriptSettleWinImageList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.StoryScriptSettleWinCfg>)(_repeated_scriptSettleWinImageList_codec));
						break;
					case 86:
						if (num2 == (uint)160)
						{
							num = 11;
							continue;
						}
						goto IL_0a5a;
					case 46:
						if (num2 != (uint)ExprUtility.Multiply((489986707), (2021768048)))
						{
							goto IL_0a5a;
						}
						num = 80;
						continue;
					case 12:
						((Cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 63:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							num = 29;
							continue;
						}
						goto IL_0795;
					case 43:
						num = ((num2 != (uint)170) ? 17 : 10);
						continue;
					case 62:
						num = ((num2 == (uint)ExprUtility.Multiply((1057169443), (1866974592))) ? 28 : 87);
						continue;
					case 29:
						if (num2 != (uint)98)
						{
							num = 13;
							continue;
						}
						goto IL_0795;
					case 39:
						((RepeatedField<int>)(allowChessCard_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_allowChessCard_codec));
						break;
					case 61:
						num = ((num2 <= (uint)160) ? 82 : 43);
						continue;
					case 8:
						((Cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 31:
						if (num2 != (uint)ExprUtility.Add((1155293315), (-1155293091)))
						{
							goto IL_0a5a;
						}
						num = 21;
						continue;
					case 9:
						if (num2 == (uint)ExprUtility.Add((429175163), (-429174915)))
						{
							num = 12;
							continue;
						}
						goto IL_0a5a;
					case 36:
						((RepeatedField<int>)(unlockBoard_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_unlockBoard_codec));
						break;
					case 59:
						((Cfg.Cultivation.CCultivationScript)(this)).PowerCost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 98:
						((Cfg.Cultivation.CCultivationScript)(this)).InvestigationPlotCompletedNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if (num2 == (uint)104)
						{
							goto IL_0224;
						}
						goto IL_0a5a;
					case 93:
						num = ((num2 > (uint)90) ? 63 : 67);
						continue;
					case 68:
						if (num2 == (uint)202)
						{
							num = 24;
							continue;
						}
						goto IL_0a5a;
					case 51:
						num = ((num2 > (uint)272) ? 76 : 92);
						continue;
					case 96:
						((Cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						if (num2 != (uint)80)
						{
							goto IL_0a5a;
						}
						goto IL_0e30;
					case 11:
						((Cfg.Cultivation.CCultivationScript)(this)).TaskLogicType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 35:
						if (num2 == (uint)64)
						{
							num = 73;
							continue;
						}
						goto IL_0a5a;
					case 42:
						if (num2 != (uint)106)
						{
							num = 85;
							continue;
						}
						goto IL_0224;
					case 64:
						num = ((num2 != (uint)(264)) ? 72 : 25);
						continue;
					case 75:
						((RepeatedField<Cfg.Cultivation.ScriptResultCfg>)(scriptResultList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.ScriptResultCfg>)(_repeated_scriptResultList_codec));
						break;
					case 52:
						((RepeatedField<Cfg.Cultivation.ScriptUnlockTask>)(scriptCommissionUnlockTaskList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.ScriptUnlockTask>)(_repeated_scriptCommissionUnlockTaskList_codec));
						break;
					case 0:
						((RepeatedField<int>)(memoryCardScriptID_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_memoryCardScriptID_codec));
						break;
					case 17:
						num = ((num2 != (uint)176) ? 38 : 96);
						continue;
					case 92:
						num = ((num2 > (uint)(248)) ? 66 : 71);
						continue;
					case 99:
						num = ((num2 == (uint)32) ? 3 : 77);
						continue;
					case 97:
						((Cfg.Cultivation.CCultivationScript)(this)).BanLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 57:
						num = ((num2 != (uint)(216)) ? 31 : 19);
						continue;
					case 1:
						((RepeatedField<int>)(unlockChessCard_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_unlockChessCard_codec));
						break;
					case 34:
						((Cfg.Cultivation.CCultivationScript)(this)).CompetitionType = (Cfg.Cultivation.ECompetitionType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						((Cfg.Cultivation.CCultivationScript)(this)).Name = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 47:
						num = ((num2 > (uint)(224)) ? 51 : 83);
						continue;
					case 7:
						num = ((num2 > (uint)202) ? 20 : 69);
						continue;
					case 83:
						num = ((num2 > (uint)184) ? 7 : 61);
						continue;
					case 79:
						((Cfg.Cultivation.CCultivationScript)(this)).RetryTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						((Cfg.Cultivation.CCultivationScript)(this)).PromotionFailLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 58:
						num = ((num2 == (uint)56) ? 55 : 35);
						continue;
					case 72:
						if (num2 == (uint)272)
						{
							num = 98;
							continue;
						}
						goto IL_0a5a;
					case 65:
						{
							num = ((num2 != (uint)(194)) ? 68 : 75);
							continue;
						}
						IL_0219:
						num = 33;
						continue;
						IL_0224:
						num = 26;
						continue;
						IL_0efc:
						num = 39;
						continue;
						IL_0795:
						num = 1;
						continue;
						IL_0e30:
						num = 36;
						continue;
						IL_0a5a:
						num = 84;
						continue;
						IL_02a1:
						num = 5;
						continue;
						IL_0ea3:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
