namespace CustomGamePlay;

public interface IStrongHold
{
	void OnStrongHoldStateChange(EStrongHoldStateEnum _targetState);

	void OpenShutDown();

	void CloseShutDown();
}
