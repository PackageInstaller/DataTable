using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class RankModule : Singleton<RankModule>, CNetCentralRank, INetClientModule
{
	public static CNetCentralRank NetCore => Singleton<RankModule>.Instance;

	private RankModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
	}

	public void ClearModule()
	{
	}

	public ISession GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}
}
