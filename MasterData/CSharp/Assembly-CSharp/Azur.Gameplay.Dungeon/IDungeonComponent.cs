using Lens.Framework;

namespace Azur.Gameplay.Dungeon;

public interface IDungeonComponent : IClass
{
	EDungeonComponentType GetComponentType();

	void Init(IDungeonComponentData data);

	void Execute(IDungeonComponentData data);

	void Refresh(IDungeonComponentData data);

	void Update(float deltaTime);

	void Stop();
}
