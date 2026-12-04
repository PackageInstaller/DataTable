using System.Collections.Generic;

namespace IQIGame.Onigao.Game;

public interface INetClientModule
{
	public delegate MessageWrapper Package2MessageWrapper(ISession session, ReceivePackage package);

	Dictionary<int, Package2MessageWrapper> GetModuleFunction();
}
