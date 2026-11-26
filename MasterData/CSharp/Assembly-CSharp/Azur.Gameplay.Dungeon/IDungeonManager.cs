using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public interface IDungeonManager
{
	bool ServerInfoSync(CampaignInfo info);

	bool CreateWorldObject(int objId);

	bool CreateWorldObjects(List<int> objIds);

	ServerDungeonInfo GetServerDungeonInfo();

	bool FilterWorldObjectToTag(List<int> tag, ref List<int> objIds);

	bool GetAllWorldObjectIds(ref List<int> objIds);

	bool CreateWorldMapByTag(List<int> tags);

	CampaignSceneStatusType GetCurrentDungeonPlayingStatus();

	CampaignStatusType GetCurrentDungeonStatus();

	bool CheckIsLastPlaying();

	int GetCurrentPlayingIndex();

	int GetMaxPlayingCount();

	int GetDungeonInstanceId();

	bool IsInDungeonTask();

	bool IsInDungeonTaskInstance();

	int GetCurrentDungeonTaskId();

	void RequestDungeonTaskTraceRefresh();

	IDungeonPlayingManager GetDungeonPlayingManager();

	bool SetWorldVisibleByTag(List<int> tags, bool visible);

	void Start();

	void Stop(int worldId);

	void Stop();
}
