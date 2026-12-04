namespace CustomGamePlay;

public interface ICombatActor
{
	void OnInitialize(params object[] args);

	void OnExecute();

	void OnMonoUpdate(float deltaTime);

	void OnShutDown();
}
