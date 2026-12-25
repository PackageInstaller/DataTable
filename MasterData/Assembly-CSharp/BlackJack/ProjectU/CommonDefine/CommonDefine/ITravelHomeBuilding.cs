using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface ITravelHomeBuilding : IHomeBuilding
{
	void InitAdditionData(List<int> p1);

	HomeTravelInfo GetTravelInfo(int p1);

	IEnumerable<HomeTravelInfo> GetTravelInfos();

	bool IsCharacterInTravel(int p1);

	void AddTravelInfo(HomeTravelInfo p1);

	void RemoveTravelInfo(HomeTravelInfo p1);

	bool IsCharacterLevelMax(int p1);

	HomeTravelCharacterInfo GetCharacterInfo(int p1);

	void AddCharactersExp(int p1, int p2);

	bool IsCityLevelMax(int p1);

	HomeTravelCityInfo GetCityInfo(int p1);

	void AddCityExp(int p1, int p2);

	HomeTravelNoteInfo GetNote(int p1);

	void ReceiveNoteReward(int p1);

	IEnumerable<HomeTravelCharacterInfo> GetCharacterInfos();

	IEnumerable<HomeTravelCityInfo> GetCityInfos();

	IEnumerable<HomeTravelNoteInfo> GetNoteInfos();

	void AddCharacter(HomeTravelCharacterInfo p1);

	int GetCharacterLevelLimit();

	void CompleteAchievement(int p1, int p2, int p3, DateTime p4);

	void ReceiveAchievementReward(int p1);

	HomeTravelNoteAchievementInfo GetAchievementInfo(int p1);

	IEnumerable<HomeTravelNoteAchievementInfo> GetAchievementInfos();

	List<HomeTravelNoteAchievementInfo> GetAchievementInfosByNoteId(int p1);

	void AddTravelHistoryInfo(HomeTravelHistoryInfo p1);

	IEnumerable<HomeTravelHistoryInfo> GetTravelHistoryInfos();

	void SetEventTextComplete(int p1, int p2);

	int GetCurrTravelCharacterCount();

	int GetTravelCount();

	void UpdateCharacterDailyMission(int p1, int p2);

	void GiveGift(int p1, int p2, int p3);

	void ReceiveCharacterLevelReward(int p1, int p2);

	void UpdateCharacterDailyReceivedGiftCount(int p1, int p2);

	void GmSetCharacterLevel(int p1, int p2);

	void GmSetCityLevel(int p1, int p2);
}
