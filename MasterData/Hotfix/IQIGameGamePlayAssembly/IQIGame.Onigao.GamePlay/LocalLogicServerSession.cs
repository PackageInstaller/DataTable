using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class LocalLogicServerSession : ISession
{
	private class MainThreadExecutor : Singleton<MainThreadExecutor>, IExecutor
	{
		private MainThreadExecutor()
		{
		}

		public void Execute(Action action)
		{
			Singleton<ThreadHelper>.Instance.CallInMainThread(action);
		}
	}

	public IExecutor GetExecutor()
	{
		return Singleton<MainThreadExecutor>.Instance;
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
			LocalLogicClientSession localLogicClientSession = Singleton<LocalLogicManager>.Instance.localLogicClientSession;
			return CGameNetHandler.Instance.ProcessPackage(localLogicClientSession, receivePackage, 0L);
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
