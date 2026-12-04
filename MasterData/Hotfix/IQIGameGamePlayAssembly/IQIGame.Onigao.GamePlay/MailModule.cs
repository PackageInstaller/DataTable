using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class MailModule : Singleton<MailModule>, CNetMail, INetClientModule
{
	public static CNetMail NetCore => Singleton<MailModule>.Instance;

	private MailModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		AddEventListener();
		GameDataCenter.PlayerData.newMailCount = playerPOD.newMailCount;
		if (Singleton<FunctionModule>.Instance.CheckIsOpen(10003))
		{
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.MailCount, GameDataCenter.PlayerData.newMailCount);
		}
	}

	private void AddEventListener()
	{
		MsgDispatcher.AddListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
	}

	private void CheckFuncOpen(int arg1)
	{
		if (arg1 == 10003)
		{
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.MailCount, GameDataCenter.PlayerData.newMailCount);
		}
	}

	private void RemoreEventListener()
	{
		MsgDispatcher.RemoveListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
	}

	public void ClearModule()
	{
		RemoreEventListener();
		GameDataCenter.PlayerData.newMailCount = 0;
	}

	ISession CNetMail.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetMail.SC_notifyNewMail(ISession session, int newMailCount)
	{
		GameDataCenter.PlayerData.newMailCount = newMailCount;
		if (Singleton<FunctionModule>.Instance.CheckIsOpen(10003))
		{
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.MailCount, GameDataCenter.PlayerData.newMailCount);
		}
	}
}
