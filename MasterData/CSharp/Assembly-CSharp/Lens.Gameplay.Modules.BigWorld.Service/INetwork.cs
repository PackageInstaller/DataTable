namespace Lens.Gameplay.Modules.BigWorld.Service;

public interface INetwork
{
	void InitNetwork(EntityHandle entityHandle);

	void Dispose();

	void ChangePlayerNetworkState();
}
