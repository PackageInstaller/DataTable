using Azur.Gameplay.Core;
using Lens.Framework;

namespace Azur.Gameplay.Dungeon;

public interface IMultipleDungeonPlaying : IClass
{
	bool SyncData(PlayingData data);

	bool Init();

	bool Start();

	void Updata(float deltaTime);

	void UpdateBlackboardValue(VarList data);

	void Pause();

	void Resume();

	PlayingData GetPlayingDate();

	IDungeonComponent GetDungeonComponent(EDungeonComponentType type);

	bool QuitScene(bool isImmediately);
}
