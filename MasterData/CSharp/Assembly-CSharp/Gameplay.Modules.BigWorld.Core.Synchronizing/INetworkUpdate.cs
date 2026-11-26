using Lens.Gameplay.Modules.BigWorld.Service;

namespace Gameplay.Modules.BigWorld.Core.Synchronizing;

public interface INetworkUpdate : INetwork
{
	void OnUpdate();

	void ClearPauseData();
}
