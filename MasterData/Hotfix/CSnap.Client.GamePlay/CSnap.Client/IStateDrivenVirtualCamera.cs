namespace CSnap.Client;

public interface IStateDrivenVirtualCamera : IVirtualCamera
{
	int state { get; }

	void SetState(int stateName, int value);

	void SetParameter(int nameHash, float value, int type);

	void SetBool(int nameHash, bool value);

	void SetFloat(int nameHash, float value);

	void SetInt(int nameHash, int value);

	void SetTrigger(int nameHash);
}
