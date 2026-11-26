using System;

namespace Lens.Gameplay.Managers;

internal sealed class NoopAceMobileSdkBridge : IAceMobileSdkBridge
{
	public static readonly NoopAceMobileSdkBridge Instance = new NoopAceMobileSdkBridge();

	private static readonly byte[] s_empty = Array.Empty<byte>();

	private NoopAceMobileSdkBridge()
	{
	}

	public string Ioctl(string command)
	{
		return string.Empty;
	}

	public void Initialize(int gameId, string appKey)
	{
	}

	public void UserLogin(int accountType, int worldId, string openId, string roleId)
	{
	}

	public void SetGameStatus(bool isBackground)
	{
	}

	public byte[] GetData1()
	{
		return s_empty;
	}

	public byte[] GetData2()
	{
		return s_empty;
	}

	public byte[] GetData4(uint token)
	{
		return s_empty;
	}
}
