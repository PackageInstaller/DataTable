using System;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class DefaultSessionExecutor : Singleton<DefaultSessionExecutor>, IExecutor
{
	private DefaultSessionExecutor()
	{
	}

	public void Execute(Action action)
	{
		action();
	}
}
