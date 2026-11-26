using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IMove : IClass
{
	bool enable { get; set; }

	Entity m_entity { get; set; }

	void Initialize(EntityHandle entity);

	void Run();

	void Stop();
}
