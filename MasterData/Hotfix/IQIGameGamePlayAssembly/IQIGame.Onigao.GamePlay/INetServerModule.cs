using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public interface INetServerModule
{
	public delegate MessageResult MessageHandler(ISession session, IReceiveMessage request);

	Dictionary<int, MessageHandler> GetModuleFunction();

	Dictionary<int, Func<IReceiveMessage>> GetModuleRequest();
}
