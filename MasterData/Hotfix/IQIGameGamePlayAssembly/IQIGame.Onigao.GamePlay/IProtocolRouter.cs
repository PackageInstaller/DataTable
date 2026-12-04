using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public interface IProtocolRouter
{
	void SendToGame(string gameId, IPOD pod);
}
