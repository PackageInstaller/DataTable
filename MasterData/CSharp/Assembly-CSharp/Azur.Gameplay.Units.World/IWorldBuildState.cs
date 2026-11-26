using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public interface IWorldBuildState
{
	void ReleaseLastStage();

	void SetStage(EStage stage);

	EntityHandle GetWorldEntity();

	int GetCollectBuidId();

	WorldCollectInfo GetWorldCollectInfo();

	void SetWorldCollectInfo(WorldCollectInfo worldCollectInfo);
}
