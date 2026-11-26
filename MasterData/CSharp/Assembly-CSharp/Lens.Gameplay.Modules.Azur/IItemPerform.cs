namespace Lens.Gameplay.Modules.Azur;

public interface IItemPerform
{
	void Pause();

	void Resume();

	void Play(string performName);

	void Stop(string performName);

	void StopAll();

	bool HasPerform(string performName);

	string GetCurrentPerform();

	void SetSpeed(float speed);

	void SetNormalizedTime(string performName, float normalizedTime);
}
