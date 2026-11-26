namespace Lens.Gameplay.Modules.BigWorld.UI;

public interface IBlock
{
	void Initialize();

	void OnStart();

	void OnUpdate();

	void MonoUpdate();

	void OnReset();

	void Dispose();
}
