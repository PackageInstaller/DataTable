using Azur.Gameplay.Core;
using Lens.Framework;

namespace Azur.Gameplay.Dungeon;

public interface IMultipleDungeonPlayingManager : IClass
{
	bool SyncServerData(object data);

	bool EnterScene(int sceneId);

	bool LeaveScene(int sceneId);

	void Updata(float deltaTime);

	void Pause();

	void Resume();

	int GetDungeonStar();

	long GetDungeonPassTime();

	long GetDungeonScore();

	void UpdateBlackboardValue(VarList blackboardValue);

	IMultipleDungeonPlaying GetMultipleDungeonPlaying();

	PlayingMangerData GetPlayingMangerData();
}
