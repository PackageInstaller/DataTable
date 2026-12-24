namespace VGame.Function
{
	public interface IStoryDataProvider
	{
		int GetCharacterPositionByStoryID(int storyCharacterID);

		int GetCharacterPressureByStoryID(int storyCharacterID);

		cfg.ip_character.IPCharacterEnum GetCharacterIpIdByStoryID(int storyCharacterID);

		cfg.Cultivation.EFormInTeam GetCharacterTeamStateByStoryID(int storyCharacterID);

		string GetCharacterNameByIP(cfg.ip_character.IPCharacterEnum characterIP);

		List<int> GetCharacterStatusByIP(cfg.ip_character.IPCharacterEnum characterIP);

		bool GetCharacterInTeamById(cfg.ip_character.IPCharacterEnum characterIP);

		int GetCharacterPositionByIP(cfg.ip_character.IPCharacterEnum characterIP);

		cfg.Cultivation.EFormInTeam GetCharacterTeamStateByIP(cfg.ip_character.IPCharacterEnum characterIP);

		int GetCharacterPressureByIP(cfg.ip_character.IPCharacterEnum characterIP);

		int GetStoryCharacterIdByIP(cfg.ip_character.IPCharacterEnum characterIP);

		bool GetCharacterIsLeaderByIP(cfg.ip_character.IPCharacterEnum characterIP);

		int GetStoryCharacterIdByPosition(int characterPosition);

		bool GetCharacterInteractableByPosition(int characterPosition);

		bool GetCharacterVisibleByPosition(int characterPosition);

		cfg.Cultivation.EFormInTeam GetCharacterTeamStateByPosition(int characterPosition);

		cfg.ip_character.IPCharacterEnum GetCharacterIpIdByPosition(int characterPosition);

		cfg.ip_character.IPCharacterEnum GetDateCharacterIp();

		bool IsAnyCharacterRelationBetween(cfg.ip_character.IPCharacterEnum srcCharacterIP, int minRelation, int maxRelation);

		bool IsAllCharacterRelationBetween(cfg.ip_character.IPCharacterEnum srcCharacterIP, int minRelation, int maxRelation);

		bool IsTargetCharacterRelationBetween(cfg.ip_character.IPCharacterEnum srcCharacterIP, cfg.ip_character.IPCharacterEnum dstCharacterIP, int minRelation, int maxRelation);

		int GetRelationToPlayer(cfg.ip_character.IPCharacterEnum characterIP);

		int GetRelationToCharacter(cfg.ip_character.IPCharacterEnum srcCharacterIP, cfg.ip_character.IPCharacterEnum dstCharacterIP);

		int GetCharacterCount(Func<CultivationCharacterData, bool> predicate = null);

		int GetEditingCharacterPosition();

		List<cfg.ip_character.IPCharacterEnum> GetCharacters();

		bool GetCharacterLocalEventCompleted(cfg.ip_character.IPCharacterEnum characterIP);

		EnumFightResult GetMatchResultInScheduleHistoryRange(int dungeonID, int startScheduleID = -1, int endScheduleID = -1);

		EnumFightResult GetLastMatchResult();

		bool GetMatchScheduleHasCharacterByDungeonID(int dungeonID, cfg.ip_character.IPCharacterEnum characterIP);

		bool IsCharacterScheduleAndWatchedInHistory(int scheduleID, List<cfg.ip_character.IPCharacterEnum> characters, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType);

		bool IsScheduleInHistoryRange(int scheduleID, int startScheduleID = -1, int endScheduleID = -1);

		int GetCharacterScheduleCountInHistoryRange(cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType = -1, int startScheduleID = -1, int endScheduleID = -1);

		bool IsCharacterHealedInHistoryRange(cfg.ip_character.IPCharacterEnum characterIP, int startScheduleID = -1, int endScheduleID = -1);

		bool IsCharacterLastMatchMVP(int battleCharacterID);

		int GetScheduleID();

		cfg.Cultivation.EScheduleStageType GetScheduleStage();

		int GetCurrentRegionID();

		bool IsFirstCalendarDate();

		void SetNightHealingCharacterIP(cfg.ip_character.IPCharacterEnum characterIP);

		bool IsAllMatchConditionArchived();

		bool IsAnyMatchConditionArchived();

		cfg.ip_character.IPCharacterEnum GetNightHealingCharacterIp();

		int GetCultivateStartTimes();

		int GetWeatherID();

		bool GetStageStoryFirstCharacterIsCurIp(int logicID, cfg.ip_character.IPCharacterEnum characterIP);

		ETTask<bool> RequestCultivateStoryAchievementComplete(int instanceID, int logicId, int storyId, int nodeId);

		bool HasAssistCardEffect(Func<CultivationEffectData, bool> effectFilter);
	}
}
