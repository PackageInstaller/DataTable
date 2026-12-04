namespace IQIGame.Onigao.Game;

public interface ISession
{
	IExecutor GetExecutor();

	bool SendPack(SendPackage pack);

	bool Send(byte[] data)
	{
		return false;
	}

	void Close(bool active = false);

	void Disconnect();

	bool IsClosed();
}
