namespace Lens.Gameplay.Modules.Story.NpcDialog;

public interface INpcDialogHandler
{
	void Play();

	void Stop();

	bool CanPlayNext();

	void OnUpdate(float deltaTime);
}
