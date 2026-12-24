namespace VGame.YIUI
{
	public static class CultivationConstants
	{
		public static readonly Vector3 AvatarDefaultScale = new Vector3(1852678144, 1852678144, 1852678144);

		public static readonly Vector3 AvatarSelectedScale = Vector3.one;

		public const int TextScheduleSelect = 300662;

		public const int TextScheduleClientConfirm = 300663;

		public const int TextScheduleServerConfirm = 300664;

		public const string TextConfirm = "确定";

		public const string TextReturn = "返回";

		public const string TextScheduleTitle = "日程安排";

		public const string TextScheduleSubTitle = "SCHEDULE";

		public const int TextHintNoSchedule = 300665;

		public const string TextHintScheduled = "休息需要消耗一整天，当前已安排其他行程！";

		public const string TextHintRest = "已安排休息，无法安排其他行程";

		public const int TextHintOnlyDate = 300661;

		public const int LiveChangeTitle = 300131;

		public const int LiveChangeContent = 300132;

		public const int LiveChangeSelfText = 300133;

		public const int LiveChangeAllText = 300134;

		public const int LiveReplaceContent = 300401;

		public const int LiveReplaceCancelText = 300402;

		public const int LiveReplaceSelfText = 300403;

		public const int TextLiveLimitHint = 300136;

		public const int TextLiveCanNotCancel = 300137;

		public const int TextLiveCanNotChange = 300138;

		public const int LeftMenuTitle = 300139;

		public const int LeftMenuLeague = 300140;

		public const int LeftMenuInfo = 300141;

		public const int LeftMenuBackLobby = 300142;

		public const int LeftMenuGiveupLeague = 300143;

		public const int LeftMenuProtoInfo = 300144;

		public const int LeftMenuLeagueInfo = 300145;

		public const int LeftMenuSettingsOption = 300146;

		public const int LeftMenuBackLeague = 300147;

		public const int TextMatchTypeChangeContent = 300580;

		public const int TextMatchTypeChangeConfirm = 300581;

		public const int TextPressureMax = 300666;

		public const int TextRestCancel = 300667;

		public const int TextLiveCancel = 300668;

		public const int TextTrainingCancel = 300669;

		public const int TextLiveAndTrainingCancel = 300670;

		public const string FormatPressure = "{0}/{1}";

		public const string FormatModifiedPressure = ">{0}/{1}";

		public const string FormatAttributeGrowth = "+{0}";

		public const float DefaultTweenDuration = 0.5f;

		public const float AttributeTweenDuration = 1f;

		public const float ScheduleSubOptionScrollDuration = 0.25f;

		public const int TextMaxPressureHintConnector = 300671;

		public const int TextMaxPressureHintTitle = 300672;

		public const int TextMaxPressureHintContinue = 300673;

		public const int TextMaxPressureHintCancel = 300674;

		public const int TextLastMatchDayNotAchieveContent = 300585;

		public const int TextLastMatchDayNotAchieveConfirm = 300586;

		public const int TextLastMatchDayNotAchieveCancel = 300587;

		public const int TextMatchCommissionSelectThree = 300741;

		public const int TextMatchCommissionTeamOnlyThree = 300742;

		public const int TextMatchCommissionCancelEarly = 300743;

		public const int TextMatchCommissionPreviewTitle = 300744;

		public const int TextMatchCommissionPreviewSelectedDivision = 300745;

		public const int TextMatchCommissionPreviewSelectedDifficulty = 300746;

		public const int TextMatchCommissionPreviewTimeCost = 300747;

		public const int TextMatchCommissionPreviewRewardSection = 300748;

		public const int TextMatchCommissionPreviewRecordDurability = 300749;

		public const int TextMatchCommissionPreviewAssistExp = 300750;

		public const int TextMatchCommissionPreviewRandomChess = 300751;

		public const int TextMatchCommissionPreviewRatingTip = 300752;

		public const int TextMatchCommissionPreviewOccupyTip = 300753;

		public const int TextMatchCommissionPreviewStart = 300754;

		public const int TextMatchCommissionCannotCarryProtocolSkill = 300755;

		public const string TextWinningPointsContent = "本场比赛为积分赛，积分赛共3场，总分需要达到{0}分才可进入淘汰赛。\n当前积分为{1}分，剩余积分赛{2}场。";

		public const int TextMaxDateHint = 300675;

		public const int TextDaySettlementDateHint = 300676;

		public const int TextDaySettlementRestHint = 300677;

		public static readonly Vector2 StatusDetailShift = new Vector2(589906847, 1913848805);

		public static readonly Vector2 NightHealingStatusDetailShiftLeft = new Vector2(-930200958, 942803408);

		public static readonly Vector2 NightHealingStatusDetailShiftRight = new Vector2(1028455360, 942803408);

		public static readonly Vector2 SchedulePopViewShift = new Vector2(1913848805, 711114032);

		public const string FormatAttributeLiveReward = "{0}+{1}";

		public const string FormatAttributeTrainingReward = "{0}+{1}";

		public static readonly Dictionary<int, int> AttributeNames = new Dictionary<int, int>
		{
			{
				ExprUtility.Multiply((-1691519837), (0)),
				300529
			},
			{
				ExprUtility.Xor((-2097817526), (-2097817525)),
				300530
			},
			{
				2,
				300531
			}
		};

		public static readonly Dictionary<int, int> ScheduleCategoryNames = new Dictionary<int, int>
		{
			{
				2,
				ExprUtility.Add((-1480360160), (1480660679))
			},
			{
				ExprUtility.Add((2018297415), (-2018297411)),
				300520
			},
			{
				8,
				ExprUtility.Xor((1985184146), (1985418363))
			},
			{
				16,
				300526
			}
		};

		public static readonly Dictionary<int, int> TrainingNames = new Dictionary<int, int>
		{
			{
				0,
				300522
			},
			{
				ExprUtility.Xor((-2097817526), (-2097817525)),
				300523
			},
			{
				2,
				300524
			}
		};

		public static readonly Dictionary<int, int> RestNames = new Dictionary<int, int> { 
		{
			ExprUtility.Xor((-2097817526), (-2097817525)),
			ExprUtility.Add((-613608650), (613909175))
		} };

		public static readonly Dictionary<int, int> DateNames = new Dictionary<int, int> { 
		{
			ExprUtility.Xor((-2097817526), (-2097817525)),
			300526
		} };

		public static readonly Dictionary<int, int> RewardNames = new Dictionary<int, int>
		{
			{
				ExprUtility.Multiply((-1691519837), (0)),
				ExprUtility.Xor((-369337752), (-369569913))
			},
			{
				1,
				300528
			},
			{
				2,
				300529
			},
			{
				3,
				300530
			},
			{
				ExprUtility.Add((2018297415), (-2018297411)),
				300531
			},
			{
				5,
				1978108631 ^ 0x75E31F23
			},
			{
				6,
				ExprUtility.Xor((481193598), (480967563))
			}
		};

		public static readonly Dictionary<int, int> LeftRewardNames = new Dictionary<int, int>
		{
			{
				0,
				300626
			},
			{
				ExprUtility.Xor((-2097817526), (-2097817525)),
				ExprUtility.Add((-1678220180), (1678520807))
			},
			{
				2,
				300629
			},
			{
				3,
				300628
			},
			{
				4,
				300630
			},
			{
				6,
				300631
			}
		};

		public static readonly Dictionary<int, string> MemoryCardEffectNames = new Dictionary<int, string>
		{
			{
				6,
				"粉丝成长"
			},
			{
				7,
				"积分成长"
			},
			{
				8,
				"意志成长"
			},
			{
				9,
				"逻辑成长"
			},
			{
				10,
				"感知成长"
			},
			{
				1,
				"初始粉丝"
			},
			{
				2,
				"初始积分"
			},
			{
				3,
				"初始意志"
			},
			{
				4,
				"初始逻辑"
			},
			{
				5,
				"初始感知"
			}
		};

		public static readonly Dictionary<int, int> AttributeDescTextIds = new Dictionary<int, int>
		{
			{
				0,
				0x4DB32871 ^ 1303887247
			},
			{
				1,
				300541
			},
			{
				2,
				300543
			}
		};

		public static readonly Dictionary<int, int> CharacterMedalName = new Dictionary<int, int>
		{
			{
				0,
				ExprUtility.Xor((807569409), (807804463))
			},
			{
				1,
				300591
			},
			{
				2,
				ExprUtility.Xor((-961686669), (-961985213))
			},
			{
				3,
				300593
			}
		};

		public static readonly Dictionary<int, int> CharacterMedalDesc = new Dictionary<int, int>
		{
			{
				0,
				300544
			},
			{
				1,
				300545
			},
			{
				2,
				300546
			},
			{
				3,
				ExprUtility.Add((-644540228), (644840775))
			}
		};

		public const string FormatMemoryCardBonus = "团队信念加成：{0}";

		public const string TextIncrease = "提高";

		public const string TextDecrease = "降低";

		public const string SignIncrease = "+";

		public const string SignDecrease = "-";

		public static readonly Color PressureDefaultTextColor = Color.white;

		public static readonly Dictionary<int, Color> PressureBgGradeColors = new Dictionary<int, Color>
		{
			{
				0,
				(Color)(new Color32((byte)85, (byte)176, (byte)(100), (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			},
			{
				1,
				(Color)(new Color32((byte)(255), (byte)(214), (byte)(79), (byte)(255)))
			},
			{
				2,
				(Color)(new Color32((byte)ExprUtility.Xor((-1274468328), (-1274468121)), (byte)75, (byte)75, (byte)(255)))
			},
			{
				3,
				(Color)(new Color32((byte)(255), (byte)75, (byte)75, (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			}
		};

		public static readonly Dictionary<int, Color> PressureDayTextGradeColors = new Dictionary<int, Color>
		{
			{
				0,
				(Color)(new Color32((byte)16, (byte)76, (byte)(26), (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			},
			{
				1,
				(Color)(new Color32((byte)(121), (byte)60, (byte)2, (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			},
			{
				2,
				(Color)(new Color32((byte)118, (byte)(39), (byte)ExprUtility.Add((211491680), (-211491641)), (byte)(255)))
			},
			{
				3,
				(Color)(new Color32((byte)118, (byte)ExprUtility.Add((211491680), (-211491641)), (byte)(39), (byte)(255)))
			}
		};

		public static readonly Dictionary<int, Color> PressureNightHealingTextGradeColors = new Dictionary<int, Color>
		{
			{
				0,
				(Color)(new Color32((byte)104, (byte)ExprUtility.Multiply((-117821355), (-1374888849)), (byte)(123), (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			},
			{
				1,
				(Color)(new Color32((byte)(247), (byte)199, (byte)(0x23965891 ^ 597055631), (byte)(255)))
			},
			{
				2,
				(Color)(new Color32((byte)(255), (byte)(114), (byte)(114), (byte)(255)))
			},
			{
				3,
				(Color)(new Color32((byte)(255), (byte)(114), (byte)ExprUtility.Add((1108619749), (-1108619635)), (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			}
		};

		public static readonly Dictionary<int, Color> PressureNightEndTextGradeColors = new Dictionary<int, Color>
		{
			{
				0,
				(Color)(new Color32((byte)(88), (byte)(231), (byte)111, (byte)(255)))
			},
			{
				1,
				(Color)(new Color32((byte)ExprUtility.Xor((-1274468328), (-1274468121)), (byte)ExprUtility.Multiply((1813038057), (767894118)), (byte)ExprUtility.Xor((-1379296056), (-1379296121)), (byte)(255)))
			},
			{
				2,
				(Color)(new Color32((byte)ExprUtility.Xor((-1274468328), (-1274468121)), (byte)75, (byte)75, (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			},
			{
				3,
				(Color)(new Color32((byte)(255), (byte)75, (byte)75, (byte)(255)))
			}
		};

		public static readonly Dictionary<int, Color> AttributeGradeTextColors = new Dictionary<int, Color>
		{
			{
				3,
				(Color)(new Color32((byte)(229), (byte)ExprUtility.Multiply((-792309297), (-21105909)), (byte)ExprUtility.Multiply((-792309297), (-21105909)), (byte)(255)))
			},
			{
				6,
				(Color)(new Color32((byte)(127), (byte)240, (byte)(163), (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			},
			{
				7,
				(Color)(new Color32((byte)(127), (byte)240, (byte)(163), (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			},
			{
				9,
				(Color)(new Color32((byte)141, (byte)221, (byte)(255), (byte)(255)))
			},
			{
				10,
				(Color)(new Color32((byte)141, (byte)221, (byte)(255), (byte)(255)))
			},
			{
				ExprUtility.Xor((-2121671537), (-2121671549)),
				(Color)(new Color32((byte)(255), (byte)ExprUtility.Multiply((1035940587), (1056997283)), (byte)(227), (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			},
			{
				13,
				(Color)(new Color32((byte)(255), (byte)ExprUtility.Multiply((1035940587), (1056997283)), (byte)(227), (byte)(255)))
			},
			{
				0x7FE0CA88 ^ 2145438343,
				(Color)(new Color32((byte)(255), (byte)250, (byte)(99), (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			},
			{
				16,
				(Color)(new Color32((byte)ExprUtility.Xor((-1274468328), (-1274468121)), (byte)250, (byte)(99), (byte)(255)))
			},
			{
				17,
				(Color)(new Color32((byte)(255), (byte)(207), (byte)75, (byte)(255)))
			},
			{
				19,
				(Color)(new Color32((byte)(255), (byte)(207), (byte)75, (byte)ExprUtility.Xor((-1274468328), (-1274468121))))
			}
		};

		public const string TextScheduleLockReasonForm = "角色{0}时";

		public const string TextScheduleLockReasonStatus = "{0}状态{1}激活时";

		public const string TextScheduleLockReasonAssist = "协议{0}激活时";

		public const string ScheduleActionDisable = "无法安排";

		public const string ScheduleActionMust = "必定参与";

		public static readonly Dictionary<int, string> FormInTeamNames = new Dictionary<int, string>
		{
			{
				0,
				"在队伍中"
			},
			{
				1,
				"外出"
			},
			{
				2,
				"离队"
			}
		};

		public const string ScheduleStatusNodePath = "Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_Neck/Bip01_Head";

		public const string StoryBubbleNodePath = "Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_Neck/Bip01_Head";

		public static readonly Vector2 HeadHudScheduleStatusShift = new Vector2(-688691314, -2015640988);

		public static readonly Vector2 HeadHudStoryBubbleShiftOverview = new Vector2(-1251007087, 590809340);

		public static readonly Vector2 HeadHudStoryBubbleShiftFocus = new Vector2(1839188831, 590809340);

		public static readonly Vector2 HeadHudRPBubbleShiftOverview = new Vector2(-1251007087, 1621932929);

		public static readonly Vector2 HeadHudRPBubbleShiftFocus = new Vector2(1839188831, 1621932929);

		public const float HeadHudStoryBubbleLiftWithRP = 134f;

		public const string DialogItemNodePath = "Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_Neck/Bip01_Head";

		public static readonly Vector2 DialogItemShiftOverview = new Vector2(1913848805, -2087528436);

		public static readonly Vector2 DialogItemShiftFocus = new Vector2(1151386240, -2087528436);

		public static readonly Vector2 DialogItemDayNormalDefaultOffset = new Vector2(-300561485, -1716304675);

		public static readonly Dictionary<int, Vector2> DialogItemDayNormalOffsets = new Dictionary<int, Vector2>
		{
			{
				0,
				new Vector2(-300561485, -1716304675)
			},
			{
				1,
				new Vector2(1913848805, 1485572461)
			},
			{
				2,
				new Vector2(1913848805, 1485572461)
			},
			{
				3,
				new Vector2(-300561485, -1716304675)
			}
		};

		public static readonly Dictionary<int, Vector2> DialogItemNightHealingOffsets = new Dictionary<int, Vector2>
		{
			{
				0,
				new Vector2(836505858, 1913848805)
			},
			{
				1,
				new Vector2(1598757017, 1913848805)
			},
			{
				2,
				new Vector2(-1148162845, 1605331610)
			},
			{
				3,
				new Vector2(-943444452, 1913848805)
			}
		};

		public static readonly Dictionary<int, Vector2> DialogItemNightNormalOffsets = new Dictionary<int, Vector2>
		{
			{
				0,
				new Vector2(836505858, 1913848805)
			},
			{
				ExprUtility.Xor((-2097817526), (-2097817525)),
				new Vector2(1598757017, 1913848805)
			},
			{
				2,
				new Vector2(-1148162845, 1605331610)
			},
			{
				3,
				new Vector2(-943444452, 1913848805)
			}
		};

		public static readonly Vector2 ScheduleStatusScheduleTipShiftOverviewLeft = new Vector2(-426131205, -1716304675);

		public static readonly Vector2 ScheduleStatusScheduleTipShiftOverviewRight = new Vector2(-2010571255, -1716304675);

		public const int FansThreshold = 10000;

		public const int FansUnit = 1000;

		public const int DateUnit = 100;

		public const string FormatFans = "{0}w";

		public const string FormatAddedFans = "+{0}";

		public const string FormatPoints = "{0}pt";

		public const string FormatAddedPoints = "+{0}";

		public const string FormatLeftDay = "{0}DAYS";

		public const string FormatFansRate = "当前粉丝支持率<color=#0016bc>{0}</color>";

		public static readonly Color ColorHeaderConditionAchieved = (Color)(new Color32((byte)(245), (byte)(255), (byte)(46), (byte)(255)));

		public static readonly Color ColorHeaderConditionNotAchieved = Color.white;

		public const string FormatWatchFans = "+{0}";

		public const string FormatWatchPoints = "+{0}<size=20>PT</size> ";

		public const string FormatWatchAttributeValue = "+{0}";

		public const string FormatWatchAttributeGrade = "{0}<color=#F28925FF>→{1}</color>";

		public const string FormatWatchPressureDecrease = "-{0}";

		public const string TextLiveSuccess = "直播完成";

		public const string TextLiveGreatSuccess = "直播间火爆！";

		public const string TextTrainingSuccess = "训练效果普通";

		public const string TextTrainingGreatSuccess = "训练效果斐然！";

		public static string TextDayEntryConditionTitleNormal = Lang.GetText((1600001), (((byte)(0))) != 0);

		public static string TextDayEntryConditionTitleAchieved = Lang.GetText((1600002), (((byte)(0))) != 0);

		public static string TextDayEntryConditionTitleNotAchieved = Lang.GetText((ExprUtility.Xor((1330799804), (1330253503))), (((byte)(0))) != 0);

		public static readonly Color ColorDayEntryConditionTitleNormal = (Color)(new Color32((byte)ExprUtility.Multiply((1745150515), (-995840429)), (byte)135, (byte)ExprUtility.Add((-474565112), (474565255)), (byte)(255)));

		public static readonly Color ColorDayEntryConditionTitleAchieved = (Color)(new Color32((byte)(154), (byte)188, (byte)ExprUtility.Multiply((-1691519837), (0)), (byte)(255)));

		public static readonly Color ColorDayEntryConditionTitleNotAchieved = (Color)(new Color32((byte)(209), (byte)105, (byte)131, (byte)ExprUtility.Xor((-1274468328), (-1274468121))));

		public static readonly Color ColorDayEntryMatchDayConditionNotAchieved = (Color)(new Color32((byte)(255), (byte)57, (byte)66, (byte)ExprUtility.Xor((-1274468328), (-1274468121))));

		public const string TextOneCkickArrangementLiveTips = "已将{0}转移至新的直播";

		public const string TextHostBtn = "变更为主持";

		public static readonly Dictionary<int, string> ScheduleLiveIcon = new Dictionary<int, string>
		{
			{
				ExprUtility.Xor((-2097817526), (-2097817525)),
				"cultivation_live_game"
			},
			{
				0,
				"cultivation_live_talk"
			},
			{
				2,
				"cultivation_live_talent"
			},
			{
				3,
				"cultivation_live_special"
			}
		};

		public static Dictionary<ENightScheduleType, int> NightScheduleName = new Dictionary<ENightScheduleType, int>
		{
			{
				(ENightScheduleType)2,
				400239
			},
			{
				(ENightScheduleType)(1),
				400237
			},
			{
				(ENightScheduleType)3,
				400241
			}
		};

		public static Dictionary<ENightScheduleType, int> NightScheduleDesc = new Dictionary<ENightScheduleType, int>
		{
			{
				(ENightScheduleType)2,
				ExprUtility.Multiply((1372183475), (131661520))
			},
			{
				(ENightScheduleType)ExprUtility.Xor((-2097817526), (-2097817525)),
				400238
			},
			{
				(ENightScheduleType)3,
				400242
			}
		};

		public const string AddColorPrefix = "{0}<color=#d7ff5d>+{1}</color>";

		public const string CoreBoxNextCellTips = "再获得<color=#fdff59>{0}</color>感知可解锁下一个格子";

		public const int CH_DONGAILI_STATUS_1 = 200027;

		public const int CH_DONGAILI_STATUS_2 = 210027;

		public static readonly Dictionary<int, int> CH_DONGAILI_STATUS_DIC = new Dictionary<int, int>
		{
			{
				200027,
				400224
			},
			{
				ExprUtility.Add((1490119236), (-1489909209)),
				400225
			}
		};

		public static int CH_DONGAILI_STATUS_CONFIRM = ExprUtility.Add((-1797117579), (1797517805));

		public static int CH_DONGAILI_STATUS_CHECKBOX = 400235;
	}
}
