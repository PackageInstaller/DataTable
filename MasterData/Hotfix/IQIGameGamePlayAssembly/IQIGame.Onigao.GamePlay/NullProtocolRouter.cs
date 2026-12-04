using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class NullProtocolRouter : IProtocolRouter
{
	public static NullProtocolRouter Inst { get; } = new NullProtocolRouter();

	public void SendToGame(string gameId, IPOD pod)
	{
	}
}
