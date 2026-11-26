namespace Lens.Gameplay.Modules.Azur;

public interface INeedSvrConfirmCreate
{
	int GetSID();

	void SendResult(ulong requestGuid, int errorCode, object msgData);
}
