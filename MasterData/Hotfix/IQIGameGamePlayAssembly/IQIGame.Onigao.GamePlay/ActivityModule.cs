using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class ActivityModule : Singleton<ActivityModule>, CNetActivity, INetClientModule
{
	public static CNetActivity NetCore => Singleton<ActivityModule>.Instance;

	private ActivityModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		Singleton<SignInModule>.Instance.InitModule(playerPOD.signInfo, playerPOD.signInTotalCount);
	}

	public void ClearModule()
	{
		Singleton<SignInModule>.Instance.ClearModule();
	}

	ISession CNetActivity.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetActivity.SC_notifySignInfo(ISession session, int signInfo)
	{
		Singleton<SignInModule>.Instance.NotifySignInfo(signInfo);
	}
}
