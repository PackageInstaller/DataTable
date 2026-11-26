namespace Azur.Gameplay.EEP;

public interface IEEPProcess
{
	void Start(StartEEPProcessData data);

	void Update(float deltaTime);

	void Stop();
}
