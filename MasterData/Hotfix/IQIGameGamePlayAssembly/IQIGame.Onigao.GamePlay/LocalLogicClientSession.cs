using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class LocalLogicClientSession : ISession
{
	public IExecutor GetExecutor()
	{
		return Singleton<DefaultSessionExecutor>.Instance;
	}

	public bool SendPack(SendPackage pack)
	{
		ReceivePackage receivePackage = ConcurrentClassPool<ReceivePackage>.Get();
		try
		{
			pack.FinishWrite();
			int size = pack.OutputStream.Size;
			byte[] buf = pack.OutputStream.Buf;
			receivePackage.Init(buf, 0, size);
			LocalLogicServerSession localLogicServerSession = Singleton<LocalLogicManager>.Instance.localLogicServerSession;
			IReceiveMessage receiveMessage = LocalLogicServerNetHandler.Instance.NewRequest(receivePackage);
			if (receiveMessage == null)
			{
				return false;
			}
			return LocalLogicServerNetHandler.Instance.ProcessPackage(localLogicServerSession, receiveMessage);
		}
		finally
		{
			ConcurrentClassPool<SendPackage>.Put(pack);
			ConcurrentClassPool<ReceivePackage>.Put(receivePackage);
		}
	}

	public void Close(bool active = false)
	{
	}

	public void Disconnect()
	{
	}

	public bool IsClosed()
	{
		return false;
	}
}
