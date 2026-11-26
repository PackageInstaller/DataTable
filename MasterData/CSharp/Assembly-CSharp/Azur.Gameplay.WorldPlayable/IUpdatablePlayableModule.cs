using Lens.Framework;

namespace Azur.Gameplay.WorldPlayable;

public interface IUpdatablePlayableModule : IPlayableModule, IClass
{
	void OnUpdate(float deltaTime);

	void OnWorldUpdate(float deltaTime);

	void OnRenderUpdate(float deltaTime);
}
