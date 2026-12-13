using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface ITravelHomeBuilding : IHomeBuilding
{
	void InitAdditionData(List<int> _1);

	HomeTravelInfo GetTravelInfo(int _1);

	IEnumerable<HomeTravelInfo> GetTravelInfos();

	bool IsCharacterInTravel(int _1);

	void AddTravelInfo(HomeTravelInfo _1);

	void RemoveTravelInfo(HomeTravelInfo _1);

	bool IsCharacterLevelMax(int _1);

	HomeTravelCharacterInfo GetCharacterInfo(int _1);

	void AddCharactersExp(int _1, int _1);

	bool IsCityLevelMax(int _1);

	HomeTravelCityInfo GetCityInfo(int _1);

	void AddCityExp(int _1, int _1);

	HomeTravelNoteInfo GetNote(int _1);

	void ReceiveNoteReward(int _1);

	IEnumerable<HomeTravelCharacterInfo> GetCharacterInfos();

	IEnumerable<HomeTravelCityInfo> GetCityInfos();

	IEnumerable<HomeTravelNoteInfo> GetNoteInfos();

	void AddCharacter(HomeTravelCharacterInfo _1);

	int GetCharacterLevelLimit();

	void CompleteAchievement(int _1, int _1, int _1, DateTime _1);

	void ReceiveAchievementReward(int _1);

	HomeTravelNoteAchievementInfo GetAchievementInfo(int _1);

	IEnumerable<HomeTravelNoteAchievementInfo> GetAchievementInfos();

	List<HomeTravelNoteAchievementInfo> GetAchievementInfosByNoteId(int _1);

	void AddTravelHistoryInfo(HomeTravelHistoryInfo _1);

	IEnumerable<HomeTravelHistoryInfo> GetTravelHistoryInfos();

	void SetEventTextComplete(int _1, int _1);

	int GetCurrTravelCharacterCount();

	int GetTravelCount();

	void UpdateCharacterDailyMission(int _1, int _1);

	void GiveGift(int _1, int _1, int _1);

	void ReceiveCharacterLevelReward(int _1, int _1);

	void UpdateCharacterDailyReceivedGiftCount(int _1, int _1);

	void GmSetCharacterLevel(int _1, int _1);

	void GmSetCityLevel(int _1, int _1);
}
