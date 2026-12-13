using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class GameServerBasicProtocolReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GameServerBasicProtocolReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1HYW1lU2VydmVyQmFzaWNQcm90b2NvbC5wcm90bxIbQmxhY2tKYWNrLlBy\r\n            b2plY3RVLlByb3RvY29sGhJDb21tb25EZWZpbmUucHJvdG8iSAoRUGxheWVy\r\n            SW5mb0luaXRSZXESFgoORGF0YVNlY3Rpb25JZHMYASADKBESGwoTRGF0YVNl\r\n            Y3Rpb25WZXJzaW9ucxgCIAMoESKdAQoRUGxheWVySW5mb0luaXRBY2sSDgoG\r\n            UmVzdWx0GAEgASgFEhYKDlNlcnZlckN1cnJUaW1lGAIgASgDEhsKE05lZWRD\r\n            cmVhdGVDaGFyYWN0ZXIYAyABKAgSEAoITmlja05hbWUYBCABKAkSEgoKR2Ft\r\n            ZVVzZXJJZBgFIAEoCRIdChVJc05lZWRCYXR0bGVSZXBvcnRMb2cYBiABKAgi\r\n            FgoUUGxheWVySW5mb0luaXRFbmROdGYiJgoSQ3JlYXRlQ2hhcmFjdGVyUmVx\r\n            EhAKCE5pY2tOYW1lGAEgASgJIiQKEkNyZWF0ZUNoYXJhY3RlckFjaxIOCgZS\r\n            ZXN1bHQYASABKAUiRwoTUGxheWVyTmFtZUNoYW5nZVJlcRIVCg1OZXdQbGF5\r\n            ZXJOYW1lGAEgASgJEhkKEUlzR3VpZGVDaGFuZ2VOYW1lGAIgASgIIlcKE1Bs\r\n            YXllck5hbWVDaGFuZ2VBY2sSDgoGUmVzdWx0GAEgASgFEhUKDU5ld1BsYXll\r\n            ck5hbWUYAiABKAkSGQoRSXNHdWlkZUNoYW5nZU5hbWUYAyABKAgiPQoOSGVh\r\n            ZEljb25TZXRSZXESFgoOSGVhZFBvcnRyYWl0SWQYASABKAUSEwoLSGVhZEZy\r\n            YW1lSWQYAiABKAUiTQoOSGVhZEljb25TZXRBY2sSDgoGUmVzdWx0GAEgASgF\r\n            EhYKDkhlYWRQb3J0cmFpdElkGAIgASgFEhMKC0hlYWRGcmFtZUlkGAMgASgF\r\n            IiwKEkhlYWRQb3J0cmFpdFNldFJlcRIWCg5IZWFkUG9ydHJhaXRJZBgBIAEo\r\n            BSI8ChJIZWFkUG9ydHJhaXRTZXRBY2sSDgoGUmVzdWx0GAEgASgFEhYKDkhl\r\n            YWRQb3J0cmFpdElkGAIgASgFIiYKD0hlYWRGcmFtZVNldFJlcRITCgtIZWFk\r\n            RnJhbWVJZBgBIAEoBSI2Cg9IZWFkRnJhbWVTZXRBY2sSDgoGUmVzdWx0GAEg\r\n            ASgFEhMKC0hlYWRGcmFtZUlkGAIgASgFIi4KFEhlYWRCYXR0bGVTaG93U2V0\r\n            UmVxEhYKDkhlYWRQb3J0cmFpdElkGAEgASgFIj4KFEhlYWRCYXR0bGVTaG93\r\n            U2V0QWNrEg4KBlJlc3VsdBgBIAEoBRIWCg5IZWFkUG9ydHJhaXRJZBgCIAEo\r\n            BSIsChNQZWFrQXJlbmFGbGFnU2V0UmVxEhUKDVBlYWtBcmVuYUZsYWcYASAB\r\n            KAUiPAoTUGVha0FyZW5hRmxhZ1NldEFjaxIOCgZSZXN1bHQYASABKAUSFQoN\r\n            UGVha0FyZW5hRmxhZxgCIAEoBSIuChVQZWFrQXJlbmFGbGFnQ2xlYXJSZXES\r\n            FQoNUGVha0FyZW5hRmxhZxgBIAEoBSI+ChVQZWFrQXJlbmFGbGFnQ2xlYXJB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEhUKDVBlYWtBcmVuYUZsYWcYAiABKAUiPgoc\r\n            U2VsZWN0ZWRQZWFrQXJlbmFJbmRleFNldFJlcRIeChZTZWxlY3RlZFBlYWtB\r\n            cmVuYUluZGV4GAEgASgFIk4KHFNlbGVjdGVkUGVha0FyZW5hSW5kZXhTZXRB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEh4KFlNlbGVjdGVkUGVha0FyZW5hSW5kZXgY\r\n            AiABKAUiKgoPVXNlckd1aWRlU2V0UmVxEhcKD0NvbXBsZXRlU3RlcElkcxgB\r\n            IAMoBSI6Cg9Vc2VyR3VpZGVTZXRBY2sSDgoGUmVzdWx0GAEgASgFEhcKD0Nv\r\n            bXBsZXRlU3RlcElkcxgCIAMoBSIPCg1EYWlseUZsdXNoTnRmIikKE1VwZGF0\r\n            ZVNlcnZlclRpbWVOdGYSEgoKU2VydmVyVGltZRgBIAEoAyIqChRQbGF5ZXJE\r\n            YWlseVJlcmVzaE50ZhISCgpTZXJ2ZXJUaW1lGAEgASgDIg4KDEJ1eUVuZXJn\r\n            eVJlcSIeCgxCdXlFbmVyZ3lBY2sSDgoGUmVzdWx0GAEgASgFIhMKEUNsaWVu\r\n            dEFwcFBhdXNlTnRmIhQKEkNsaWVudEFwcFJlc3VtZU50ZiI+ChdSYW5raW5n\r\n            TGlzdEluZm9RdWVyeVJlcRIXCg9SYW5raW5nTGlzdFR5cGUYASABKAUSCgoC\r\n            UDEYAiABKAUimAEKF1JhbmtpbmdMaXN0SW5mb1F1ZXJ5QWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRIXCg9SYW5raW5nTGlzdFR5cGUYAiABKAUSCgoCUDEYAyABKAUS\r\n            SAoPUmFua2luZ0xpc3RJbmZvGAQgASgLMi8uQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sLlByb1JhbmtpbmdMaXN0SW5mbyIkChFVc2VyU3VtbWFyeUdl\r\n            dFJlcRIPCgdVc2VySWRzGAEgAygJInQKEVVzZXJTdW1tYXJ5R2V0QWNrEg4K\r\n            BlJlc3VsdBgBIAEoBRIPCgdVc2VySWRzGAIgAygJEj4KCVN1bW1hcmllcxgD\r\n            IAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9Vc2VyU3Vt\r\n            bWFyeSIQCg5DbGllbnRDaGVhdE50ZiIbCghTaGFyZVJlcRIPCgdFdmVudElk\r\n            GAEgASgFIgoKCFNoYXJlQWNrIjwKF0xvZ2luUXVldWVTaWduVXBkYXRlTnRm\r\n            EhMKC2V4cGlyZWRUaW1lGAEgASgDEgwKBFNpZ24YAiABKAkiKwoaRnVuY1By\r\n            b2dyZXNzUG9pbnRDaGFuZ2VOdGYSDQoFUG9pbnQYASABKAMiLwoeU2tpblNo\r\n            b3dQcm9ncmVzc1BvaW50Q2hhbmdlTnRmEg0KBVBvaW50GAEgASgDIjEKH0Fy\r\n            ZW5hQmF0dGxlSW52aXRhdGlvbkZsYWdTZXRSZXESDgoGQWNjZXB0GAEgASgI\r\n            IjEKH0FyZW5hQmF0dGxlSW52aXRhdGlvbkZsYWdTZXRBY2sSDgoGQWNjZXB0\r\n            GAEgASgIIioKFFBsYXllcldlZWtSZWZyZXNoTnRmEhIKClNlcnZlclRpbWUY\r\n            ASABKAMiLQocUGxheWVyTG9zdFJld2FyZFJldHJpZXZhbFJlcRINCgVJc1Bh\r\n            eRgBIAEoCCJ7ChxQbGF5ZXJMb3N0UmV3YXJkUmV0cmlldmFsQWNrEg4KBlJl\r\n            c3VsdBgBIAEoBRINCgVJc1BheRgCIAEoCBI8CgdSZXdhcmRzGAMgAygLMisu\r\n            QmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvInEK\r\n            HlBsYXllckNoYXJhY3RlclNob3dTdGF0ZVNldFJlcRJPChlDaGFyYWN0ZXJT\r\n            aG93U3dpdGNoU3RhdGVzGAEgAygLMiwuQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sLlByb0ludDJCb29sUGFpciKBAQoeUGxheWVyQ2hhcmFjdGVyU2hv\r\n            d1N0YXRlU2V0QWNrEg4KBlJlc3VsdBgBIAEoBRJPChlDaGFyYWN0ZXJTaG93\r\n            U3dpdGNoU3RhdGVzGAIgAygLMiwuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb0ludDJCb29sUGFpcmIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[47]
		{
			new GeneratedClrTypeInfo(typeof(PlayerInfoInitReq), PlayerInfoInitReq.Parser, new string[2] { "DataSectionIds", "DataSectionVersions" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerInfoInitAck), PlayerInfoInitAck.Parser, new string[6] { "Result", "ServerCurrTime", "NeedCreateCharacter", "NickName", "GameUserId", "IsNeedBattleReportLog" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerInfoInitEndNtf), PlayerInfoInitEndNtf.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CreateCharacterReq), CreateCharacterReq.Parser, new string[1] { "NickName" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CreateCharacterAck), CreateCharacterAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerNameChangeReq), PlayerNameChangeReq.Parser, new string[2] { "NewPlayerName", "IsGuideChangeName" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerNameChangeAck), PlayerNameChangeAck.Parser, new string[3] { "Result", "NewPlayerName", "IsGuideChangeName" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeadIconSetReq), HeadIconSetReq.Parser, new string[2] { "HeadPortraitId", "HeadFrameId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeadIconSetAck), HeadIconSetAck.Parser, new string[3] { "Result", "HeadPortraitId", "HeadFrameId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeadPortraitSetReq), HeadPortraitSetReq.Parser, new string[1] { "HeadPortraitId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeadPortraitSetAck), HeadPortraitSetAck.Parser, new string[2] { "Result", "HeadPortraitId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeadFrameSetReq), HeadFrameSetReq.Parser, new string[1] { "HeadFrameId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeadFrameSetAck), HeadFrameSetAck.Parser, new string[2] { "Result", "HeadFrameId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeadBattleShowSetReq), HeadBattleShowSetReq.Parser, new string[1] { "HeadPortraitId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeadBattleShowSetAck), HeadBattleShowSetAck.Parser, new string[2] { "Result", "HeadPortraitId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PeakArenaFlagSetReq), PeakArenaFlagSetReq.Parser, new string[1] { "PeakArenaFlag" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PeakArenaFlagSetAck), PeakArenaFlagSetAck.Parser, new string[2] { "Result", "PeakArenaFlag" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PeakArenaFlagClearReq), PeakArenaFlagClearReq.Parser, new string[1] { "PeakArenaFlag" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PeakArenaFlagClearAck), PeakArenaFlagClearAck.Parser, new string[2] { "Result", "PeakArenaFlag" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SelectedPeakArenaIndexSetReq), SelectedPeakArenaIndexSetReq.Parser, new string[1] { "SelectedPeakArenaIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SelectedPeakArenaIndexSetAck), SelectedPeakArenaIndexSetAck.Parser, new string[2] { "Result", "SelectedPeakArenaIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserGuideSetReq), UserGuideSetReq.Parser, new string[1] { "CompleteStepIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserGuideSetAck), UserGuideSetAck.Parser, new string[2] { "Result", "CompleteStepIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DailyFlushNtf), DailyFlushNtf.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(UpdateServerTimeNtf), UpdateServerTimeNtf.Parser, new string[1] { "ServerTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerDailyRereshNtf), PlayerDailyRereshNtf.Parser, new string[1] { "ServerTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuyEnergyReq), BuyEnergyReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuyEnergyAck), BuyEnergyAck.Parser, new string[1] { "Result" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ClientAppPauseNtf), ClientAppPauseNtf.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ClientAppResumeNtf), ClientAppResumeNtf.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(RankingListInfoQueryReq), RankingListInfoQueryReq.Parser, new string[2] { "RankingListType", "P1" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RankingListInfoQueryAck), RankingListInfoQueryAck.Parser, new string[4] { "Result", "RankingListType", "P1", "RankingListInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserSummaryGetReq), UserSummaryGetReq.Parser, new string[1] { "UserIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserSummaryGetAck), UserSummaryGetAck.Parser, new string[3] { "Result", "UserIds", "Summaries" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ClientCheatNtf), ClientCheatNtf.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ShareReq), ShareReq.Parser, new string[1] { "EventId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ShareAck), ShareAck.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(LoginQueueSignUpdateNtf), LoginQueueSignUpdateNtf.Parser, new string[2] { "expiredTime", "Sign" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FuncProgressPointChangeNtf), FuncProgressPointChangeNtf.Parser, new string[1] { "Point" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SkinShowProgressPointChangeNtf), SkinShowProgressPointChangeNtf.Parser, new string[1] { "Point" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ArenaBattleInvitationFlagSetReq), ArenaBattleInvitationFlagSetReq.Parser, new string[1] { "Accept" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ArenaBattleInvitationFlagSetAck), ArenaBattleInvitationFlagSetAck.Parser, new string[1] { "Accept" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerWeekRefreshNtf), PlayerWeekRefreshNtf.Parser, new string[1] { "ServerTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerLostRewardRetrievalReq), PlayerLostRewardRetrievalReq.Parser, new string[1] { "IsPay" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerLostRewardRetrievalAck), PlayerLostRewardRetrievalAck.Parser, new string[3] { "Result", "IsPay", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerCharacterShowStateSetReq), PlayerCharacterShowStateSetReq.Parser, new string[1] { "CharacterShowSwitchStates" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PlayerCharacterShowStateSetAck), PlayerCharacterShowStateSetAck.Parser, new string[2] { "Result", "CharacterShowSwitchStates" }, null, null, null)
		}));
	}
}
