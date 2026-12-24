namespace VGame.Model.NewbieGuide
{
	public static class GuideSpecialTargetKeys
	{
		public const string CultivationRoleModelBySlot = "clickCultivationModel";

		public const string CultivationRoleModelByOverPressure = "CultivationRoleModelByOverPressure";

		public const string CultivationCalendarItemByScheduleID = "CultivationCalendarItemByScheduleID";

		public const string CultivationDaySettlementItemByPosition = "CultivationDaySettlementItemByPosition";

		public const string CoreBoxByInquiryStory = "CoreBoxByInquiryStory";

		public const string ChessInPack = "ChessInPack";

		public const string ChessInBoard = "ChessInBoard";

		public const string BoxInBoard = "BoxInBoard";

		public const string CoachPrivilege = "CoachPrivilege";

		public const string MatchRecordList = "MatchRecordList";

		public const string MatchRecordListDurability = "MatchRecordListDurability";

		public const string CultivationTopOption = "CultivationTopOption";

		public const string CultivationSubOption = "CultivationSubOption";

		public const string RubbingCardInList = "RubbingCardInList";

		public const string AssistCardInSelectList = "AssistCardInSelectList";

		public const string CultivationSubLiveOptionByRequire = "CultivationSubLiveOptionByRequire";

		public const string CultivationArrangeAvatarByPosition = "CultivationArrangeAvatarByPosition";

		public const string CultivationNightOptionByType = "CultivationNightOptionByType";

		public const string CultivationInquiryWatchTarget = "CultivationInquiryWatchTarget";

		public const string GloryMemoryTeamSwitchListCellWithSlot = "GloryMemoryTeamSwitchListCellWithSlot";

		public const string GloryMemorySlotDetailBtn = "GloryMemorySlotDetailBtn";

		public const string GloryMemoryFirstBadgeCell = "GloryMemoryFirstBadgeCell";

		public const string GloryMemoryDragTempTeam = "GloryMemoryDragTempTeam";

		public const string GloryMemorySettlementSave = "GloryMemorySettlementSave";

		public const string CultivationBubbleByPosition = "CultivationBubbleByPosition";

		public const string CreatTeamRoleItem = "CreatTeamRoleItem";

		public const string CreatTeamTeamerItem = "CreatTeamTeamerItem";

		public const string MatchRecordItemInList = "MatchRecordItemInList";

		public const string LobbyStoryAvatar = "ClickLobbyStoryAvatar";

		public const string InBattleSideTab = "InBattleSideTab";

		public static string GetKeyPrefix(EGuideSpecialTargetType type)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					switch (type - ExprUtility.Add((1943620627), (-1943618627)))
					{
					case EGuideSpecialTargetType.ChessInPack:
						return "CultivationSubOption";
					case EGuideSpecialTargetType.None:
						return "clickCultivationModel";
					case (EGuideSpecialTargetType)6:
						return "CultivationInquiryWatchTarget";
					case EGuideSpecialTargetType.RubbingCardInList:
						return "CultivationNightOptionByType";
					case (EGuideSpecialTargetType)5:
						return "CultivationArrangeAvatarByPosition";
					case EGuideSpecialTargetType.ChessInBoard:
						return "CultivationSubLiveOptionByRequire";
					case EGuideSpecialTargetType.CoachPrivilege:
						return "CultivationCalendarItemByScheduleID";
					case EGuideSpecialTargetType.CoreBoxByInquiryStory:
						return "CultivationTopOption";
					case EGuideSpecialTargetType.AssistCardInSelectList:
						return "CultivationRoleModelByOverPressure";
					case EGuideSpecialTargetType.BoxInBoard:
						return "CultivationBubbleByPosition";
					case (EGuideSpecialTargetType)10:
						return "CultivationDaySettlementItemByPosition";
					}
					num = 4;
					continue;
				case 6:
					if (type != (EGuideSpecialTargetType)(700101))
					{
						num = 5;
						continue;
					}
					return "InBattleSideTab";
				case 4:
					switch (type - 5801)
					{
					case EGuideSpecialTargetType.CoreBoxByInquiryStory:
						return "GloryMemorySlotDetailBtn";
					case EGuideSpecialTargetType.None:
						return "GloryMemoryTeamSwitchListCellWithSlot";
					case EGuideSpecialTargetType.BoxInBoard:
						return "GloryMemoryFirstBadgeCell";
					}
					break;
				case 0:
					switch (ExprUtility.Subtract(((int)type), (300101)))
					{
					case 1:
						return "CreatTeamTeamerItem";
					case 2:
						return "MatchRecordItemInList";
					case 0:
						return "CreatTeamRoleItem";
					}
					num = 6;
					continue;
				case 5:
					if (type != (EGuideSpecialTargetType)(2900201))
					{
						break;
					}
					return "ClickLobbyStoryAvatar";
				default:
					num = (((int)type > (5805)) ? 0 : 1);
					continue;
				case 1:
					switch (type - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case EGuideSpecialTargetType.ChessInBoard:
						return "BoxInBoard";
					default:
						num = 2;
						continue;
					case (EGuideSpecialTargetType)12:
						return "MatchRecordList";
					case (EGuideSpecialTargetType)6:
						return "RubbingCardInList";
					case EGuideSpecialTargetType.MatchRecordList:
						return "MatchRecordListDurability";
					case EGuideSpecialTargetType.CoreBoxByInquiryStory:
						return "ChessInPack";
					case EGuideSpecialTargetType.ChessInPack:
						return "ChessInBoard";
					case EGuideSpecialTargetType.None:
						return "CoreBoxByInquiryStory";
					case EGuideSpecialTargetType.AssistCardInSelectList:
						return "CoachPrivilege";
					case EGuideSpecialTargetType.RubbingCardInList:
						return "AssistCardInSelectList";
					case EGuideSpecialTargetType.BoxInBoard:
					case (EGuideSpecialTargetType)5:
					case EGuideSpecialTargetType.CoachPrivilege:
					case (EGuideSpecialTargetType)10:
					case (EGuideSpecialTargetType)11:
						break;
					}
					break;
				}
				break;
			}
			return null;
		}
	}
}
