namespace CSnap.Client;

public interface IAnimationLayerFSM
{
	void Start();

	void OnUpdate(float deltaTime);

	void ClearState();

	void ShutDown();

	int GetCurrentStateType();
}
