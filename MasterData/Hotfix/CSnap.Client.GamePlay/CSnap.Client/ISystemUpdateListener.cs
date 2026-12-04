namespace CSnap.Client;

public interface ISystemUpdateListener
{
	void AfterSystemExecute(float deltaTime);

	void AfterSystemMonoUpdate(float deltaTime);
}
