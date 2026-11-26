using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public interface IDungeonPlayingManager : IClass
{
	CampaignStatusType currentPlayingStatus { get; }

	bool Init();

	bool CreateWorldMapObject(int objectId);

	bool CreateWorldMapObjects(List<int> objectIds);

	bool ServerInfoSync(ServerDungeonInfo info);

	bool FilterWorldObjectToTag(List<int> tag, ref List<int> objIds);

	bool GetAllWorldObjectIds(ref List<int> objIds);

	CampaignSceneStatusType GetCurrentDungeonPlayingStatus();

	bool CreateWorldMapByTag(List<int> tags);

	bool CheckIsLastPlaying();

	int GetCurrentPlayingIndex();

	int GetMaxPlayingCount();

	void Resume();

	void Pause();

	bool Dispose();

	void Update(float deltaTime);

	void UpdateBlackboardValue(VarList blackboardValue);

	void SyncServer(VarList data);

	IDungeonPlaying GetDungeonPlaying();

	void Start();

	IDungeonComponent GetComponent(EDungeonComponentType type);

	bool TryGetComponent(EDungeonComponentType type, out IDungeonComponent component);

	bool TryGetComponent<T>(out T component) where T : class, IDungeonComponent;

	T GetOrCreateComponent<T>(IDungeonComponentData initData = null) where T : class, IDungeonComponent;

	IDungeonComponent AddComponent(EDungeonComponentType type, IDungeonComponent component);

	void EnsureEnemyGroupBattleWaveComponent(bool waveMode);

	bool RefreshWorldMapEntity();

	bool SetWorldVisibleByTag(List<int> tags, bool isVisiable);
}
