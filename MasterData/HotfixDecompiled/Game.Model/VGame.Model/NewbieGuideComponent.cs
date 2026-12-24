namespace VGame.Model
{
	[ComponentOf(typeof(Scene))]
	public class NewbieGuideComponent : Entity, IAwake, IUpdate, IUniAgent
	{
		public const string Module = "NewbieGuide";

		public const int PrefaceBellCompletedID = 3015;

		public const int PrefaceEnterBattleID = 3016;

		public const int PrefaceExitedBattleID = 3017;

		public const int PrefaceEnteredUnlockID = 3018;

		public const int PrefaceAllCompletedID = 3019;

		public const int FirstUnLockStoryGameModeID = 3100;

		public const int CellBoxSwitchGuideID = 3013001;

		public const int CellBoxLockStartGuideId = 2000031;

		public const int CellBoxLockEndGuideId = 2000094;

		public const int CellBoxEditLockedTipTextId = 1420096;

		public const int Day1ArrangeGuideId = 2000001;

		public const int Day1WatchGuideId = 2000011;

		public const int Day1NightCellBoxUnlock = 2000021;

		public const int Day1NightAfterCellBoxPlayStoryGuideId = 2000032;

		public const int Day1NightArrangeGuideId = 2000051;

		public const int Day2LeaderBubbleGuideId = 2000060;

		public const int Day2CalendarUnlockGuideId = 2000061;

		public const int Day2ArrangeGuideId = 2000071;

		public const int Day2NightCellBoxGuideId = 2000081;

		public const int Day3MatchDayGuideId = 2000091;

		public const int Day3ShopGuideId = 2000092;

		public const int Day3ShopViewGuideId = 2000095;

		public const int Day3ExitCellBoxGuideId = 2000093;

		public const int CultivationDay4WeatherID = 2000111;

		public const int CultivationDay4SettlementID = 2000121;

		public const int CultivationDay5OverPressure = 2000131;

		public const int CultivationDay5SurveyID = 2000132;

		public const int CultivationDay5WatchSurveyID = 2000141;

		public const int CultivationDay5WatchSurveyID2 = 2000142;

		public const int CultivationFailurePopID = 6001001;

		public const int ReflectionCardInheritGuideId = 2200001;

		public const int ReflectionCardInheritBagFullGuideId = 2200002;

		public const int SwitchCoreBoxGuideId = 3013001;

		public const int CellBoxUnlockGuideId = 2000021;

		public const int PhoneUnlockGuideId = 2000041;

		public const int ScoreMatchUnlockGuideId = 2000101;

		public const int GloryMemorySettlementGuideId = 3010001;

		public const int GloryMemorySecondSettlementGuideId = 3010002;

		public const int GloryMemoryLobbyGuideId = 3009003;

		public const int PvpShopGuideId = 5000406;

		public const int PrologueStarMapGuideId = 3002001;

		public const int PrologueSecondCharacterUnlockGuideId = 3002002;

		public const int PrologueThirdKeyGuideId = 3002003;

		public const int FourthCharacterStarUpGuideId = 3002101;

		public const int Script10002LeagueRatingGuideId = 2200021;

		public const int Script10002ChessUpgradeGuideId = 2200031;

		public const int Script10002ResetCellBoxGuideId = 3014001;

		public const int Script10003RpGuideId = 2200041;

		public const int Script10002Id = 10002;

		public const int Script10003Id = 10003;

		public const int Script10002LeagueRatingScheduleId = 100020623;

		public const int Script10002ChessUpgradeScheduleId = 100020628;

		public const int Script10003RpScheduleId = 100030807;

		public const string GuideCompleteKey_ClickBoardCell = "ClickBoardCell";

		public const string GuideCompleteKey_CheckUnlockAllCellIsSucceed = "UnlockAllCellIsSucceed";

		public const string GuideCompleteKey_ClickChangeCharacter = "ClickChangeCharacter";

		public const string GuideCompleteKey_ClickSlotCharacter = "ClickSlotCharacter";

		public const string GuideCompleteKey_ClickBoardCharacter = "ClickBoardCharacter";

		public const string GuideCompleteKey_ClickBoardCharacterRepeat = "ClickBoardCharacterRepeat";

		public const string GuideCompleteKey_LongPressItem = "LongPressItem";

		public const string GuideCompleteKey_DragItemCompleted = "DragItemCompleted";

		public const string GuideCompleteKey_ClickBoardSaveAndExit = "ClickBoardSaveAndExit";

		public const string GuideCompleteKey_CellBoardClickCardShopBtn = "CellBoardClickCardShopBtn";

		public const string GuideCompleteKey_ClickResetCellBox = "ClickReset_3014001";

		public const string GuideCompleteKey_ClickCoreSwitch = "GuideCompleteKey_ClickCoreSwitch";

		public const string GuideCompleteKey_ClickCoreBox = "GuideCompleteKey_ClickCoreBox";

		public const string GuideCompleteKey_InheritCardStartDrag = "GuideCompleteKey_InheritCardStartDrag";

		public const string GuideCompleteKey_InheritCardDrag = "GuideCompleteKey_InheritCardDrag";

		public const string GuideCompleteKey_InheritCardLongPress = "GuideCompleteKey_InheritCardLongPress";

		public const string GuideCompleteKey_InheritCardEndLongPress = "GuideCompleteKey_InheritCardEndLongPress";

		public const string GuideCompleteKey_InheritCardCompleted = "GuideCompleteKey_InheritCardCompleted";

		public const string GuideCompleteKey_InheritCardEndDrag = "GuideCompleteKey_InheritCardEndDrag";

		public const string GuideCompleteKey_FourthCharacterUnlockSucceed = "FourthCharacterUnlockSucceed";

		public const string GuideCompleteKey_ClickIncreaseBtn = "ClickIncreaseBtn";

		public const string GuideCompleteKey_ClickCancelIncreaseBtn = "ClickCancelIncreaseBtn";

		public const string GuideCompleteKey_SelectWatchCharacter = "GuideCompleteKey_SelectWatchCharacter";

		public const string GuideCompleteKey_SelectWatchCharacterComfirm = "GuideCompleteKey_SelectWatchCharacterComfirm";

		public const string GuideCompleteKey_LeaderBubbleClick = "GuideCompleteKey_LeaderBubbleClick";

		public const string GuideCompleteKey_LeaderBubbleStoryFinish = "GuideCompleteKey_LeaderBubbleStoryFinish";

		public const string GuideCompleteKey_EventUnlockTogChange = "GuideCompleteKey_EventUnlockTogChange_";

		public const string GuideCompleteKey_ScheduleCharacterChange = "GuideCompleteKey_ScheduleCharacterChange";

		public const string GuideCompleteKey_WaitSubScheduleOptionExpand = "GuideCompleteKey_WaitSubScheduleOptionExpand";

		public const string GuideCompleteKey_CultivationFailurePopConfirm = "GuideCompleteKey_CultivationFailurePopConfirm";

		public const string GuideCompleteKey_ExitCellBoxWaitMainPanelOpen = "GuideCompleteKey_ExitCellBoxWaitMainPanelOpen";

		bool IUniAgent.Pause => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		bool IUniAgent.EditorPause
		{
			get
			{
				return (byte)(0) != 0;
			}
			set
			{
			}
		}

		public List<NewbieGuideData> NewbieGuideData { get; set; }

		public BitArray NewbieGuideCompeteFlag { get; set; }

		public bool CellBoxUnlockTipPending { get; set; }

		public NewbieGuideStyleData CurrentGuideStyleData { get; set; }

		public bool IsGuideClickCellBox { get; set; }
	}
}
