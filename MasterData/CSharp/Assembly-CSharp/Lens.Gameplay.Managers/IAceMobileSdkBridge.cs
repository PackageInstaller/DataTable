namespace Lens.Gameplay.Managers;

internal interface IAceMobileSdkBridge
{
	string Ioctl(string command);

	void Initialize(int gameId, string appKey);

	void UserLogin(int accountType, int worldId, string openId, string roleId);

	void SetGameStatus(bool isBackground);

	byte[] GetData1();

	byte[] GetData2();

	byte[] GetData4(uint token);
}
