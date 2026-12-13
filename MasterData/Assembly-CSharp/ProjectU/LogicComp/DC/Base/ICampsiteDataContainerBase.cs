using System.Collections.Generic;

namespace ProjectU.LogicComp.DC.Base;

public interface ICampsiteDataContainerBase
{
	int GetPlayerLevel();

	void SetPlayerLevel(int _1);

	int GetLastPlayerLevelRank();

	void SetLastPlayerLevelRank(int _1);

	int GetPlayerExp();

	void SetPlayerExp(int _1);

	void CompleteCampsiteOperation(int _1, int _1, sbyte _1);

	void PlayStage(int _1);

	int GetStagePlayedTimes(int _1);

	bool IsOperateInCampCompleted(int _1);

	void RemoveCompletedOperation(int _1, int _1);

	void ClearCampsiteDialogIds();

	IEnumerable<byte> GetShowTypeGroupIds(int _1);

	List<int> GetRewardReceivedCampGroup();

	void AddRewardReceivedCampGroup(int _1);

	void ClearRewardReceivedCampGroup();

	int GetSelectedCampId();

	void SetSelectedCampId(int _1);

	void AddUnlockCampId(int _1);

	List<int> GetUnlockCampIds();

	int GetCurrentMusicId();

	void SetCurrentMusicId(int _1);
}
