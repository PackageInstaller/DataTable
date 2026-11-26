namespace Lens.Gameplay.Managers;

internal sealed class NoopAcePcSdkBridge : IAcePcSdkBridge
{
	public static readonly NoopAcePcSdkBridge Instance = new NoopAcePcSdkBridge();

	public bool IsInitialized => false;

	private NoopAcePcSdkBridge()
	{
	}

	public AcePcCallResult Initialize()
	{
		return new AcePcCallResult(success: false, -1);
	}

	public AcePcCallResult Login(string openId, byte[] ticketData)
	{
		return new AcePcCallResult(success: false, -1);
	}

	public void Logout()
	{
	}

	public void Deinitialize()
	{
	}

	public AcePcCallResult Receive(byte[] data)
	{
		return new AcePcCallResult(success: false, -1);
	}

	public AcePcCallResult TryGetPacket(out byte[] packet)
	{
		packet = null;
		return new AcePcCallResult(success: false, -1);
	}
}
