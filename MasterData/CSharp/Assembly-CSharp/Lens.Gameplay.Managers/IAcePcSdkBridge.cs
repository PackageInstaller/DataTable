namespace Lens.Gameplay.Managers;

internal interface IAcePcSdkBridge
{
	bool IsInitialized { get; }

	AcePcCallResult Initialize();

	AcePcCallResult Login(string openId, byte[] ticketData);

	void Logout();

	void Deinitialize();

	AcePcCallResult Receive(byte[] data);

	AcePcCallResult TryGetPacket(out byte[] packet);
}
