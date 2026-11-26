using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IComponent : IClass, ITransmit
{
	bool enabled { get; set; }

	void CheckEnabled();

	void Initialize(EntityHandle entity);

	void OnUpdate();

	void OnLateUpdate();
}
