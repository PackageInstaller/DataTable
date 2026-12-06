namespace Framework.State;

public interface IState
{
	void OnEnter();

	void Update();

	void OnExit();

	void OnOverlap();

	void OnResume();
}
