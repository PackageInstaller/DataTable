using System.Collections.Generic;

namespace ProjectU.LogicComp.DC.Base;

public interface ICampsiteDataContainerBase
{
	int GetPlayerLevel();

	void SetPlayerLevel(int p1);

	int GetLastPlayerLevelRank();

	void SetLastPlayerLevelRank(int p1);

	int GetPlayerExp();

	void SetPlayerExp(int p1);

	void CompleteCampsiteOperation(int p1, int p2, sbyte p3);

	void PlayStage(int p1);

	int GetStagePlayedTimes(int p1);

	bool IsOperateInCampCompleted(int p1);

	void RemoveCompletedOperation(int p1, int p2);

	void ClearCampsiteDialogIds();

	IEnumerable<byte> GetShowTypeGroupIds(int p1);

	List<int> GetRewardReceivedCampGroup();

	void AddRewardReceivedCampGroup(int p1);

	void ClearRewardReceivedCampGroup();

	int GetSelectedCampId();

	void SetSelectedCampId(int p1);

	void AddUnlockCampId(int p1);

	List<int> GetUnlockCampIds();

	int GetCurrentMusicId();

	void SetCurrentMusicId(int p1);
}
