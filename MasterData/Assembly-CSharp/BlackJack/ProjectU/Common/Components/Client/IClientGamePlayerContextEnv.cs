using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IClientGamePlayerContextEnv : IGamePlayerContextEnv, IGameEnv
{
	string GetPlatformId();
}
