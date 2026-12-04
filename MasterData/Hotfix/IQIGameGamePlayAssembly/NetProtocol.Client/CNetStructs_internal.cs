using System.Collections.Generic;
using IQIGame.Onigao.Game;

namespace NetProtocol.Client;

public interface CNetStructs_internal : INetClientModule
{
	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		return new Dictionary<int, Package2MessageWrapper>();
	}
}
