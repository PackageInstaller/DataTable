using System.Collections.Generic;
using Azur.Gameplay.Core;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public interface IDungeonPlaying
{
	int GetLastCreateObjectId { get; }

	bool InitDungeonPlaying(ServerDungeonSceneData info);

	bool CreateWorldMapEntity(int worldMapEntityId);

	bool DungeonPlayingChange(ServerDungeonSceneData info);

	bool Dispose();

	int GetPlayingId();

	int GetCityMapId();

	bool DungeonChange(CampaignStatusType status);

	bool FilterWorldObjectToTag(List<int> tag, ref List<int> objIds);

	bool GetAllWorldObjectIds(ref List<int> objIds);

	bool CreateWorldMapByTag(List<int> tags);

	void Updata(float deltaTime);

	void UpdateBlackboardValue(VarList data);

	void Pause();

	void Resume();

	void SyncServer(VarList data);

	bool RefreshWorldMapEntity();

	bool SetWorldVisibleByTag(List<int> tags, bool isVisiable);

	void LeaveBattle();
}
